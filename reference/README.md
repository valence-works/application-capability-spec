# Private core preview package

The first packable core candidate implements only the pure binding slice from the draft. Package ID `ApplicationCapabilities.Core`, version `0.1.0-preview.1`, single `net8.0` library asset, assembly `ApplicationCapabilities.Core`; namespace `ApplicationCapabilities.Reference`. The existing resolver source is unchanged (Git blob `43fd9107b755e607ae5d53cce02a1a425cf58a4c`). No CShells or product package reference, host startup, settings serializer, secret lookup, package feed access or stable API. The caller provides the facts; the resolver does not certify their authority or deployment readiness.

The existing reference CLI now consumes an exact local package reference instead of source-linking. Existing fixture outputs and arguments are unchanged. `--inspect-package` separately verifies loaded assembly identity, the preview version and BCL-only assembly references. Older source-link receipts below are historical; pack and restore before running the current CLI.

## Reproduce in isolated scratch

From a checkout of this branch, with .NET SDK 10 or compatible SDK, use a fresh temporary package feed and separate consumer restore caches. The baseline and role overlay paths refer to the experiment-owned, unmodified files identified below; fetch them at their pinned commits. Never push the resulting package to a feed.

```sh
scratch=$(mktemp -d)
export DOTNET_CLI_HOME="$scratch/cli-home"
export NUGET_PACKAGES="$scratch/pack-cache"
dotnet restore reference/BindingPolicy/ApplicationCapabilities.Core.csproj --source https://api.nuget.org/v3/index.json --disable-parallel
dotnet pack reference/BindingPolicy/ApplicationCapabilities.Core.csproj --no-restore --output "$scratch/feed"
package="$scratch/feed/ApplicationCapabilities.Core.0.1.0-preview.1.nupkg"
# Make separate clean consumer copies, without the core source.
for target in net8.0 net10.0; do
  consumer="$scratch/consumer-$target/reference"
  mkdir -p "$consumer"
  cp -R reference/BindingProbe reference/fixtures "$consumer/"
  export NUGET_PACKAGES="$scratch/cache-$target"
  project="$consumer/BindingProbe/BindingProbe.csproj"
  dotnet restore "$project" -p:TargetFramework="$target" --source "$scratch/feed" --source https://api.nuget.org/v3/index.json --disable-parallel
  python3 reference/verify_local_package.py "$package" "$consumer/BindingProbe/obj/project.assets.json" "$target"
  dotnet build "$project" --no-restore -p:TargetFramework="$target"
done
```

Run each compiled consumer DLL through its corresponding installed runtime (not major roll-forward):

```sh
# Substitute the actual host path for runtime 8 or 10; fixture variables are absolute paths.
"$runtime" "$consumerDll" --inspect-package
"$runtime" "$consumerDll"
"$runtime" "$consumerDll" "$baselineFixture"
"$runtime" "$consumerDll" "$baselineFixture" "$roleOverlay"
```

The Python verifier is a development-only inspection utility, not a core runtime dependency. It compares the package SHA-512 to the restore graph, validates the zero-dependency nuspec, confirms the sole library and exact compile/runtime asset, and excludes build/analyzer/tools/content assets. The in-process inspection checks the loaded assembly rather than relying solely on the NuGet metadata.

## Installed-package observations (2026-12-05)

Exact code commit `7fb6be455ccac4cd6fd57206f29ec6c04201e7d4` was fetched into isolated Mac scratch; ten Git blob hashes matched (including both experiment fixtures). One pack and two sequential isolated consumer builds (SDK 10.0.404, macOS arm64, 0 compiler warnings/errors) succeeded. Each clean restore contained one package library, matched the local nupkg SHA-512 and selected the same `lib/net8.0/ApplicationCapabilities.Core.dll`; the nuspec had zero package dependencies. The local nupkg SHA-256 was `4af791bee6a361c33c8c61964a2ac61dab6e797ce8206283fa9c6bf110914570`, and the compiled library SHA-256 was `c71ab5e12470ffb296a7069e4fddc5eb46b469a4851164ea199cf907387e4595`. This identifies the local test artifact, not a distributed package or a reproducibly built hash.

| Consumer target | Actual runtime | Package inspection | Original / baseline / role |
| --- | --- | --- | --- |
| net8.0 | .NET 8.0.34 | Pass | 4 / 18 / 18 |
| net10.0 | .NET 10.0.15 | Pass | 4 / 18 / 18 |

Both consumer processes independently loaded the installed `ApplicationCapabilities.Core` assembly at version `0.1.0-preview.1`, referencing only `System.Collections,System.Linq,System.Runtime`. Native .NET 8.0.34 was downloaded from the official release metadata into the same private scratch directory, SHA-512-verified, and invoked directly; no global runtime or SDK installation/upgrade. .NET 10.0.15 used the existing installation. Both native runtime targets passed all 40 slot assertions each, and the two targets' stdout was byte-for-byte equal for all three fixture modes:

| Output | SHA-256 |
| --- | --- |
| Original | `9c7a0a451b045c7cff921d9485c94e1078615483a8b3cb0fc6530685ad9316b8` |
| Baseline | `dc6e2374e7d92c6648f97cdaf22afb3322be63abaf70c9c52f831bb71a855982` |
| Role control | `981af3c904b8f95fedd8f49c6877c52fe5e6544943b9d10b5de59313762da555` |

The SDK emitted a workload verification advisory and pack reported missing package README metadata; neither invalidated the build or the runs. Package licensing, distribution and release-grade metadata remain explicit owner gates. Other platforms/TFMs, broader SDK semantics, independent Python conformance, the optional native adapter, product adoption and target readiness are not established by this test. The core policy stayed byte-identical; the existing independent conformance workstream owns its fixtures and expected results.

---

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
