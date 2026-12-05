# Disposable CShells binding host

The current fixture consumes the private CShells adapter through a NuGet PackageReference. Use the [installed adapter instructions](../../adapters/CShells/README.md) to reproduce the current acceptance runs. This fixture owns the single preparer, recording features, simulated authority and unchanged transcript oracles.

## Historical PR #7 source-linked experiment

PR #7 source-links the Reference workstream's provisional policy. For a clean experiment checkout that does not yet include Reference PR #3, stage its exact file first in a disposable checkout:

```sh
git fetch origin refs/pull/3/head
git restore --source=b8271d5a5d42e600d5e52b98c6fb05a185ae970d --worktree -- reference/BindingPolicy/BindingResolver.cs
git hash-object reference/BindingPolicy/BindingResolver.cs
```

The expected Git blob is `43fd9107b755e607ae5d53cce02a1a425cf58a4c`. Both the CLI and host compile this one file. From the repository root, with the .NET 10 SDK installed, run:

```sh
dotnet restore experiments/cshells-host/Host.csproj --disable-parallel
dotnet run --no-restore --project experiments/cshells-host/Host.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -- conformance/revoked-explicit/revoked-binding.json
```

The process checks the byte digest of the [shared fixture](../../conformance/revoked-explicit/revoked-binding.json) before activation. The three experiment-owned feature IDs differ from the Foundation example. The shell requests RecordingDesign and RecordingTrace; RecordingTrace depends on RecordingLog. One host-owned preparer checks the final enabled and implicit IDs, applies a patch to native configuration, or refuses the candidate. Each recording feature registers the handle it actually received. The runner reads those registrations from the active shell service provider.

## Observed December 4, 2026

A single Linux cloud process used SDK 10.0.100 and Microsoft.NETCore.App 10.0.0. NuGet resolved CShells and CShells.Abstractions to 0.0.31. The CShells package SHA-512 from project.assets.json was `0BzVoyFzBjhs6GeyFkOlsNC/0708/M0eS86d3nuQ/iSCUAcd/qcCbbVCE/0cY+1Awyu/awYkHIjIPRT1PQ8mgQ==`. The fixture Git blob was `dd1de868fa5e9e543a46ed790530236d211ce309`. The final build/run and a second `--no-build` invocation both exited zero with identical [process stdout](observed.jsonl). The cloud run used a scratch SDK and package cache with the public NuGet v3 source.

| Public entry point | Active generation | Candidate constructions / registrations | Active design, log, trace handles |
| --- | --- | --- | --- |
| ActivateAsync with two explicit exceptions | 1 | 3 / 3 | primary, telemetry, telemetry |
| ReloadAsync after fixture authority revokes telemetry | 1, same object | 0 / 0 | primary, telemetry, telemetry |
| ReloadAsync after deliberate removal of both explicit keys | 3, new object | 3 / 3 | primary, primary, primary |

During the refused attempt the preparer saw RecordingLog as implicit; both explicit keys remained present, primary remained eligible and the returned reload had no new shell or drain. The recorded candidate event list contained exactly `prepare`. The log and trace values visible in generation 1 are historical active registrations. After reset, telemetry remained revoked. Fresh feature registrations carried primary. The design feature bound authored false and zero over its native true and 99 initializers. The full fixture settings, including its extension field, traveled through an opaque shell configuration string. This experiment does not test arbitrary nested native binding or a live settings editor.

The `decisions` field records the candidate decision per portable slot. `observedHandles` records the current active generation's service registrations by experiment-native ID. During refusal they describe different generations. In the original #4 implementation the preparer owned the local policy and labeled the refusal at deployment stage; CShells supplies dependency expansion, configuration binding, invocation ordering, refusal propagation and generation replacement/retention. The fixture authority holds logical handles in memory. There is no database, credential delivery, external access-control check, Packboat artifact or Elsa runtime in this experiment. The reference workstream owns comparison of this transcript with its planner output.

