# Where the application platform ends

**Strategic exploration · 3 December 2026.** Elsa can ship a useful workflow engine with activities, persistence and integrations selected for its users. Packboat can assemble, deploy and operate an application using independently usable packages. Each is a consumer of the Application Capability Specification. Another composition tool or a hand-built host can consume the same declarations.

## Dependency direction

Solid arrows mean “uses” and point toward the dependency. Dotted arrows describe build output and optional adoption. The diagram shows the proposed package boundaries for an agent example. It makes no claim about the current package graph.

```mermaid
flowchart TD
    PB["Packboat composition and operations"] --> Plan["Portable planner"]
    ES["Elsa Studio composition view"] -.-> Plan
    Other["Another tool or CLI"] --> Plan
    Plan --> Contract["Application Capability Specification"]
    PB --> NP["Nuplane package resolution"]
    PB -.->|produces| App["Application artifact"]
    App --> Host["Application-owned host and configuration"]
    Host --> Core["Host-agnostic agent or persona library"]
    Host -.->|optional| Feature["CShells feature package"]
    Feature --> Core
    Feature --> CS["CShells composition runtime"]
    Host -.->|optional| Activity["Elsa agent activity adapter"]
    Activity --> Core
    Activity --> Elsa["Elsa workflow engine"]
```

A plain application can call the agent library directly. A CShells feature can register the same service in a shell. An Elsa activity can translate workflow input, cancellation and results into calls to that service. A battery-included Elsa distribution can select all three where appropriate. The agent library has no reason to reference the workflow engine, the portal or a shell lifecycle. A publisher can supply metadata in a sidecar so the base package also runs without the planner. Secret and connection packages can expose provider abstractions, while the target retains authorization and credential delivery.

## Applying the boundary to current decisions

