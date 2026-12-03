"""Run the fixture protocol against an external command reading JSON on stdin."""
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile
from copy import deepcopy
import hashlib
import json
import os
import subprocess
import sys

root = Path(__file__).resolve().parent
command = sys.argv[1:] or [sys.executable, str(root / "adapter.py")]
data = json.loads((root / "vectors.json").read_text())
cases = data["cases"]
for case in cases:
    request = deepcopy(data["base"])
    for edit in case["edits"]:
        path = edit.get("set", edit.get("remove"))
        parent = request
        for key in path[:-1]:
            parent = parent[key]
        if "set" in edit:
            parent[path[-1]] = edit["value"]
        else:
            del parent[path[-1]]
    case["input"] = request


def invoke(q):
    run = subprocess.run(command, input=json.dumps(q), text=True, capture_output=True, timeout=10, check=True)
    return json.loads(run.stdout)


def check(actual, expected, label):
    if actual != expected:
        raise AssertionError(label)


for case in cases:
    check(invoke(case["input"]), case["expected"], case["id"])
    print("PASS", case["id"])

with TemporaryDirectory() as tmp:
    q = next(case["input"] for case in cases if case["id"] == "sqlite")
    build = dict(q, stage="build")
    del build["deploy"]
    manifest = json.dumps(invoke(build))
    artifact = Path(tmp) / "notes.pyz"
    with ZipFile(artifact, "w") as package:
        package.write(root / "notes.py", "__main__.py")
        package.writestr("intent.json", manifest)
    digest = hashlib.sha256(artifact.read_bytes()).hexdigest()
    descriptor = q["deploy"]["connections"][0]
    for handle in ("initial_ref", "rotated_ref"):
        descriptor["revision"] += 1
        descriptor["ref"] = handle
        q["deploy"]["refs"] = [handle]
        q["deploy"]["reviewed"] = {"primary": descriptor["revision"]}
        review = invoke(q)
        selected = review["targets"]["notes"][0]
        binding = next(c for c in q["deploy"]["connections"] if c["id"] == selected)
        private_value = str(Path(tmp) / "disposable-private.sqlite")
        vault = {handle: private_value}
        env = {**os.environ, "NOTES_DATABASE": vault[binding["ref"]]}
        cli = [sys.executable, str(artifact)]
        if handle == "initial_ref":
            subprocess.run(cli + ["add", "retained note"], env=env, check=True)
        out = subprocess.check_output(cli + ["list"], env=env, text=True)
        check(out, "retained note\n", "restart/read")
        check(hashlib.sha256(artifact.read_bytes()).hexdigest(), digest, "artifact changed")
        for marker in (handle, private_value):
            for surface in (artifact.read_bytes(), manifest.encode(), json.dumps(review).encode(), out.encode()):
                check(marker.encode() in surface, False, "private marker on public surface")
    print("PASS SQLite CLI add/list/reopen, handle rotation, unchanged artifact and marker scans")
