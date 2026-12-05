# Who owns the primitive below an application capability?

**Dependency direction confirmed on 5 December 2026.** Start with a separate CShells adapter. Consider native adoption after the multi-host review in the [preview SDK plan](preview-sdk.md). Use a portable **contribution** as the smallest selectable declaration. An application capability selects one or more contributions. The same contribution can serve several capabilities. The standard should own the meaning of identity, selection, required contribution edges, declared settings and typed slots. A host should own how to activate the selected behavior.

| Option | Where it helps | Cost exposed by a real consumer |
| --- | --- | --- |
| Opaque native feature adapter | Fastest path for a host with stable descriptors. All native detail survives. | Two catalogs can advertise the same task yet disagree on dependency meaning and slot identity. A third host may have to imitate CShells or duplicate planner logic to explain the plan. |
| Standard owns the canonical minimum feature descriptor; CShells and other hosts adopt it directly | One publisher format and one identity per primitive can work when the host can describe all selectable units and dependencies statically. Activation can still be native. | Ties the granularity of a portable unit to what each host exposes. One-to-many mappings and dynamically discovered participants need extensions or new descriptors. Requiring native adoption would add migration pressure. |
| **Hybrid: standard owns a minimum declarative contribution** | Two different hosts can select and inspect the same contribution graph, sparse settings and binding decisions. Native IDs and activation stay exact. | Mapping, catalog governance and verification cost real work. A portable declaration alone cannot prove which native components will be active. |

In the hybrid, implementing the portable descriptor directly remains an option for CShells. External mappings give existing and structurally different hosts the same entry point. A universal executable feature interface would also have to standardize construction, activation order and lifetime. None of the journeys requires that interface.

### Concrete comparison

Consider the **durable audit trail** application capability. Its example catalog revision declares the contributions `example.audit/write` and `example.audit/export`. Export requires write. Write exposes a relational slot named `store` and an optional Boolean `enabled` setting. Alone, neither the package coordinates nor the label “Audit” identifies that slot. An override for `enabled = false` survives serialization while omission retains the native default.

| Portable fact | Illustrative CShells adapter | Illustrative Python worker adapter |
| --- | --- | --- |
| Catalog-scoped contribution `example.audit/write` | Maps to native feature ID `AuditWriter` in a pinned package. | Maps to registry key `audit_sink` in a pinned distribution. |
| Selecting export requires write | Requests the relevant features, compares the resolved descriptor set with the expansion. | Adds an export command and a sink configuration entry, then inspects the worker’s registered sinks. |
| Shared relational `store` slot | Projects an approved connection through the host-owned settings preparer if representable. | Supplies a target-supported reference to the sink configuration. |
| Activation, lifetime, DI, CLI shape, secret delivery | Owned by the CShells host and deployment target. | Owned by the worker and deployment target. |

These mappings illustrate a contract question. They do not certify either adapter. An external catalog can map a legacy package without repackaging it. The mapping must pin the native package or digest, host and adapter revision, exact target IDs and any necessary compatibility constraints. Native IDs and selection reasons must remain visible beside the portable IDs. Names shared across catalogs do not establish equivalence. Hosts with no mapping retain their existing technical entry points.

### Migration without a synchronized release

1. An independent catalog publisher adds opt-in declarations and versioned mappings for a pinned package. Existing package formats, native IDs, defaults and activation APIs continue to work.
2. A planner expands portable edges and produces a **declared** contribution closure. A host adapter compares this with the **observed** native composition. It reports additional, missing or unverified participants. Bindings can be previewed for known slots; a complete-plan claim requires the necessary host evidence.
3. Product teams can consume the reference planner for review alone. Later a CShells maintainer could export or consume the declaration in its own repository. Nuplane can continue to resolve its schema-2 package capabilities independently. A name match between the two kinds of capability has no mapping authority.
4. Elsa 3’s module can discover additional features during Apply. The adapter can provide partial evidence offline and a separately obtained host observation when available. Portable discovery must never execute package activation to fill that gap. Elsa 4 owns its own persistence and runtime/management checks. [Elsa 3 Module.Apply](https://github.com/elsa-workflows/elsa-core/blob/f800c764ce1ca22ecd77b1679f3c75b3d2ee7bb4/core/src/common/Elsa.Features/Implementations/Module.cs#L93-L125)

### Decision test

Give two adapters the same catalog and authored choices. Ask each to show which contribution was selected indirectly, the exact native targets it maps to, why the relational slot inherited its binding, and what changed when a user reset an explicit false. The contribution graph and portable decisions should agree. Native IDs and activation can differ. Introduce an unobserved runtime-only dependency and require both the screen and CLI to mark the affected closure unverified. Record the first discrepancy before adopting a serialized schema.
