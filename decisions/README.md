# Design decision log

**Proposed for incubation review.** These decisions record the working direction. A normative change gets a dated entry explaining the alternatives, affected consumers and evidence.

| Decision | Rationale and consequence |
| --- | --- |
| 001 · Keep application capabilities above package acquisition and native composition | Nuplane already uses “capability” for package selection. Use **application capability** for a user task. The core owns declarative contribution identity and requirements and consumes pinned package facts and native composition evidence. Nuplane can acquire packages; CShells can compose and activate features. Either can participate through an external mapping. Direct adoption is optional. |
| 002 · Preserve exact feature identity and native defaults | Labels aid discovery. Native IDs and revisions explain execution. Sparse authorship preserves platform precedence and unknown runtime values. Elsa’s generator issue motivates distinct authored-required, validity and default provenance. |
| 003 · Bind a typed slot after native closure | A dependency-enabled consumer may need the same resource. A default is deliberate, visible and scoped. A broken exception remains actionable. Groups are bulk edits. |
| 004 · Split immutable build intent from deployment review | Environments, authorization and reference revisions can change independently of an image. Reuse each product’s resource graph and target approval mechanisms. Keep the reference planner pure. |
| 005 · Use native projection as an adapter seam | Elsa 4 owns persistence enrollment, co-location constraints and runtime/tooling agreement. CShells offers one host-owned post-expansion preparer; its scalar patch null removes a key, and it excludes root configuration fallback. Native paths and patch semantics belong in adapter tests. Elsa 3 needs its own feasibility evidence. |
| 006 · Keep screens and conformance fixtures in the same review loop | A user must be able to trace an implicit feature, reset an exception and understand different build and deployment outcomes. If the screen invents provenance or readiness, revise the contract or the screen and add a counterexample. |
| 007 · Standards first, optional CShells adapter first | The owner confirmed the dependency direction on 5 December 2026. Native CShells adoption requires multi-host evidence and a separate review. [Preview SDK packaging plan and release gates](preview-sdk.md) |

See the [platform boundary and migration options](platform-boundary.md) for the proposed runtime dependency direction and roadmap implications.

Review the [three ownership options and migration example](contribution-ownership.md) before agreeing on a wire format.

## Adjacent specifications

- Use JSON Schema for shape and supplied-value validation in draft schema experiments. Its default annotation is descriptive. Keep host default provenance and stage-specific authorship in the application contract. [JSON Schema annotations](https://json-schema.org/understanding-json-schema/reference/annotations)
- Use RFC 6901 when a diagnostic addresses a member of a JSON document, including its escaping rules. Native paths and opaque feature IDs keep their own representations. [JSON Pointer](https://www.rfc-editor.org/info/rfc6901/)
- The Service Binding Specification for Kubernetes describes projecting service binding data into a workload. A Kubernetes target adapter can reuse that delivery boundary. The portable planner deals only in identities, constraints and references. [Service Binding Specification](https://github.com/servicebinding/spec)
- Open Application Model describes deployment components, workload types, traits and application scopes. A platform adapter can relate these to a deployment target. Keep package feature selection, sparse settings and per-slot provenance in this contract. [Open Application Model](https://github.com/oam-dev/spec)

## Product boundaries and source record

| Owner | Evidence and integration boundary |
| --- | --- |
| Nuplane | Package resolution and schema-2 capability selections. A bridge may supply pinned package evidence. [Capability resolver](https://github.com/valence-works/nuplane/tree/main/src/Nuplane/Capabilities) |
| CShells | Host-native feature ordering and settings preparation after dependency expansion. Reuse the single preparer through its owning host. [CShells #134](https://github.com/valence-works/cshells/issues/134) |
| Packboat | In its own integrations, supplies authoring, scoped resource identities and reviewed build/deployment orchestration with target-specific projection. Existing delivery continues independently. [Epic #75](https://github.com/valence-works/packboat/issues/75) · [Architecture #79](https://github.com/valence-works/packboat/issues/79) · [Connection slice #78](https://github.com/valence-works/packboat/issues/78) · [UX #76](https://github.com/valence-works/packboat/issues/76) |
| Elsa 4 | Host adapter owns native paths, participation, precedence, supported database layouts, runtime and migration verification. Verify the actually consumed package version. [Program #1959](https://github.com/elsa-workflows/elsa-foundation/issues/1959) · [Shared persistence](https://github.com/elsa-workflows/elsa-foundation/blob/bb0796cc1bc87e30553f83e48d3873f8808bf59c/specs/173-shared-persistence/spec.md) · [Authored input metadata #6](https://github.com/elsa-workflows/elsa-specifications/issues/6) |
| Elsa 3 | Candidate consumer only. Inventory its native feature identity, dependency semantics and runtime/management entry points before claiming a mapping. |
| Independent consumer | Exercise the same binding and settings semantics with unrelated feature IDs and native projection. Record what is shared and what requires its adapter. |

## Questions to resolve before choosing a wire schema

1. Can a reviewer report every implicit consumer’s selection path, its pinned source and its binding source while preserving visibility restrictions?
2. Which typed facts suffice to distinguish one database with different access paths from two physical databases? Which facts can only the host adapter supply?
3. What revision token invalidates a deployment review at each target when a binding, reference or authorization changes? Which rotation policies can a target actually attest?
4. Can the reference model round-trip unknown technical settings, explicit null and deletion as distinct states across both consumers?
5. Do mockups and the CLI use the same evidence for default scope, exceptions and reset? Can one plan clearly distinguish a missing build input, an unbound deployment slot and unavailable target evidence?
