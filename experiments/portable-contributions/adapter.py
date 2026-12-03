"""Controlled adapter. Format and failure names are experimental."""
import json
import sys

DIAGNOSTICS = {"DiagnosticsStructuredLogsEntityFrameworkCore", "DiagnosticsOpenTelemetryEntityFrameworkCore"}


def resolve(q):
    if q["version"] != "probe/1":
        return {"error": "version"}
    if q["stage"] == "build":
        return {"settings": q["settings"], "slots": q["slots"]}
    d = q["deploy"]
    if d.get("injection") is False:
        return {"error": "injection"}
    catalog = {item["id"]: item for item in d["connections"]}
    targets = {}
    revoked = []
    for slot in q["slots"]:
        name = slot["consumer"]
        if name in q.get("legacy", {}):
            return {"error": "ownership"}
        if name in d["bindings"]:
            target, source = d["bindings"][name], "explicit"
            if not isinstance(target, str) or not target:
                return {"error": "invalid"}
        else:
            if not d["defaults"]:
                return {"error": "unresolved"}
            if len(d["defaults"]) != 1:
                return {"error": "ambiguous"}
            target, source = d["defaults"][0], "default"
        if target not in catalog:
            return {"error": "missing"}
        descriptor = catalog[target]
        if descriptor["scope"] != d["scope"] or any(
            descriptor[k] != slot[k] for k in ("provider", "role", "type")
        ):
            return {"error": "incompatible"}
        if descriptor.get("revoked"):
            revoked.append({"slot": name, "source": source, "reason": "revoked"})
            continue
        if descriptor["ref"] not in d["refs"]:
            return {"error": "reference"}
        if target in d.get("reviewed", {}) and d["reviewed"][target] != descriptor["revision"]:
            return {"error": "stale"}
        targets[name] = [target, source]
    if revoked:
        # This probe receives an authorized catalog view. Suppress target details on refusal.
        return {"error": "revoked", "stage": "deployment", "blocked": revoked, "unaffected": targets}
    if q["adapter"] == "foundation":
        for diagnostics in (True, False):
            partition = {pair[0] for name, pair in targets.items() if (name in DIAGNOSTICS) == diagnostics}
            if len(partition) > 1:
                return {"error": "layout"}
    return {"targets": targets}


if __name__ == "__main__":
    print(json.dumps(resolve(json.load(sys.stdin))))
