# Application Capability Specification

**Working draft for review. Not ratified.** This document specifies observable behavior. Labels in examples illustrate semantics. Wire names, schema identifiers and distribution are open. Uppercase requirement words use [BCP 14](https://www.rfc-editor.org/info/bcp14/).

## Roles and identities

A **publisher** supplies passive, versioned metadata. A **planner** computes a portable result from supplied, pinned inputs. A **host adapter** maps portable contributions to native operations or units, reports the host’s effective composition and validates or projects supported host layouts. A **deployment authority** verifies scope, access, revisions and target delivery. A UI or CLI can consume the same plan.

| Term | Meaning |
| --- | --- |
| Application capability | An identifiable user task with a description, a selection of contributions. An adapter can support that selection on a particular host. |
| Contribution | A declarative, selectable unit with publisher-scoped stable identity, revision, required contribution references, setting declarations and typed slots as applicable. It can be described without choosing a host. |
| Native feature | A native unit of composition with an opaque host identity. Its display name can change independently. |
| Profile / group | A versioned starting selection / reusable selection of members. A proposal may use one starting profile and multiple flat groups. |
| Requirement slot | A named need on an identified contribution or a mapped native-only consumer, with a type, role, applicable stage and declared compatibility constraints. Multiple slots may belong to one feature. |
| Resource / connection | An infrastructure or service identity / an authorized means of accessing it. One resource may have multiple connections, roles or databases. |
| Binding | An assignment from a consumer slot to a connection identity. An explicitly designated default can serve many slots. |
| Override | A setting explicitly authored by the developer. An explicit binding is the corresponding exception for a slot. |
| Projection | A versioned adapter's translation of a plan into native configuration or target delivery instructions. |

## 1. Discover and select

1. A publisher MUST identify its catalog revision, application capabilities, contribution IDs and required contribution edges. Package coordinates identify distribution. Contribution IDs identify selectable behavior across revisions. An adapter MUST identify each supported mapping, its revision and exact native targets, preserving each target’s native identity. A native mapping MAY expand one contribution into several units or actions. A planner MUST qualify references with enough package, revision and host context to distinguish collisions. Matching MUST preserve native identity and MUST NOT infer equality from labels, casing changes or CLR type names.
2. Metadata inspection and portable planning MUST be side-effect free. Discovery MUST NOT execute package code. Unavailable metadata or an unsupported contract revision MUST be visible. An editor MUST preserve an existing technical selection and offer exact-ID inspection where available. Unsupported semantics MUST NOT yield a positive readiness claim.
3. Expand selections and transitively required contributions against the pinned catalog. Cycles in declared requires edges MUST terminate and yield an explainable closure or a diagnostic if the target cannot support that cycle. Then compare the proposed mappings with evidence for the native selection, including defaults and host-discovered dependencies. Native-only participants MUST retain their native identities. Record each reason and its source. A planner MAY preview slots on known contributions with incomplete host evidence. It MUST verify closure before certifying a complete binding plan. Duplicate selection paths to the same identity MUST coalesce without losing their reasons. Unknown references, missing required dependencies and incompatible choices MUST be reported for the affected stage. A planner unable to establish the closure MUST label it unverified.
4. A profile or group changes selection only. A bulk connection assignment MUST produce inspectable explicit slot bindings, each of which can subsequently be changed or removed. A bulk edit or reset MUST preview the exact consumer-slot keys it would change against a specific plan revision. Applying that edit to a different selection requires a fresh preview. Report unchanged slots separately. Enumeration order MUST NOT select winners.

## 2. Author settings by exception

A setting declaration distinguishes value type and nullability, an explicit authored-input requirement at a named stage, and the availability and source of native defaults. A default can be documented for the pinned host revision, supplied at runtime with unknown value, or unknown. The planner MUST NOT infer an authored requirement from non-nullability, an unknown default, a legacy required flag of uncertain meaning or the absence of an example.

Only supplied overrides enter authored settings. Implementations MUST preserve false, zero, empty string and permitted JSON null, including through edit/save/reload. Reset removes the authored entry and recomputes its effective source. It MUST preserve siblings, unknown extension fields and unrelated native settings during an edit/save/reload round trip. If a tool cannot preserve an unknown extension, it MUST report that limitation before accepting a write. A documented default MAY be shown with provenance and MUST NOT be copied into authored settings during review or export. If the host supplies an unknown value, the explanation MUST keep that value unknown.

Validate a supplied value against its declared constraints. A missing input blocks its own stage only when that stage explicitly requires it. Sensitive fields accept opaque secret references through a supported mechanism. An implementation MUST reject literal secret input without echoing it. A projection that cannot preserve an explicit value MUST report an unsupported projection for the affected stage. In particular, a native patch operation where null means removal cannot carry an authored JSON null.

## 3. Resolve connections

Use the immutable slot key (qualified consumer identity and slot identity) inside the reviewed scope. Sources provide typed requirements, access descriptors, explicit assignments and default designations. The planner consumes an authorized view of these inputs. A supplied ID alone proves neither authorization nor compatibility.

| Condition in precedence order | Result |
| --- | --- |
| Explicit slot binding exists | Evaluate that identity. Missing, revoked, stale, unauthorized or incompatible assignments fail in place. |
| No explicit assignment and precisely one applicable, explicitly designated default | Evaluate its connection and report the scope and source of the designation. |
| Several applicable designations for the same slot | Report ambiguity. |
| No designation or assignment | Report unresolved for the enrolled slot, even when exactly one connection is visible. |

An applicable designation targets the slot's scope and declared requirement class. An invalid designation MUST be diagnosed. Compatibility MUST include type, provider, role, scope and adapter-supported layout where applicable. Evidence of compatibility and availability MUST be tied to its source revision. A shared connection implies no shared transaction, database context or permission to split stores. An adapter MUST reject an unsafe layout and mark an unknown layout unverified. It MUST report conflicts between native authored target settings and new binding policy before writing either. A host without applicable portable enrollment MUST retain its native selection and precedence.

Removing an explicit binding restores evaluation of the designated default. Results MUST distinguish authored selection, effective selection, assignment source, connection identity when visible, affected slots and diagnostics. Consumers with restricted access MUST receive a safe explanation without disclosing inaccessible connection names or secret references.

## 4. Review two stages

| Build plan | Deployment review |
| --- | --- |
| Pins metadata/catalog, exact package identities and versions or digests, adapter revision, capability selections, native closure, nonsecret sparse overrides and logical requirement slots/constraints. | Identifies the immutable artifact, target, organization/environment scope, chosen connections, applicable default or exception, revision evidence and opaque secret references under access control. |
| Reports actionable build inputs, conflicts and unresolved closure. An unbound deployment-only slot can remain pending in a build-ready plan. | Verifies scope, authorization, role/provider, layout, current revisions, availability of secret references and a supported target injection path. |

A readiness result MUST identify its stage, evaluated inputs, source of each decision and diagnostic reason. Unknown evidence MUST stay visible and MUST block a positive claim for the affected requirement. Preview MUST NOT build, deploy, provision infrastructure, migrate data, or retrieve secret values. Build artifacts, drafts, logs, diagnostics, explain output and plans MUST NOT contain credentials. Secret material MAY be resolved only across the target's authorized runtime delivery boundary.

Before applying a reviewed operation, the responsible authority MUST compare the artifact, scope and relevant catalog, binding, connection and approval revisions with the reviewed inputs. A changed default that affects an inherited slot, a changed explicit assignment, a connection or secret-reference revision covered by review, a target projection change or loss of required authorization invalidates deployment approval. Changes to unrelated connections do not, by themselves, invalidate a review that pins only its effective inputs. Deleted, changed or revoked reviewed inputs invalidate that review. Fail closed before effects and request a fresh review. Historical explanations MUST remain associated with the original inputs. Deployment-only rebinding and credential rotation MUST preserve the artifact identity. A toolkit can report evidence from the target without treating a static plan as proof of runtime success.

## 5. Portability and conformance

The portable core owns the minimum declarative contribution semantics. An implementation MUST be able to describe a contribution without a CShells descriptor, class or lifecycle. The core processes declarative identities, requirements, choices and evidence. It MUST run without a product package, database, secret store, UI or host runtime. A host adapter owns native dependency semantics, exact configuration paths, precedence and supported physical layouts. A deployment adapter owns target-specific projection and current authorization. Each adapter MUST advertise its supported revision and scope and refuse a projection that would change portable meaning. Runtime and migration tooling for a persistence adapter MUST agree on resource targets for each supported participant before that adapter claims support.

Conformance claims name the role, draft commit, adapter/host revisions, journey and evidence. A pure planner can demonstrate deterministic selection, binding and diagnostics with synthetic inputs. Claims about activated features, physical isolation, runtime secret injection, data retention or tooling agreement require evidence at the corresponding entry points. Each implementation SHOULD run the [worked journey and counterexamples](journey.md). The [binding experiments](../decisions/platform-boundary.md#binding-evidence-at-4-december-2026) identify the reproduced outcomes. The [shared implementation](../decisions/platform-boundary.md#one-binding-implementation-in-two-entry-points) demonstrates the division of responsibility: the resolver evaluates supplied facts, and the adapter establishes native closure, maps exact identities and applies an accepted result. An available connection whose role cannot satisfy a slot remains incompatible. When a host reports the outcome of an attempted change alongside its active configuration, it MUST identify which observations describe the candidate and which describe the active instance. A host with atomic reload may retain a previous instance after refusal. An adapter without active-instance evidence MUST report that state as unverified. A refused review describes admission of a proposed change. Reporting whether an already running workload lost access requires separate evidence from the target.
