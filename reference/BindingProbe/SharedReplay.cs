using System.Text.Json;
using System.Security.Cryptography;
using ApplicationCapabilities.Reference;

// Read the experiment team's file directly. No second copy or normative wire names.
internal static class SharedReplay
{
    public static void Run(string path, string? overlayPath = null)
    {
        var bytes = File.ReadAllBytes(path);
        using var document = JsonDocument.Parse(bytes);
        using var overlayDocument = overlayPath is null ? null : JsonDocument.Parse(File.ReadAllBytes(overlayPath));
        var fixture = document.RootElement;
        string Text(JsonElement element, string key) => element.GetProperty(key).GetString()!;
        string[] Strings(JsonElement element, string key) =>
            element.GetProperty(key).EnumerateArray().Select(e => e.GetString()!).ToArray();
        Dictionary<string, string> Map(JsonElement element) =>
            element.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!, StringComparer.Ordinal);

        var scope = Text(fixture, "scope");
        var requirement = fixture.GetProperty("requirement");
        var type = Text(requirement, "type");
        var role = Text(requirement, "role");
        var slotKeys = Strings(fixture, "slots");
        var initialBindings = Map(fixture.GetProperty("initialBindings"));
        var settings = fixture.GetProperty("settings").GetRawText();
        var defaultId = Text(fixture, "default");
        var steps = fixture.GetProperty("steps").EnumerateArray().ToArray();
        if (overlayDocument is not null)
        {
            var overlay = overlayDocument.RootElement;
            var digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Require(digest == Text(overlay, "baseFixtureSha256"), "Overlay base fixture digest differs");
            var replace = Text(overlay, "replaceAction");
            Require(steps.Count(s => Text(s, "action") == replace) == 1, "Overlay replacement must identify one step");
            steps = steps.Select(s => Text(s, "action") == replace ? overlay.GetProperty("step") : s).ToArray();
        }
        var observations = 0;
        var slotChecks = 0;

        foreach (var host in fixture.GetProperty("native").EnumerateObject())
        {
            var provider = Text(host.Value, "provider");
            var native = Map(host.Value.GetProperty("map"));
            var slots = slotKeys.Select(key =>
            {
                var parts = key.Split('#', 2);
                return new Slot(parts[0], parts[1], type, provider, role);
            }).ToArray();
            var defaults = new[] { new Designation("fixture-default", scope, type, provider, role, defaultId, "1") };
            var connections = Strings(fixture, "connections")
                .Select(id => new Connection(id, scope, type, provider, new[] { role }, "1",
                    "available", true, true)).ToArray();
            var bindings = new Dictionary<string, string>(initialBindings, StringComparer.Ordinal);
            var historicalConnections = connections.ToArray();
            var historicalBindings = new Dictionary<string, string>(bindings, StringComparer.Ordinal);
            Result[] Resolve(Connection[] registry, Dictionary<string, string> assignments) =>
                slots.Select((slot, i) => BindingResolver.Resolve(scope, slot,
                    assignments.GetValueOrDefault(slotKeys[i]), defaults, registry)).ToArray();
            var historicalResult = Resolve(historicalConnections, historicalBindings);

            foreach (var step in steps)
            {
                var action = Text(step, "action");
                switch (action)
                {
                    case "review":
                        break;
                    case "revoke":
                        var id = Text(step, "connection");
                        connections = connections.Select(c => c.Id == id
                            ? c with { State = "revoked", Revision = "2", ReferenceAvailable = false } : c).ToArray();
                        break;
                    case "restrict-role":
                        var restrictedId = Text(step, "connection");
                        var roles = Strings(step, "roles");
                        connections = connections.Select(c => c.Id == restrictedId
                            ? c with { Roles = roles, Revision = "2" } : c).ToArray();
                        break;
                    case "reset":
                        foreach (var key in Strings(step, "remove"))
                            Require(bindings.Remove(key), $"Missing explicit assignment: {key}");
                        break;
                    default:
                        throw new InvalidOperationException($"Unsupported fixture action: {action}");
                }

                var results = Resolve(connections, bindings);
                var expected = Strings(step, "expect");
                Require(expected.Length == results.Length, "Expected result count");
                for (var i = 0; i < results.Length; i++)
                {
                    var r = results[i];
                    var observation = $"{(r.ReferenceResolved ? r.ConnectionId : r.Status)}/{r.Source}";
                    Require(observation == expected[i], $"{host.Name}/{action}/{slotKeys[i]} expected {expected[i]}, got {observation}");
                    Console.WriteLine($"{host.Name}/{action}/{slotKeys[i]} [{native[slotKeys[i]]}]: {observation}");
                    slotChecks++;
                }

                if (action is "revoke" or "restrict-role")
                {
                    Require(initialBindings.Count == bindings.Count &&
                        initialBindings.All(pair => bindings.GetValueOrDefault(pair.Key) == pair.Value),
                        "Refusal changed authored bindings");
                    Require(results.All(r => r.ReferenceResolved || r.Source == "explicit"),
                        "Refusal lost explicit source");
                }
                Require(Resolve(historicalConnections, historicalBindings).SequenceEqual(historicalResult),
                    "Historical reference result changed");
                Require(historicalConnections.All(c => c.Revision == "1"), "Historical revision changed");
                Require(fixture.GetProperty("settings").GetRawText() == settings, "Authored settings changed");
                observations++;
            }
        }
        Console.WriteLine($"{observations} shared-fixture observations; {slotChecks} slot assertions passed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
