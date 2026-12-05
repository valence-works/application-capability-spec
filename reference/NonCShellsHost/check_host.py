"""Drive a standalone non-CShells host through fresh processes and inspect its real SQLite rows."""
import hashlib
import json
from pathlib import Path
import sqlite3
import subprocess
import sys
from tempfile import TemporaryDirectory

if len(sys.argv) != 5:
    raise SystemExit("usage: check_host.py DOTNET HOST_DLL BASELINE_FIXTURE ROLE_OVERLAY")
runner, dll, fixture_path, overlay_path = sys.argv[1:]
fixture_path, overlay_path, dll = (Path(p).resolve() for p in (fixture_path, overlay_path, dll))
fixture = json.loads(fixture_path.read_bytes())
overlay = json.loads(overlay_path.read_bytes())
fixture_digest = hashlib.sha256(fixture_path.read_bytes()).hexdigest()
assert fixture_digest == overlay["baseFixtureSha256"]
overlay_digest = hashlib.sha256(overlay_path.read_bytes()).hexdigest()
expected_ids = {"example.workflow/design#store": "file-orders",
                "example.diagnostics/log#store": "file-audit-log",
                "example.diagnostics/trace#store": "file-audit-trace"}
assert set(expected_ids) == set(fixture["slots"])
expected_artifact_files = {dll.name, "ApplicationCapabilities.Core.dll",
                           dll.stem + ".deps.json", dll.stem + ".runtimeconfig.json"}
artifact = None
observations = 0
slot_checks = 0

def rows(directory, name):
    path = directory / f"{name}.sqlite"
    assert path.is_file()
    with sqlite3.connect(f"file:{path}?mode=ro", uri=True) as db:
        return db.execute("SELECT native_id, handle, generation, artifact_digest FROM events ORDER BY rowid").fetchall()

for variant, steps in (
    ("baseline", fixture["steps"]),
    ("role", [overlay["step"] if s["action"] == overlay["replaceAction"] else s for s in fixture["steps"]]),
):
    with TemporaryDirectory(prefix="acs-native-host-") as temporary:
        directory = Path(temporary)
        history = None
        first_active = None
        first_rows = None
        for step in steps:
            action = step["action"]
            expected = dict(zip(fixture["slots"], step["expect"]))
            failure = action in ("revoke", "restrict-role")
            args = [runner, str(dll), str(fixture_path), str(directory), action]
            if variant == "role":
                args.append(str(overlay_path))
            run = subprocess.run(args, capture_output=True, text=True, timeout=30)
            assert run.returncode == (2 if failure else 0), (run.returncode, run.stdout, run.stderr)
            assert not run.stderr, run.stderr
            receipt = json.loads(run.stdout)
            assert receipt["action"] == action and receipt["scope"] == fixture["scope"]
            assert receipt["fixtureDigest"] == fixture_digest
            assert receipt["overlayDigest"] == (overlay_digest if variant == "role" else None)
            assert receipt["nativeIds"] == expected_ids
            assert receipt["core"] == "ApplicationCapabilities.Core"
            assert receipt["settings"] == fixture["settings"]
            assert receipt["accepted"] == (not failure)
            assert receipt["writes"] == (0 if failure else len(expected))
            assert set(receipt["decisions"]) == set(expected)
            for slot, value in expected.items():
                decision = receipt["decisions"][slot]
                label = decision["connectionId"] if decision["referenceResolved"] else decision["status"]
                assert f'{label}/{decision["source"]}' == value, (action, slot, decision)
                slot_checks += 1
            if artifact is None:
                artifact = receipt["artifactDigest"]
            assert receipt["artifactDigest"] == artifact
            assert set(receipt["artifactFiles"]) == expected_artifact_files
            actual_files = {name: hashlib.sha256((dll.parent / name).read_bytes()).hexdigest()
                            for name in expected_artifact_files}
            assert actual_files == receipt["artifactFiles"]
            # Match the host’s documented sorted KeyValuePair JSON representation,
            # but recompute from the actual immutable file bytes, not supplied hashes.
            canonical = json.dumps([{"key": name, "value": actual_files[name]}
                                    for name in sorted(actual_files)], separators=(",", ":"))
            assert hashlib.sha256(canonical.encode("utf-8")).hexdigest() == receipt["artifactDigest"], \
                "Combined application artifact digest does not identify the verified files"
            assert receipt["authoredBindings"] == ({} if action == "reset" else fixture["initialBindings"])
            saved = json.loads((directory / "state.json").read_text())
            assert saved["active"] == receipt["active"] and saved["bindings"] == receipt["authoredBindings"]
            assert saved["settings"] == fixture["settings"]
            if action == "review":
                history = (directory / "initial-review.json").read_bytes()
                first_active = receipt["active"]
                assert first_active["generation"] == 1
                assert first_active["handles"] == {expected_ids[k]: v.split("/")[0] for k, v in expected.items()}
                first_rows = [rows(directory, name) for name in ("primary", "telemetry")]
                assert first_rows == [[("file-orders", "primary", 1, artifact)],
                    [("file-audit-log", "telemetry", 1, artifact), ("file-audit-trace", "telemetry", 1, artifact)]]
            elif failure:
                assert receipt["active"] == first_active
                assert [rows(directory, name) for name in ("primary", "telemetry")] == first_rows
            else:
                assert receipt["active"]["generation"] == 2
                assert receipt["active"]["handles"] == {v: "primary" for v in expected_ids.values()}
                assert rows(directory, "telemetry") == first_rows[1], "Old records moved or changed"
                primary = rows(directory, "primary")
                assert primary == first_rows[0] + [(native, "primary", 2, artifact) for native in expected_ids.values()]
            if action != "review":
                assert (directory / "initial-review.json").read_bytes() == history
                telemetry = next(c for c in receipt["connections"] if c["id"] == "telemetry")
                assert telemetry["revision"] == "2"
                if variant == "baseline":
                    assert telemetry["state"] == "revoked" and not telemetry["referenceAvailable"]
                    assert telemetry["authorized"]
                else:
                    assert telemetry["state"] == "available" and telemetry["roles"] == ["ro"]
                    assert telemetry["authorized"] and telemetry["referenceAvailable"]
            observations += 1
            print(f"PASS {variant}/{action} generation={receipt['active']['generation']} writes={receipt['writes']} decisions={list(expected.values())}")
print(f"{observations} fresh host process observations; {slot_checks} slot checks; immutable artifact {artifact}")
