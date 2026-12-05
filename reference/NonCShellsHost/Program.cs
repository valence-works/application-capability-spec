using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using ApplicationCapabilities.Reference;

// A disposable SQLite-backed host. Its public entry point is one candidate operation per process.
// It shares only the installed portable policy, not CShells composition or its adapter.
if (args.Length is not (3 or 4))
    throw new ArgumentException("Usage: NonCShellsHost fixture.json state-directory review|revoke|restrict-role|reset [overlay.json]");
var json = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
byte[] bytes = File.ReadAllBytes(args[0]);
string Digest(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
string HashFile(string path) => Digest(File.ReadAllBytes(path));
using var fixtureDocument = JsonDocument.Parse(bytes);
using var overlayDocument = args.Length == 4 ? JsonDocument.Parse(File.ReadAllBytes(args[3])) : null;
var fixture = fixtureDocument.RootElement;
var action = args[2];
string Text(JsonElement element, string name) => element.GetProperty(name).GetString()!;
string[] Strings(JsonElement element, string name) =>
    element.GetProperty(name).EnumerateArray().Select(x => x.GetString()!).ToArray();
Dictionary<string, string> Map(JsonElement element) =>
    element.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!, StringComparer.Ordinal);

var steps = fixture.GetProperty("steps").EnumerateArray().ToArray();
string? overlayDigest = null;
if (overlayDocument is not null)
{
    var overlay = overlayDocument.RootElement;
    if (Text(overlay, "baseFixtureSha256") != Digest(bytes))
        throw new InvalidOperationException("Overlay does not match fixture");
    var replace = Text(overlay, "replaceAction");
    if (steps.Count(s => Text(s, "action") == replace) != 1)
        throw new InvalidOperationException("Overlay must replace exactly one action");
    steps = steps.Select(s => Text(s, "action") == replace ? overlay.GetProperty("step") : s).ToArray();
    overlayDigest = HashFile(args[3]);
}
var step = steps.Single(s => Text(s, "action") == action);
var scope = Text(fixture, "scope");
var requirement = fixture.GetProperty("requirement");
var type = Text(requirement, "type");
var role = Text(requirement, "role");
const string provider = "Sqlite";
var slotKeys = Strings(fixture, "slots");
var nativeIds = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["example.workflow/design#store"] = "file-orders",
    ["example.diagnostics/log#store"] = "file-audit-log",
    ["example.diagnostics/trace#store"] = "file-audit-trace"
};
if (!nativeIds.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(slotKeys))
    throw new InvalidOperationException("Fixture has an unsupported native mapping");
var defaultId = Text(fixture, "default");
var defaults = new[] { new Designation("local-store-default", scope, type, provider, role, defaultId, "1") };
var coreAssembly = typeof(BindingResolver).Assembly;
var hostAssembly = Assembly.GetExecutingAssembly();
if (coreAssembly == hostAssembly || coreAssembly.GetName().Name != "ApplicationCapabilities.Core")
    throw new InvalidOperationException("Expected the installed core package, not a source link");
var files = new[] { hostAssembly.Location, coreAssembly.Location,
    Path.ChangeExtension(hostAssembly.Location, ".deps.json"),
    Path.ChangeExtension(hostAssembly.Location, ".runtimeconfig.json") };
var artifactFiles = files.ToDictionary(f => Path.GetFileName(f), HashFile, StringComparer.Ordinal);
var artifactDigest = Digest(JsonSerializer.SerializeToUtf8Bytes(artifactFiles.OrderBy(p => p.Key, StringComparer.Ordinal), json));
var fixtureDigest = Digest(bytes);
var settings = fixture.GetProperty("settings").Clone();
var root = Path.GetFullPath(args[1]);
Directory.CreateDirectory(root);
var statePath = Path.Combine(root, "state.json");
var historyPath = Path.Combine(root, "initial-review.json");
HostState state;
if (File.Exists(statePath))
{
    state = JsonSerializer.Deserialize<HostState>(File.ReadAllText(statePath), json)!;
    if (action == "review" || state.ArtifactDigest != artifactDigest ||
        state.FixtureDigest != fixtureDigest || state.OverlayDigest != overlayDigest)
        throw new InvalidOperationException("Review scope or immutable artifact changed");
}
else
{
    if (action != "review" || File.Exists(historyPath))
        throw new InvalidOperationException("Start with a review in a fresh state directory");
    var registry = Strings(fixture, "connections").Select(id => new Connection(id, scope, type, provider,
        new[] { role }, "1", "available", true, true)).ToArray();
    state = new HostState(artifactDigest, fixtureDigest, overlayDigest,
        Map(fixture.GetProperty("initialBindings")), registry, null, settings);
}
if (state.Settings.GetRawText() != settings.GetRawText())
{
    // Formatting is not a setting; compare JSON values independently of whitespace.
    if (JsonSerializer.Serialize(state.Settings, json) != JsonSerializer.Serialize(settings, json))
        throw new InvalidOperationException("Authored settings changed");
}
var bindings = new Dictionary<string, string>(state.Bindings, StringComparer.Ordinal);
var connections = state.Connections;
switch (action)
{
    case "review":
        break;
    case "revoke":
        connections = connections.Select(c => c.Id == Text(step, "connection")
            ? c with { State = "revoked", Revision = "2", ReferenceAvailable = false } : c).ToArray();
        break;
    case "restrict-role":
        connections = connections.Select(c => c.Id == Text(step, "connection")
            ? c with { Roles = Strings(step, "roles"), Revision = "2" } : c).ToArray();
        break;
    case "reset":
        foreach (var key in Strings(step, "remove"))
            if (!bindings.Remove(key)) throw new InvalidOperationException("No authored assignment to reset");
        break;
    default:
        throw new InvalidOperationException("Unsupported operation");
}

