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
- **One behavior and two fixture formats.** The experiment and reference PRs independently demonstrate that a revoked explicit binding fails in place. The experiment replays two diagnostic slots, while the reference fixture exercises one audit slot with richer authorization and revision fields. Agree on shared observable results and run a single multi-slot scenario through both entry points before treating either serialized input as the standard. [Experiment PR #2](https://github.com/valence-works/application-capability-spec/pull/2) · [Reference PR #3](https://github.com/valence-works/application-capability-spec/pull/3)

## Ownership of the next evidence

The reference workstream owns replaying a shared scenario through the planner. Experiments own the plain-host executable proof and an explicitly labeled proposal for the independent application restart check. UX owns how the standalone artifact, target prerequisites and two authorization roles appear in the existing journey. Product maintainers decide if and when to run product-specific adoption experiments. These are incubation questions. They add no prerequisite to current product delivery.