[Harness brief](https://github.com/valence-works/application-capability-spec/issues/4) · [CShells public entry-point precedent](https://github.com/valence-works/cshells/blob/b7611aadb49789d3b282749df18ffe68d0eacec5/tests/CShells.Tests/Integration/Lifecycle/ShellSettingsPreparationTests.cs)

## Shared resolver and available read-only control (#6)

Run the baseline command above, followed by:

```sh
dotnet run --no-build --no-restore --project experiments/cshells-host/Host.csproj -- conformance/revoked-explicit/revoked-binding.json experiments/cshells-host/read-only-telemetry.json
```

The original fixture and JSONL receipt retain their exact bytes. The [overlay](read-only-telemetry.json) replaces only the revoke step. The host supplies its actual closure, native identity mapping and synthetic connection descriptors, calls `BindingResolver.Resolve` for each portable slot, refuses the candidate if any slot fails, and projects accepted handles through CShells. The implementation of default selection, compatibility and refusal reason is [Reference's source file](https://github.com/valence-works/application-capability-spec/blob/b8271d5a5d42e600d5e52b98c6fb05a185ae970d/reference/BindingPolicy/BindingResolver.cs). The reference CLI at `3f65f50b3597d5705c277a0396642e445d0eed5c` and the host both used Git blob `43fd9107b755e607ae5d53cce02a1a425cf58a4c`. The host and CLI each compile their own executable; reuse here is at the source level.

**Observed on Linux, 2026-12-04.** SDK 10.0.100, .NET 10.0.0 and CShells 0.0.31. Restore used isolated cloud caches, the NuGet v3 endpoint, disabled parallel restore and `-p:NuGetAudit=false`. One host build, then two scenarios using the same binary. Both exited zero. Baseline stdout matched [the original receipt](observed.jsonl) byte for byte. The [new process stdout](read-only-observed.jsonl) records synthetic authority facts and current active registrations independently.

| Operation | Candidate results for design / log / trace | Active generation | New constructors / registrations |
| --- | --- | --- | --- |
| Initial review | primary/default · telemetry/explicit · telemetry/explicit | 1 | 3 / 3 |
| Telemetry roles change from rw to ro | primary/default · incompatible/explicit · incompatible/explicit | 1, same object | 0 / 0 |
| Remove both explicit keys | primary/default · primary/default · primary/default | 3 | 3 / 3 |

During refusal, both explicit keys survived. Telemetry stayed present, authorized, available and reference-available. The design slot still had an eligible default. Generation 1's registrations still held the original telemetry handles. With telemetry still read-only, the reset generation observed primary on all three features. The host's portable results agree with the [reference CLI receipt for both mappings](https://github.com/valence-works/application-capability-spec/blob/54fd177027b64c0c0586ae838d804e5663c6e4a4/reference/README.md#shared-callable-policy-and-role-control-6-2026-12-04). This demonstrates code reuse and host configuration behavior using supplied facts. It does not establish database-enforced permissions or external authorization.

## Omitted dependency-enabled participant

Architecture accepted the adapter at `738b041` for a bounded private trial. The fixture now has a negative control for the boundary between portable projection and host admission. Pack the core from reference PR #12 at `a49e0a28c09112b83b28ea35f6c91875e5afe970` and the adapter at the reviewed revision. Use those two archives for the installed-package restore. After building this host, run:

```sh
dotnet run --no-build --project experiments/cshells-host/Host.csproj -- conformance/revoked-explicit/revoked-binding.json --omit-implicit
```

The first activation enrolled all three slots. A reload kept RecordingTrace’s native dependency on RecordingLog and deliberately omitted only its submitted mapping. The installed adapter returned a two-entry patch for the mappings it received. The host compared the actual enabled feature set and its independent, fixture-owned table of participating feature/slot pairs with the submitted pairs. It found `example.diagnostics/log#store` missing, refused before any candidate construction or registration, and retained generation 1 and its telemetry handle. The two existing lifecycle transcripts still matched byte for byte. The separate `--projection-checks` control also proves that a caller can change the native reference name without changing a portable decision, and that an inconsistent scalar in composed shell configuration refuses projection.

This comparison covers only the participating slots declared by the fixture. Product owners must obtain their own versioned enrollment inventory and authoritative reference-name map. Native features with no enrolled slots keep their native behavior. A host needs separate evidence for root fallback, target injection and the name the activated consumer actually observes.
