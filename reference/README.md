# Binding reference probe

Incubation only. This small BCL-only .NET 8 console probe exercises the observable behavior in draft §3, especially a revoked explicit assignment coexisting with a compatible designated default. It does not define a wire format or certify deployment readiness.

Run from the repository root:

```sh
dotnet run --project reference/BindingProbe/BindingProbe.csproj
```

Shared experimental fixture: [revoked-explicit-binding.json](fixtures/revoked-explicit-binding.json). It can be consumed independently by a CShells or non-CShells experiment: the same portable slot maps to illustrative native identities AuditWriter and audit_sink. Expected behavior:

1. The explicitly assigned secondary connection is revoked. Preserve the explicit source and fail in place. Do not switch to primary.
2. The operator intentionally removes the explicit assignment. Re-evaluate the designated default; primary is now resolved at the reference level.

The fixture contains only availability flags, not secret references or secret values. The probe checks authorized visibility, exact identity, scope, type, provider and role; it does not obtain native closure, prove topology, verify current revisions, retrieve credentials or perform deployment. The field `referenceResolved` records only resolution of the reference, not deployment-stage readiness. The mapping loop proves consistency of a pure resolver, not either host adapter. Native-path conformance owners can reuse the fixture without adopting these provisional model names.

## Observed validation (2026-12-03)

Exact source at commit `ce3ace27a7d0ea36b60680f1dcafddcb5b2d48aa` was fetched into a private temporary directory on the authorized Mac. The three project/fixture files matched their Git blob hashes: project `d0c2fd7d37bcd72f1d6f627cf7eb1e55fbdf03ad`, source `3ed610ccc1dda6010986d41ef1c4b0a764578c93`, fixture `bca273310e92e4fdc255b11934161eec151adeb7`. No existing working tree or product was changed.

The installed SDK was 10.0.404; the project compiled unchanged for net8.0 after restoring its targeting packs in the temporary directory. The available runtime was 10.0.15, confirmed by host tracing. The run used `DOTNET_ROLL_FORWARD=Major` because an 8.x runtime was not installed.

```sh
dotnet restore reference/BindingProbe/BindingProbe.csproj --source https://api.nuget.org/v3/index.json --disable-parallel
DOTNET_ROLL_FORWARD=Major dotnet run --no-restore --project reference/BindingProbe/BindingProbe.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false
```

Exit code 0; console output:

```text
cshells/AuditWriter: valid default but revoked explicit: revoked (explicit)
cshells/AuditWriter: intentional reset: resolved-reference (default)
worker/audit_sink: valid default but revoked explicit: revoked (explicit)
worker/audit_sink: intentional reset: resolved-reference (default)
4 fixture assertions passed.
```

A second direct invocation of the compiled DLL returned the same output. Restore reported an SDK workload verification advisory but succeeded; no workloads were installed or updated. The result proves actual C# compilation and console behavior under runtime roll-forward. Native .NET 8 runtime execution and either actual native adapter remain unverified.