| Existing work | Implication |
| --- | --- |
| Packboat capability authoring, shared connections and deployment | Keep the portal’s existing reviewed build and deployment path. Use its own resource identities and authority to furnish scoped evidence to the planner. Export a runnable application plus its documented target configuration. Packboat remains an optional operator after deployment. The dependency on a chosen database or external secret provider still exists. [Architecture #79](https://github.com/valence-works/packboat/issues/79) · [Shared connections #78](https://github.com/valence-works/packboat/issues/78) · [Deployment blueprint #50](https://github.com/valence-works/packboat/issues/50) |
| Elsa 4 composition and tooling | Continue delivered persistence and native feature behavior. Keep proven co-location rules and runtime/management agreement in the Elsa adapter. A packaged default host can select workflow batteries that a smaller host omits. [Runtime composition #1959](https://github.com/elsa-workflows/elsa-foundation/issues/1959) |
| Elsa workflow integrations | Workflow activities, author-facing connection selection and execution semantics belong to the integration. A generic client, connection manager or secret-provider library can serve other hosts. Infrastructure connection approval does not authorize a workflow author to use an external account. Preserve the separate identities, roles and lifecycles. [Integration initiative #6345](https://github.com/elsa-workflows/elsa-foundation/issues/6345) |
| Forms, agents and personas | A forms library could validate and render a form in a plain app. An Elsa user-task adapter owns workflow suspension, task identity, authorization and resumption. Likewise, the agent library owns its domain API and the activity adapter owns workflow execution semantics. Existing user-task and Studio behavior is compatibility evidence for any future split. [Forms and user-task journey #6206](https://github.com/elsa-workflows/elsa-foundation/issues/6206) |
| Nuplane and CShells | Preserve existing package identities, package capability selection, shell features and activation hooks. Sidecars and host adapters can supply portable identities even for packages that predate the standard. [Contribution ownership](contribution-ownership.md) |

## Migration options

1. **Describe existing packages in place.** Map a pinned package to an external contribution declaration and verify exact native IDs through its existing entry point. This is the least disruptive option for current GA work. It demonstrates portability of planning while existing runtime dependencies stay observable.
2. **Start a new reusable service as an independent package.** For the next independently justified agent or forms feature, implement a direct class-library API first. Add a CShells feature or an Elsa adapter when a real consumer needs it. Use the same library in a plain host and in a workflow. The additional packages bring versioning and ownership costs, so create them only for evidenced consumers.
3. **Extract an established service incrementally.** First characterize existing APIs, DI defaults, feature IDs, stored identifiers, authorization and migration behavior. Introduce a compatible façade at the existing package/API boundary and move one implementation behind it. Verify both hosts against the same data contract and rollback path. This requires the product maintainer’s separate roadmap decision. A new build or mapping must never silently relocate persisted data.

## Tensions for reviewers

- **Standalone operation and revocation.** The produced app can depend on its chosen database and a target-owned identity/secret authority. If it must call Packboat on every startup or refresh to obtain secrets, that deployment mode has a Packboat runtime dependency. Publish that fact. A standalone proof should start and restart the same artifact through its documented native entry point with Packboat unavailable, exercise a real operation, then revoke or rotate a disposable reference via the target and check the stated behavior. An exported configuration containing credentials would fail the proof.
- **Batteries included and independent packages.** A useful default distribution can select optional packages. Introducing a mandatory engine-to-platform dependency just to supply a default would reverse the proposed direction. Check the transitive package graph of the base library and the minimal engine as well as the default host.
- **Similar product screens and separate authorizations.** Packboat and Elsa Studio can show the same contribution IDs, default provenance and reset behavior. Operator approval for an infrastructure slot and workflow-author access to a service connection need distinct checks even when both point at the same resource.
- **Review refusal and existing access.** The conformance fixture exercises admission of a proposed deployment. Refusing a new generation leaves open a separate question: whether an already active generation retains access. The target's credential and session policies govern that outcome.

## Binding evidence at 4 December 2026

Both implementations consumed the experiment-owned fixture at Git blob `dd1de868fa5e9e543a46ed790530236d211ce309`. The reference specialist recorded the run at `1e01ea7`. The specification workstream independently reran both entry points in isolated checkouts of those pinned commits. [Fixture and Python harness](https://github.com/valence-works/application-capability-spec/tree/94d99bb5bc77093de60434e5143c1d32d175443a/conformance/revoked-explicit) · [.NET commands and evidence](https://github.com/valence-works/application-capability-spec/blob/1e01ea7a6bf0606a426ef4eb0b37cb04dce26fc9/reference/README.md)

| Action | Inherited design slot | Explicit log and trace slots | Effect on authored intent |
| --- | --- | --- | --- |
| Review | Primary from scoped default | Telemetry from explicit assignments | Both keys present |
| Revoke telemetry | Primary from the same default | Both report revoked, with explicit provenance | Both keys retained |
| Deliberately reset log and trace | Primary from the same default | Both inherit primary | Only those two keys removed |

The Python harness passed all six observations across two mappings and three steps. It checked Foundation configuration projection and exercised a worker in fresh processes with disposable SQLite storage. The .NET console passed 18 slot checks across the same six observations and all four checks in its earlier single-slot regression. The .NET 8 project ran on .NET 10 under major-version roll-forward. Both runs preserved historical inputs and the fixture's sparse settings. Agreement supports the precedence and reset rules in [draft §3](../spec/draft.md). The fixture field names remain provisional.

### Disposable CShells 0.0.31 host

The host ran the same input through the public registry. It requested `RecordingDesign` and `RecordingTrace`; dependency expansion supplied `RecordingLog`. On each attempt the preparer saw all three identities, including the implicit log feature. The harness read the accepted handles back from services registered by the active features. [Harness, package pin and commands](https://github.com/valence-works/application-capability-spec/tree/83146016b0fa925fc7a373a986ee58c8e025d16c/experiments/cshells-host)

| Registry operation | Candidate constructors / registrations | Generation available after the call | Handles observed in that generation (design, log, trace) |
| --- | --- | --- | --- |
| Activate with both exceptions | 3 / 3 | 1 | primary, telemetry, telemetry |
| Reload after revocation | 0 / 0 | 1, same shell object | primary, telemetry, telemetry |
| Reload after removing both explicit bindings | 3 / 3 | 3, new shell object | primary, primary, primary |

The reference workstream reported **48/48 comparisons**. The specification workstream separately compared all nine candidate slot decisions in the committed host transcript with the reference CLI stdout and checked the lifecycle counts. The two revoked slots retained their explicit keys. The unaffected slot still resolved to primary in the candidate. The refused attempt emitted only the preparation event. Authored false and zero reached native registration; the extension object travelled as opaque configuration. [Host transcript](https://github.com/valence-works/application-capability-spec/blob/83146016b0fa925fc7a373a986ee58c8e025d16c/experiments/cshells-host/observed.jsonl) · [Reference stdout](https://github.com/valence-works/application-capability-spec/issues/4#issuecomment-7397003058)

This establishes post-expansion preparation, native binding and generation retention/replacement for this host and fixture. The preparer computed binding policy and supplied the deployment-stage refusal label. Its authority held logical handles in memory. The log and trace handles visible after refusal belonged to the prior generation. Whether those handles still authorize an external operation requires evidence from the target.

### One binding implementation in two entry points

Experiment #6 replaced the disposable host’s local binding rule with the same source file compiled by the reference CLI. The CLI accepts supplied connection facts. The host additionally obtains native closure, maps consumer IDs, projects accepted handles and controls activation through its registry. Both builds consumed Git blob `43fd9107b755e607ae5d53cce02a1a425cf58a4c`. This demonstrates source reuse for the binding decision. The arrangement uses a repository-local compile link; PR #7 documents how to restore the pinned reference file in its stacked checkout. [Callable policy](https://github.com/valence-works/application-capability-spec/blob/54fd177027b64c0c0586ae838d804e5663c6e4a4/reference/BindingPolicy/BindingResolver.cs) · [Host project and reproduction](https://github.com/valence-works/application-capability-spec/tree/52bf4e3fe7bb5ab944540f535a4d1dbc69173b20/experiments/cshells-host)

| Supplied telemetry facts at review | Decision for each explicit diagnostics slot | Effect on the candidate and active host |
| --- | --- | --- |
| Revoked; a compatible default still exists | Revoked, explicit source | Candidate refused; the existing generation retains its previous registrations. |
| Present, available, reference available, allowed in staging, read-only role; writes required | Incompatible role, explicit source | Candidate refused before construction or registration. The inherited design slot still resolves to primary. |
| Same read-only connection after both exceptions are deliberately removed | Primary from the designated default | The next accepted generation observes primary on all three native features. |

The specification workstream independently built the CLI at `54fd177` and the host at `52bf4e3` with SDK 10.0.404. The CLI’s net8.0 target ran with major-version roll-forward. Baseline, role control and single-slot regression passed 18, 18 and 4 assertions respectively. Two runs of the same CShells 0.0.31 host binary produced byte-identical copies of the two committed transcripts. For both scenarios all nine host slot decisions matched each CLI mapping. On refusal only preparation ran, both explicit keys remained and generation 1 stayed active. Reset created generation 3. The role and availability facts were supplied in memory. [Role-control transcript](https://github.com/valence-works/application-capability-spec/blob/52bf4e3fe7bb5ab944540f535a4d1dbc69173b20/experiments/cshells-host/read-only-observed.jsonl) · [CLI evidence](https://github.com/valence-works/application-capability-spec/blob/54fd177027b64c0c0586ae838d804e5663c6e4a4/reference/README.md)

### Incubation checkpoint

The evidence supports a private review of binding precedence, role compatibility, explicit reset, the planner/host boundary and the distinction between candidate and active state. Broader contribution discovery, a versioned exchange format and end-to-end product adoption remain proposals. False and zero reached native registration. The host preserved extension data as an opaque value. Editor save/reopen, unknown defaults and explicit null have their own semantics and receive no runtime claim from this probe.

Run one walkthrough of the existing screen concept with the role-control receipt. Start at task selection, identify the implicit feature, explain the failed candidate and surviving generation, then preview reset and compare the saved authored diff with the two intended deletions. Distinguish task metadata, host observations and authored settings. Record any fact the screen had to invent. [Walkthrough and acceptance criteria](https://github.com/valence-works/application-capability-spec/issues/8)

After one walkthrough, make a decision. If the two edits round-trip and readers can distinguish proposed from running state, nominate the draft and pinned evidence for a dated private consumer review. If a decision needs missing information, revise that specific concept or screen and repeat that part. Further binding cases should answer a documented consumer discrepancy. Packboat and Elsa adoption, persistence topology, live credential delivery and release remain independent decisions outside this checkpoint.
