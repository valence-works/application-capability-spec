using ApplicationCapabilities.Reference;
using CShells.Lifecycle;

namespace ApplicationCapabilities.Adapters.CShells;

/// <summary>A selected slot mapped to one native feature's scalar reference-name property.</summary>
public sealed record NamedReferenceMapping(Slot Slot, string FeatureId, string PropertyName, string? ExplicitConnectionId);

public sealed record SlotDecision(Slot Slot, Result Binding);

public sealed record ProjectionIssue(Slot? Slot, string Reason);

/// <summary>A patch is available only when the whole enrolled set can be prepared.</summary>
public sealed record ProjectionResult(
    IReadOnlyList<SlotDecision> Decisions, IReadOnlyList<ProjectionIssue> Errors, ShellSettingsPreparationResult? Patch);

public static class NamedReferenceProjection
{
    /// <summary>Called by the host-owned preparer after native feature dependency expansion.</summary>
    public static ProjectionResult Prepare(
        ShellSettingsPreparationContext context,
        string scope,
        IReadOnlyList<NamedReferenceMapping> mappings,
        IReadOnlyList<Designation> defaults,
        IReadOnlyList<Connection> connections,
        IReadOnlyDictionary<string, string> nativeReferenceNames)
    {
        var decisions = new List<SlotDecision>();
        var errors = new List<ProjectionIssue>();
        var patch = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var slots = new HashSet<(string Consumer, string Id)>();
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (mappings.Count > 0 && context.UnknownFeatureIds.Count > 0)
            errors.Add(new(null, "incomplete-native-closure"));

        foreach (var mapping in mappings)
        {
            var slot = mapping.Slot;
            var binding = BindingResolver.Resolve(scope, slot, mapping.ExplicitConnectionId, defaults, connections);
            decisions.Add(new SlotDecision(slot, binding));
            if (!slots.Add((slot.Consumer, slot.Id)))
            {
                errors.Add(new(slot, "duplicate-slot"));
                continue;
            }
            var feature = context.OrderedFeatures.FirstOrDefault(f => f.Id == mapping.FeatureId);
            if (feature is null || feature.HasConfigurator)
            {
                errors.Add(new(slot, feature is null ? "missing-native-feature" : "unverified-native-configurator"));
                continue;
            }
            if (!IsSegment(mapping.FeatureId) || !IsSegment(mapping.PropertyName))
            {
                errors.Add(new(slot, "unsupported-native-path"));
                continue;
            }
            var path = mapping.FeatureId + ":" + mapping.PropertyName;
            if (!paths.Add(path))
            {
                errors.Add(new(slot, "duplicate-native-path"));
                continue;
            }
            if (!binding.ReferenceResolved)
            {
                errors.Add(new(slot, binding.Status));
                continue;
            }
            if (binding.ConnectionId is null || !nativeReferenceNames.TryGetValue(binding.ConnectionId, out var name)
                || string.IsNullOrWhiteSpace(name))
            {
                errors.Add(new(slot, "missing-native-reference-name"));
                continue;
            }
            if (context.ConfigurationData.TryGetValue(path, out var existing) && existing != name ||
                context.ConfigurationData.Keys.Any(key => key.StartsWith(path + ":", StringComparison.OrdinalIgnoreCase)))
            {
                errors.Add(new(slot, "conflicting-native-setting"));
                continue;
            }
            patch.Add(path, name);
        }
        return new ProjectionResult(decisions.AsReadOnly(), errors.AsReadOnly(),
            errors.Count == 0 ? new ShellSettingsPreparationResult(patch) : null);
    }

    private static bool IsSegment(string value) => !string.IsNullOrWhiteSpace(value) && !value.Contains(':');
}