var decisions = slotKeys.ToDictionary(key => key, key =>
{
    var parts = key.Split('#', 2);
    return BindingResolver.Resolve(scope, new Slot(parts[0], parts[1], type, provider, role),
        bindings.GetValueOrDefault(key), defaults, connections);
});
var accepted = decisions.Values.All(r => r.ReferenceResolved);
var active = state.Active;
var writes = 0;
if (accepted)
{
    // This host, not the resolver, applies accepted native mappings and writes durable records.
    // Only known fixture store names can become paths. Single-process disposable fixture, no transaction claim.
    var handles = decisions.ToDictionary(p => nativeIds[p.Key], p => p.Value.ConnectionId!);
    if (handles.Values.Any(h => h is not ("primary" or "telemetry")))
        throw new InvalidOperationException("Unsupported native store");
    active = new ActiveSnapshot((active?.Generation ?? 0) + 1, handles);
    foreach (var (nativeId, handle) in active.Handles)
    {
        WriteEvent(Path.Combine(root, handle + ".sqlite"), nativeId, handle, active.Generation, artifactDigest);
        writes++;
    }
}
state = state with { Bindings = bindings, Connections = connections, Active = active };
File.WriteAllText(statePath, JsonSerializer.Serialize(state, json));
var receipt = JsonSerializer.Serialize(new
{
    action, scope, fixtureDigest, overlayDigest, artifactDigest, artifactFiles,
    nativeIds, decisions, authoredBindings = bindings, active, writes, accepted, settings,
    connections = connections.Select(c => new { c.Id, c.Revision, c.State, c.Roles, c.Authorized, c.ReferenceAvailable }),
    core = coreAssembly.GetName().Name
}, json);
if (action == "review" && accepted)
    File.WriteAllText(historyPath, receipt);
Console.WriteLine(receipt);
return accepted ? 0 : 2;

static void WriteEvent(string path, string nativeId, string handle, int generation, string artifactDigest)
{
    // The actual native store is SQLite, through its installed command-line entry point.
    // Only fixed native IDs, known handles, a numeric generation and a hex digest enter this fixture.
    string Sql(string value) => "'" + value.Replace("'", "''") + "'";
    var start = new ProcessStartInfo("sqlite3")
    {
        RedirectStandardInput = true,
        RedirectStandardError = true,
        RedirectStandardOutput = true,
        UseShellExecute = false
    };
    start.ArgumentList.Add("-batch");
    start.ArgumentList.Add("-bail");
    start.ArgumentList.Add(path);
    using var process = Process.Start(start) ?? throw new InvalidOperationException("SQLite CLI did not start");
    process.StandardInput.WriteLine("CREATE TABLE IF NOT EXISTS events(native_id TEXT NOT NULL, handle TEXT NOT NULL, generation INTEGER NOT NULL, artifact_digest TEXT NOT NULL);");
    process.StandardInput.WriteLine($"INSERT INTO events VALUES ({Sql(nativeId)}, {Sql(handle)}, {generation}, {Sql(artifactDigest)});");
    process.StandardInput.Close();
    var error = process.StandardError.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0)
        throw new InvalidOperationException($"SQLite fixture write failed: {error}");
}

internal sealed record ActiveSnapshot(int Generation, Dictionary<string, string> Handles);
internal sealed record HostState(string ArtifactDigest, string FixtureDigest, string? OverlayDigest,
    Dictionary<string, string> Bindings, Connection[] Connections, ActiveSnapshot? Active, JsonElement Settings);
