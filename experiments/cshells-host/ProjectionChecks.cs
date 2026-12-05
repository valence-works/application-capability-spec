using ApplicationCapabilities.Adapters.CShells;
using ApplicationCapabilities.Reference;
using CShells.Lifecycle;

internal static class ProjectionChecks
{
    internal static void Run()
    {
        // Only the host knows that this portable connection maps to this native reference name.
        Slot slot = new("example.audit", "store", "db", "sqlite", "rw");
        NamedReferenceMapping mapping = new(slot, "NativeAudit", "Handle", "primary");
        Connection connection = new("primary", "staging", "db", "sqlite", ["rw"], "1", "available", true, true);
        Dictionary<string, string> names = new() { ["primary"] = "AuditStore" };
        Dictionary<string, string?> existing = new() { ["NativeAudit:Enabled"] = "False" };

        ShellSettingsPreparationContext Context(bool configured = false, string[]? unknown = null) =>
            new("native-shell", existing, ["NativeAudit"], [], [],
                [new("NativeAudit", [], null, configured)], [], ["NativeAudit"], unknown ?? []);
        ProjectionResult Project(ShellSettingsPreparationContext context, params NamedReferenceMapping[] mappings) =>
            NamedReferenceProjection.Prepare(context, "staging", mappings, [], [connection], names);
        static void Refused(ProjectionResult result, string reason) =>
            Check.That(result.Patch is null && result.Errors.Any(e => e.Reason == reason), reason);

        var accepted = Project(Context(), mapping);
        Check.That(accepted.Errors.Count == 0 && accepted.Patch?.ConfigurationData.Count == 1 &&
            accepted.Patch.ConfigurationData["NativeAudit:Handle"] == "AuditStore", "native name projection");
        Check.That(!accepted.Patch!.ConfigurationData.ContainsKey("NativeAudit:Enabled"), "unrelated setting changed");

        Refused(Project(Context(), mapping with { FeatureId = "nativeaudit" }), "missing-native-feature");
        Refused(Project(Context(unknown: ["Unseen"]), mapping), "incomplete-native-closure");
        Refused(Project(Context(configured: true), mapping), "unverified-native-configurator");
        Refused(Project(Context(), mapping, mapping), "duplicate-slot");
        var second = mapping with { Slot = slot with { Id = "second" }, PropertyName = "handle" };
        Refused(Project(Context(), mapping, second), "duplicate-native-path");
        Refused(Project(Context(), mapping with { PropertyName = "Handle:Key" }), "unsupported-native-path");
        Refused(Project(Context(), mapping, second with { PropertyName = "Second", ExplicitConnectionId = "missing" }), "missing");

        names["primary"] = "OtherStore";
        var changed = Project(Context(), mapping);
        Check.That(changed.Decisions.Single().Binding.ConnectionId == "primary" &&
            changed.Patch?.ConfigurationData["NativeAudit:Handle"] == "OtherStore",
            "A different caller-supplied name must be visible in the native patch");
        existing["NativeAudit:Handle"] = "AuditStore";
        Refused(Project(Context(), mapping), "conflicting-native-setting");
        names["primary"] = "AuditStore";
        Check.That(Project(Context(), mapping).Errors.Count == 0, "Matching native reference refused");

        existing["NativeAudit:Handle"] = null;
        Refused(Project(Context(), mapping), "conflicting-native-setting");
        existing.Remove("NativeAudit:Handle");
        existing["NativeAudit:Handle:Child"] = "present";
        Refused(Project(Context(), mapping), "conflicting-native-setting");
        existing.Remove("NativeAudit:Handle:Child");
        names.Clear();
        Refused(Project(Context(), mapping), "missing-native-reference-name");
        Check.That(Project(Context(unknown: ["Unrelated"])).Patch?.ConfigurationData.Count == 0,
            "empty enrollment should preserve native settings");
        Console.WriteLine("Installed adapter projection checks passed.");
    }
}
