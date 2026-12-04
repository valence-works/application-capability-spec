using System.Text.Json;

// This is an incubation probe, not a public serialization contract.
if (args.Length == 1)
{
    SharedReplay.Run(args[0]);
    return;
}
if (args.Length != 0)
    throw new ArgumentException("Supply zero arguments or the experiment team's fixture path.");

var fixture = JsonSerializer.Deserialize<Fixture>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fixture.json")),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
    ?? throw new InvalidOperationException("Fixture missing");

var passed = 0;
foreach (var mapping in fixture.Mappings)
foreach (var scenario in fixture.Cases)
{
    // Native ID is deliberately not input to resolution. It is evidence for display only.
    var actual = BindingResolver.Resolve(fixture.Scope, fixture.Slot,
        scenario.Explicit, fixture.Defaults, fixture.Connections);
    if (actual != scenario.Expected)
        throw new InvalidOperationException($"Unexpected result: {mapping.Kind}/{scenario.Name}");
    Console.WriteLine($"{mapping.Kind}/{mapping.NativeId}: {scenario.Name}: {actual.Status} ({actual.Source})");
    passed++;
}
Console.WriteLine($"{passed} fixture assertions passed.");

internal sealed record Slot(string Consumer, string Id, string Type, string Provider, string Role);
internal sealed record Connection(string Id, string Scope, string Type, string Provider,
    string[] Roles, string Revision, string State, bool Authorized, bool ReferenceAvailable);
internal sealed record Designation(string Id, string Scope, string Type, string Provider,
    string Role, string ConnectionId, string Revision);
internal sealed record Result(string Status, string Source, string? ConnectionId, bool ReferenceResolved);
internal sealed record Scenario(string Name, string? Explicit, Result Expected);
internal sealed record Mapping(string Kind, string NativeId);
internal sealed record Fixture(string Scope, Slot Slot, Connection[] Connections,
    Designation[] Defaults, Scenario[] Cases, Mapping[] Mappings);

internal static class BindingResolver
{
    public static Result Resolve(string scope, Slot slot, string? explicitId,
        IReadOnlyList<Designation> defaults, IReadOnlyList<Connection> connections)
    {
        // Missing explicit is represented by null in this fixture only.
        // Reset must be an authored edit, not a recovery behavior.
        if (explicitId is not null)
            return Evaluate(explicitId, "explicit");

        var applicable = defaults.Where(d => d.Scope == scope &&
            d.Type == slot.Type && d.Provider == slot.Provider &&
            d.Role == slot.Role).ToArray();
        return applicable.Length switch
        {
            0 => new("unresolved", "none", null, false),
            1 => Evaluate(applicable[0].ConnectionId, "default"),
            _ => new("ambiguous", "default", null, false)
        };

        Result Evaluate(string id, string source)
        {
            var matches = connections.Where(c => c.Id == id).ToArray();
            if (matches.Length != 1)
                return new(matches.Length == 0 ? "missing" : "ambiguous-identity", source, null, false);
            var connection = matches[0];
            // Check visibility before reporting identity or state.
            if (!connection.Authorized || connection.Scope != scope)
                return new("refused", source, null, false);
            if (connection.State == "revoked")
                return new("revoked", source, connection.Id, false);
            if (connection.State != "available")
                return new("unverified", source, connection.Id, false);
            if (connection.Type != slot.Type || connection.Provider != slot.Provider ||
                !connection.Roles.Contains(slot.Role, StringComparer.Ordinal))
                return new("incompatible", source, connection.Id, false);
            if (!connection.ReferenceAvailable)
                return new("missing-reference", source, connection.Id, false);
            return new("resolved-reference", source, connection.Id, true);
        }
    }
}
