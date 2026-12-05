using System.Text.Json;
using ApplicationCapabilities.Reference;

// This is an incubation probe, not a public serialization contract.
if (args is ["--inspect-package"])
{
    InspectPackage.Run();
    return;
}
if (args.Length is 1 or 2)
{
    SharedReplay.Run(args[0], args.Length == 2 ? args[1] : null);
    return;
}
if (args.Length != 0)
    throw new ArgumentException("Supply zero arguments, the experiment fixture path, or the fixture and overlay paths.");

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

internal sealed record Scenario(string Name, string? Explicit, Result Expected);
internal sealed record Mapping(string Kind, string NativeId);
internal sealed record Fixture(string Scope, Slot Slot, Connection[] Connections,
    Designation[] Defaults, Scenario[] Cases, Mapping[] Mappings);
