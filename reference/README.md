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

## Shared callable policy and role control (#6, 2026-12-04)

The policy is extracted unchanged into [BindingResolver.cs](BindingPolicy/BindingResolver.cs), namespace `ApplicationCapabilities.Reference`, Git blob `43fd9107b755e607ae5d53cce02a1a425cf58a4c`. Both executable projects can source-link this exact repository file using a project-relative Compile Include. The reference CLI already does so. No product or host dependency, runtime authorization calls, package publication or stable API. The host supplies its native composition, scope, slot facts, defaults, role/provider constraints, connection facts and explicit binding. Only `ReferenceResolved` permits the caller to project that slot; otherwise use `Status` and `Source` to explain refusal without fallback.

The experiments specialist owns the exact baseline fixture (blob `dd1de868fa5e9e543a46ed790530236d211ce309`) and [role-control overlay](https://github.com/valence-works/application-capability-spec/blob/64e2436588064884a9702e9ceb3787865c637c5b/experiments/cshells-host/read-only-telemetry.json) (blob `87e5363e76c39e15499fef43a76ef0767a261581`). The overlay replaces the single revoke step with a role restriction; its base digest must match the original bytes. The original fixture remains unchanged. The CLI accepts the two paths:

```sh
dotnet restore reference/BindingProbe/BindingProbe.csproj --source https://api.nuget.org/v3/index.json --disable-parallel
DOTNET_ROLL_FORWARD=Major dotnet run --no-restore --project reference/BindingProbe/BindingProbe.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -- /path/to/revoked-binding.json
DOTNET_ROLL_FORWARD=Major dotnet run --no-build --no-restore --project reference/BindingProbe/BindingProbe.csproj -- /path/to/revoked-binding.json /path/to/read-only-telemetry.json
DOTNET_ROLL_FORWARD=Major dotnet run --no-build --no-restore --project reference/BindingProbe/BindingProbe.csproj
```

Observed on the authorized Mac: independently matched all seven input file blob hashes, built exact reference commit `3f65f50b3597d5705c277a0396642e445d0eed5c` for net8.0 with SDK 10.0.404 and isolated NuGet/CLI caches. One sequential build, three console invocations; all exit 0, with no SDK or workload changes. Baseline output was unchanged from the earlier shared sequence. The negative control printed:

```text
foundation/restrict-role/example.workflow/design#store [WorkflowsDesignEntityFrameworkCore]: primary/default
foundation/restrict-role/example.diagnostics/log#store [DiagnosticsStructuredLogsEntityFrameworkCore]: incompatible/explicit
foundation/restrict-role/example.diagnostics/trace#store [DiagnosticsOpenTelemetryEntityFrameworkCore]: incompatible/explicit
worker/restrict-role/example.workflow/design#store [orders]: primary/default
worker/restrict-role/example.diagnostics/log#store [audit_log]: incompatible/explicit
worker/restrict-role/example.diagnostics/trace#store [audit_trace]: incompatible/explicit
```

Both shared sequences: 6 observations and 18 slot assertions passed each. Local no-argument regression: 4 assertions passed. Both sequences restore all three slots to primary only after reset. The overlay changes roles and revision only; telemetry remains present, available and reference-available. The CLI also checks the historical snapshot and retained authored assignments/settings as before. Native host consumption of the shared source, native lifecycle and physical layouts require the separate experiment receipt. This is not a new readiness guarantee or stable wire format.
