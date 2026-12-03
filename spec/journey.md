# Walk one selection through both reviews

This review exercise uses the shipped Elsa Foundation design as prior art. The two connection names and the decisions in the tables are illustrative. Full host support depends on a tested package and adapter revision. [Elsa shared persistence](https://github.com/elsa-workflows/elsa-foundation/blob/bb0796cc1bc87e30553f83e48d3873f8808bf59c/specs/173-shared-persistence/spec.md) · [Program status and merged proof](https://github.com/elsa-workflows/elsa-foundation/issues/1959)

| Screen or CLI step | Action | What a reviewer must be able to see |
| --- | --- | --- |
| Discover | Select workflow persistence in a reviewed catalog. Expand “Included features”. | Task label, catalog and package revision, exact native identities, deliberate choices and dependency paths. An unmapped package retains its technical view. |
| Customize | Enable scripting; leave Jint tuning untouched. Set one permitted tuning field to zero, save, reopen and reset it. | Authored object changes from empty to one property and back to empty. A known native default carries its source. An unknown native default has no fabricated value. |
| Build review | Freeze the selection with logical PostgreSQL slots. | Build-ready when all build checks pass. Deployment still requires a reviewed environment connection. |
| Connections | In staging designate an approved PostgreSQL connection called `primary` for the application’s enrolled relational slots. | The default’s scope, roles, connection revision and affected consumers. Merely registering `primary` leaves the slots unresolved. |
| Exceptions | For the supported two-target layout explicitly assign **both** diagnostics consumers to `telemetry`. | Two explicit bindings, one physical-layout validation result, and the other consumers still inheriting `primary`. |
| Deployment review | Review an approved target projection for the same artifact, then revoke `telemetry` in the fixture. | The historical review retains its inputs. Current review blocks the diagnostics bindings. The artifact is unchanged. |
| Reset | Remove both explicit diagnostics bindings and inspect the resulting review. | The supported shared layout returns. Review names `primary`, the default designation and inherited consumers. Unrelated settings survive. |

### Expand “Included features” in the persistence example

This excerpt uses the exact native IDs from Foundation specification 173. Assume the host evidence supplies the complete enabled set; the excerpt shows three enrolled consumers. Each declares a relational persistence slot with PostgreSQL support.

| Native consumer | Effective connection | Provenance |
| --- | --- | --- |
| `WorkflowsDesignEntityFrameworkCore` | primary | Explicitly designated staging default |
| `DiagnosticsStructuredLogsEntityFrameworkCore` | telemetry | Explicit binding for this consumer |
| `DiagnosticsOpenTelemetryEntityFrameworkCore` | telemetry | Explicit binding for this consumer |

### Counterexamples for wire design and screen review

- Remove only one diagnostics exception. Recompute the whole layout. An individually compatible connection cannot make an unproven physical split ready.
- Keep a compatible default and misspell an explicit connection ID. Surface the failed explicit assignment. Reset is an authored action the operator can review.
- Make the deployment secret reference unavailable. Build can remain ready. Deployment review reports the slot and remedy, without reading or displaying the credential.
- Give two applicable defaults to the same slot. Report the competing designations to authorized reviewers. Do not select according to file or list order.
- Supply an explicitly permitted null through an adapter where null deletes. Preserve null in the authored model and block the lossy projection. Independently verify that false, zero and empty string survive export.
- Supply a legacy package with an ambiguous required flag. Preserve its native configuration and show uncertain metadata. Leave the source of a runtime default unknown.
- Replace workflow persistence with a non-Elsa catalog such as durable order processing. Map its write and audit features to two independently identified relational slots. Repeat default, exception, invalid assignment and reset. Compare the portable decisions and record the native feature names separately.

Screen reviewers should bring back the first place where an operator would have to guess. Record the input, expected view, observed view, underlying field or missing evidence and affected stage. Mockups illustrate interactions; host evidence establishes operational readiness.

## Screen study feedback

The interactive study presents reference, Packboat and Elsa Studio views over shared synthetic state. The designer exercised diagnostics exception and reset, candidate freeze, ambiguity and stale review. Use the [screen study](https://capability-composition-screen-study.sfmskywalker.chatgpt.site) to challenge the following cases before choosing wire fields.

| Action | Exact observation to compare across views |
| --- | --- |
| Bulk-assign telemetry, then reset | Preview the two diagnostic slot keys. The workflow design binding stays inherited. If the selection changes between preview and apply, show the revised affected set before accepting the edit. |
| Clear a Boolean override with an unknown native default | Explicit false is visible before reset. After reset the field is absent from authored settings and its effective value is unknown. An unrelated extension field survives saving and reopening the document. |
| Freeze the candidate, then change a connection | Changing a reviewed connection, default used by a slot, covered reference revision or permission makes deployment approval stale. The frozen build input and artifact stay the same. Editing an unrelated connection does not affect the scoped review. |

This is interaction evidence from the design workstream. A synthetic candidate freeze does not establish image reproducibility or prove that a target can deliver credentials.
