"""Replay one shared contract fixture across two native identity mappings."""
from copy import deepcopy
import hashlib
import json
import os
from pathlib import Path
import sqlite3
import subprocess
import sys
from tempfile import TemporaryDirectory

here = Path(__file__).resolve().parent
fixture = json.loads((here / "revoked-binding.json").read_text())
adapter = sys.argv[1:] or [sys.executable, str(here.parents[1] / "experiments/portable-contributions/adapter.py")]


def run_adapter(request):
    run = subprocess.run(adapter, input=json.dumps(request), text=True, capture_output=True, check=True, timeout=10)
    return json.loads(run.stdout)


def require(actual, expected, message):
    if actual != expected:
        raise AssertionError(message)


def project_foundation(default, mapping, bindings):
    resources = {"primary": {"Provider": "PostgreSql", "ConnectionName": "Elsa"},
                 "telemetry": {"Provider": "PostgreSql", "ConnectionName": "ElsaDiagnostics"}}
    overrides = {mapping[k]: v for k, v in bindings.items()}
    shell = {"Configuration": {"Elsa": {"Persistence": {"Bindings": overrides}}}}
    return {"Elsa": {"Persistence": {"DefaultResource": default, "Resources": resources}},
            "CShells": {"Shells": {"Default": shell}}}


def verify_worker(folder, targets, expected_counts):
    sinks = {name: str(folder / (target + ".sqlite")) for name, (target, _) in targets.items()}
    subprocess.run([sys.executable, str(folder / "worker.py")], check=True,
                   env={**os.environ, "FIXTURE_SINKS": json.dumps(sinks)}, timeout=10)
    counts = []
    for target in ("primary", "telemetry"):
        with sqlite3.connect(folder / (target + ".sqlite")) as db:
            counts.append(dict(db.execute("SELECT sink, COUNT(*) FROM events GROUP BY sink")))
    require(counts, expected_counts, "physical SQLite placement")


def check(path, host, folder):
    mapping = host["map"]
    slots = fixture["slots"]
    bindings = dict(fixture["initialBindings"])
    scope = fixture["scope"]
    provider = host["provider"]
    default = fixture["default"]
    worker = folder / "worker.py"
    worker.write_bytes((here / "worker.py").read_bytes())
    worker_digest = hashlib.sha256(worker.read_bytes()).hexdigest()
    registry = [{"id": name, "provider": provider, **fixture["requirement"], "scope": scope,
                 "revision": 1, "ref": name + "_handle"} for name in fixture["connections"]]
    intent = {"version": "probe/1", "adapter": path, "stage": "build",
              "settings": deepcopy(fixture["settings"]),
              "slots": [{"consumer": mapping[k], "provider": provider, **fixture["requirement"]} for k in slots]}
    build = run_adapter(intent)
    snapshots = folder / "initial-review.json"
    for step in fixture["steps"]:
        action = step["action"]
        if action == "revoke":
            target = next(c for c in registry if c["id"] == step["connection"])
            target.update(revoked=True, revision=target["revision"] + 1)
        elif action == "reset":
            for slot in step["remove"]:
                del bindings[slot]
        q = dict(intent, stage="review")
        q["deploy"] = {"scope": scope, "defaults": [default], "connections": registry,
                       "refs": [c["ref"] for c in registry],
                       "bindings": {mapping[k]: v for k, v in bindings.items()}}
        if action == "revoke":
            q["deploy"]["reviewed"] = {"primary": 1, "telemetry": 1}
        result = run_adapter(q)
        expected = dict(zip((mapping[k] for k in slots), (v.split("/") for v in step["expect"])))
        if action == "revoke":
            require(result["error"], "revoked", "wrong refusal")
            require(result["stage"], "deployment", "wrong stage")
            observed = dict(result["unaffected"])
            for entry in result["blocked"]:
                observed[entry["slot"]] = [entry["reason"], entry["source"]]
            require(observed, expected, "lost refusal provenance or silently inherited")
            require(bindings, fixture["initialBindings"], "revocation edited authored assignments")
            if path == "worker":
                # No worker invocation occurs for a blocked review; verify retained counts later.
                require(hashlib.sha256(worker.read_bytes()).hexdigest(), worker_digest, "artifact changed")
        else:
            require(result, {"targets": expected}, "effective assignments or provenance changed")
            if path == "foundation":
                native = project_foundation(default, mapping, bindings)
                projected = native["CShells"]["Shells"]["Default"]["Configuration"]["Elsa"]["Persistence"]["Bindings"]
                diag = {"DiagnosticsStructuredLogsEntityFrameworkCore": "telemetry",
                        "DiagnosticsOpenTelemetryEntityFrameworkCore": "telemetry"}
                require(projected, diag if action == "review" else {}, "native bindings")
                require(native["Elsa"]["Persistence"]["DefaultResource"], "primary", "native root default")
            if path == "worker":
                counts = [{"orders": 1}, {"audit_log": 1, "audit_trace": 1}]
                if action == "reset":
                    counts[0] = {"orders": 2, "audit_log": 1, "audit_trace": 1}
                verify_worker(folder, result["targets"], counts)
        require(run_adapter(intent), build, "deployment edit changed build intent")
        require(intent["settings"], fixture["settings"], "authored settings changed")
        if action == "review":
            snapshots.write_text(json.dumps({"request": q, "result": result}))
        else:
            previous = json.loads(snapshots.read_text())
            require(previous["request"]["deploy"]["connections"][1]["revision"], 1, "historical revision")
            require(run_adapter(previous["request"]), previous["result"], "historical replay")
        print("PASS", path, action, step["expect"])
    require(hashlib.sha256(worker.read_bytes()).hexdigest(), worker_digest, "worker artifact changed")


for name, host in fixture["native"].items():
    with TemporaryDirectory() as tmp:
        check(name, host, Path(tmp))
