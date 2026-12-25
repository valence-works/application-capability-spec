# Private incubation checkpoint · 4 December 2026

> Historical record from when this repository was private. The Library file it mentions is not public. The later work moved to [Keelchart](https://github.com/valence-works/keelchart).

**Decision · retain the 4 December snapshot as the private incubation baseline.** Both internal agent readers completed the walkthrough. The shared hesitation calls for clearer screen copy. A genuine independent consumer reading is the next decision point. The wire format and product adoption remain provisional.

## Snapshot

| Material | Pin and scope |
| --- | --- |
| Semantics under review | [Draft at 8dc0c02](https://github.com/valence-works/application-capability-spec/blob/8dc0c02085f5fc525b84555696d27a07fcd230f5/spec/draft.md). This checkpoint records evidence without advancing a version. |
| Portable decision | [CLI at 54fd177](https://github.com/valence-works/application-capability-spec/blob/54fd177027b64c0c0586ae838d804e5663c6e4a4/reference/README.md). The CLI and disposable host compiled the same resolver blob, `43fd9107b755e607ae5d53cce02a1a425cf58a4c`. |
| Native observation | [CShells 0.0.31 role-control transcript at 52bf4e3](https://github.com/valence-works/application-capability-spec/blob/52bf4e3fe7bb5ab944540f535a4d1dbc69173b20/experiments/cshells-host/read-only-observed.jsonl). Roles and availability came from a fixture authority. |
| Design artifact | Private Library file `diagnostics-recovery.html`, version 0, 14,916 bytes. The embedded review, role-restriction and reset records match all fields in the three transcript records. The designer’s browser pass covers the local interaction. The task label and catalog mapping are proposed. [Walkthrough scope](https://github.com/valence-works/application-capability-spec/issues/8) |

## Facilitator answer key

- **Selection.** The host requested RecordingDesign and RecordingTrace. Trace brought in RecordingLog. Log was implicitly enabled while its persistence slot still had an explicit connection assignment.
- **Refusal.** The candidate’s log and trace slots need write access. Both retained their explicit assignments to the available, read-only telemetry connection. Design remained on the designated primary default. The candidate stopped at preparation with zero new constructors or registrations. Generation 1 retained its earlier primary/telemetry/telemetry registrations. Current database access is unknown.
- **Authored edit.** Preview identifies `example.diagnostics/log#store` and `example.diagnostics/trace#store`. Confirm deletes only these two entries. Save serializes the draft to this browser tab’s session storage and closes the editor. Reopen reads it back and compares the entire object against the expected draft. Scope, the primary designation, explicit false, zero, the extension field and the frozen selection intent survive. The frozen intent is illustrative and has no artifact digest.
- **Separate host action.** Saving changes the local draft. The later reset/reload in the pinned transcript produced generation 3 with all three registrations on primary. The walkthrough displays that observation. It performs no deployment.

## Internal reader findings

The Packboat and Elsa agents separately read the reader-facing HTML and replayed its handlers without opening the facilitator answers. Both initially hesitated at the same point: how could Log be enabled implicitly and still have an explicit storage assignment? Both then correctly explained the rejected candidate and the retained generation 1. Each predicted that reset would remove exactly `example.diagnostics/log#store` and `example.diagnostics/trace#store` and preserve the other authored state. The reopened draft matched that prediction. Packboat additionally requested a visible prototype label for `frozenBuildIntent`.

The designer’s earlier browser fidelity check covers the local interaction. The two agent passes add evidence about the text and handler behavior. Those readers did not exercise browser rendering, and human comprehension remains untested. These observations are internal, role-based feedback.

## Design follow-up and stop decision

The [private designer handoff](https://github.com/valence-works/application-capability-spec/issues/8#issuecomment-7397535306) requests two copy edits. On the Log row, show **Why enabled** (required by Trace) alongside **Storage assignment** (explicitly set to telemetry). In the saved-draft view, label `frozenBuildIntent` as **Frozen build intent (prototype representation)**. Version 0 above remains the reviewed baseline.

Pause specification and implementation work here. Resume when a genuine independent consumer has used the [reader brief](2026-12-04-reader-brief.md) and identified a concrete question or discrepancy. No new binding experiment, stable schema or product integration follows from these readings.
