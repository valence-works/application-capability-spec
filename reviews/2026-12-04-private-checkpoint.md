# Private incubation checkpoint · 4 December 2026

**Decision: ready for internal Packboat and Elsa reader review.** The designer completed the #8 walkthrough and browser fidelity check. The specification reviewer compared the saved file with the pinned native receipt and inspected its preview, confirm, save and reopen handlers. The two internal reader perspectives are pending. External consumer feedback and product adoption are unassessed.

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

## Decision after the readers respond

Use the [reader brief](2026-12-04-reader-brief.md) separately for each perspective and capture the unprompted answer before showing this key. If both perspectives can explain the failure, identify the retained generation and predict the lossless two-key edit, record the findings and retain this snapshot as the private review baseline. A missing label or misleading grouping calls for a screen correction. A decision that requires evidence the model cannot represent calls for one documented contract question and a targeted follow-up. If a reviewer infers more than the native evidence supplies, record where that inference began.

No additional implementation or binding experiments are justified before these readings. The screen’s intelligibility remains the open question. Licensing, a stable exchange format, external review and product integration are separate decisions.
