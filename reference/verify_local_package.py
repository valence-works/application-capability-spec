"""Inspect an isolated SDK candidate and consumer restore; not a production security check."""
import base64
import hashlib
import json
from pathlib import Path
import sys
import xml.etree.ElementTree as ET
import zipfile

if len(sys.argv) != 4:
    raise SystemExit("usage: verify_local_package.py NUPKG PROJECT_ASSETS_JSON TARGET_FRAMEWORK")
package, assets, target = Path(sys.argv[1]), Path(sys.argv[2]), sys.argv[3]
expected = "ApplicationCapabilities.Core/0.1.0-preview.1"
asset = "lib/net8.0/ApplicationCapabilities.Core.dll"
with zipfile.ZipFile(package) as archive:
    nuspec = ET.fromstring(archive.read("ApplicationCapabilities.Core.nuspec"))
    metadata = nuspec.find("{*}metadata")
    assert metadata is not None
    assert metadata.findtext("{*}id") == "ApplicationCapabilities.Core"
    assert metadata.findtext("{*}version") == "0.1.0-preview.1"
    assert not list(metadata.iterfind(".//{*}dependency")), "Package has dependencies"
    assert [p for p in archive.namelist() if p.startswith(("lib/", "ref/"))] == [asset]
    assert not [p for p in archive.namelist() if p.startswith(("build/", "buildTransitive/", "tools/", "analyzers/", "contentFiles/"))]
graph = json.loads(assets.read_text())
assert set(graph["libraries"]) == {expected}, "Consumer graph contains unexpected libraries"
entry = graph["libraries"][expected]
assert entry["type"] == "package"
digest = base64.b64encode(hashlib.sha512(package.read_bytes()).digest()).decode("ascii")
assert entry["sha512"] == digest, "Restored package differs from local artifact"
assert set(graph["targets"][target]) == {expected}
item = graph["targets"][target][expected]
assert set(item["compile"]) == {asset}, "Wrong compile asset"
assert set(item["runtime"]) == {asset}, "Wrong runtime asset"
print(f"{target}: exact package SHA-512, one restored library and net8.0 asset verified")
print("nuspec: zero package dependencies")
