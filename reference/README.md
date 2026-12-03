# Binding reference probe

Incubation only. This small BCL-only .NET 8 console probe exercises the observable behavior in draft §3, especially a revoked explicit assignment coexisting with a compatible designated default. It does not define a wire format or certify deployment readiness.

Run from the repository root:

```sh
dotnet run --project reference/BindingProbe/BindingProbe.csproj
```

Shared experimental fixture: [revoked-explicit-binding.json](fixtures/revoked-explicit-binding.json). It can be consumed independently by a CShells or non-CShells experiment: the same portable slot maps to illustrative native identities AuditWriter and audit_sink. Expected behavior:

1. The explicitly assigned secondary connection is revoked. Preserve the explicit source and fail in place. Do not switch to primary.
2. The operator intentionally removes the explicit assignment. Re-evaluate the designated default; primary is now resolved at the reference level.

The fixture contains only availability flags, not secret references or secret values. The probe checks authorized visibility, exact identity, scope, type, provider and role; it does not obtain native closure, prove topology, verify current revisions, retrieve credentials or perform deployment. The field `referenceResolved` records only resolution of the reference, not deployment-stage readiness. The mapping loop proves consistency of a pure resolver, not either host adapter. Native-path conformance owners can reuse the fixture without adopting these provisional model names.

Observed validation: the shared fixture can be checked with an isolated semantic probe. The .NET compilation and console entry point require a machine with the SDK; the available cloud scratch did not have it. Treat the C# path as not yet executed.
