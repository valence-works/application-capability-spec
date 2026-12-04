# Disposable CShells binding host

From the repository root, with the .NET 10 SDK installed, run:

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

The `decisions` field records the candidate decision per portable slot. `observedHandles` records the current active generation's service registrations by experiment-native ID. During refusal they describe different generations. The preparer owns the local policy and labels the refusal at deployment stage; CShells supplies dependency expansion, configuration binding, invocation ordering, refusal propagation and generation replacement/retention. The fixture authority holds logical handles in memory. There is no database, credential delivery, external access-control check, Packboat artifact or Elsa runtime in this experiment. The reference workstream owns comparison of this transcript with its planner output.

[Harness brief](https://github.com/valence-works/application-capability-spec/issues/4) · [CShells public entry-point precedent](https://github.com/valence-works/cshells/blob/b7611aadb49789d3b282749df18ffe68d0eacec5/tests/CShells.Tests/Integration/Lifecycle/ShellSettingsPreparationTests.cs)
