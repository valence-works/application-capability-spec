# Contributing during incubation

Start from the [worked journey](spec/journey.md). Pick one observable behavior. Open a draft pull request from a topic branch and identify the source revision, fixture, expected output and observed output. For a contract change, include the smallest counterexample and explain compatibility with existing artifacts and unknown metadata.

## Workstream ownership

| Workstream | Paths | Review responsibility |
| --- | --- | --- |
| Specification and governance | `README.md`, `spec/`, `decisions/`, `CONTRIBUTING.md` | Own terminology, normative decisions, scope, evidence requirements and reconciliation of competing proposals. |
| Reference implementation | [Keelchart](https://github.com/valence-works/keelchart) | Own the portable implementation, models and schema experiments. Keep the core runnable without Elsa, Packboat, Nuplane or CShells. |
| Experiment and conformance leads | [Keelchart `conformance/`](https://github.com/valence-works/keelchart/tree/main/conformance) | Record repeatable positive and negative fixtures, host/package pins, invocation and outcomes. Keep synthetic, native and deployment evidence distinguishable. |
| Product and UX design | No public files yet | Own screen concepts and user journeys, including exact identities, default scope, provenance, reset, error recovery and stage-specific readiness. |
| Product maintainers | Product-owned repositories | Decide whether and when to adopt. Review native identity, supported projections and effects on delivery before any integration proposal. |

Each workstream can use its own branch and fixtures. Coordinate directory changes or shared wire names with the specification lead. For semantics that cross roles, request review from the affected workstreams. The integration lead records agreement or the remaining question in the decision log. Drafts can merge incrementally.

Before proposing a stable contract, bring the same task through a non-Elsa consumer and a pinned native host. Reconcile the actual screen journey with the reference planner’s explanation. Record the tests run, where real runtime evidence exists and what remains unknown. Ratifying the draft and making a first release are separate owner decisions.
