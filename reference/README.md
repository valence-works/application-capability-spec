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

## Cross-workstream replay (2026-12-04)

The experiments workstream owns the fixture, not this reference probe. Use the exact [shared sequence](https://github.com/valence-works/application-capability-spec/blob/94d99bb5bc77093de60434e5143c1d32d175443a/conformance/revoked-explicit/revoked-binding.json) at experiment commit `94d99bb5bc77093de60434e5143c1d32d175443a`, Git blob `dd1de868fa5e9e543a46ed790530236d211ce309`. The earlier single-slot fixture remains a local regression test only. Do not copy or regenerate the shared fixture; supply its file path directly to the same entry point.

```sh
dotnet run --project reference/BindingProbe/BindingProbe.csproj -- /absolute/path/to/revoked-binding.json
```

On the authorized Mac, source commit `c7c1e5b82a5647240f6e7b8c2bc45fed09ec8aab` and the shared fixture were read from their exact Git commits, independently checked against blob hashes, and built unchanged for net8.0 with SDK 10.0.404, isolated restore and `DOTNET_ROLL_FORWARD=Major` (installed runtime 10.x). A single sequential build and two console runs completed successfully. The original no-argument regression passed 4/4; the shared fixture returned exit 0:

| Mapping | Review (workflow, log, trace) | Revoke telemetry | Remove both exceptions |
| --- | --- | --- | --- |
| Foundation | primary/default, telemetry/explicit, telemetry/explicit | primary/default, revoked/explicit, revoked/explicit | primary/default, primary/default, primary/default |
| Worker | primary/default, telemetry/explicit, telemetry/explicit | primary/default, revoked/explicit, revoked/explicit | primary/default, primary/default, primary/default |

```text
6 shared-fixture observations; 18 slot assertions passed.
4 fixture assertions passed.
```

Each portable slot is logged with its exact native ID from the fixture. Revocation preserved both explicit keys; only reset removed them. The probe independently replays the historical input/result and retains its revision, and the input settings object stays unchanged. It does **not** claim real build artifact reproducibility, deployment-stage approval, native feature closure, physical store layout, runtime secret injection, a live CShells host or real database behavior. Its authorization and connection evidence are supplied by the fixture. The experiment team's separate worker/SQLite and Foundation native-file projection evidence remains the source for those narrower adapter claims. Native .NET 8 runtime execution is still unverified.
