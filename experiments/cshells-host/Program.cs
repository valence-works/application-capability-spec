using ApplicationCapabilities.Adapters.CShells;
using ApplicationCapabilities.Reference;
using System.Security.Cryptography;
using System.Text.Json;
using CShells;
using CShells.DependencyInjection;
using CShells.Features;
using CShells.Lifecycle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

if (args is ["--projection-checks"])
{
    ProjectionChecks.Run();
    return;
}

if (args.Length is < 1 or > 2) throw new ArgumentException("Pass the shared fixture path and optional read-only control path.");
var bytes = File.ReadAllBytes(args[0]);
var digest = Convert.ToHexStringLower(SHA256.HashData(bytes));
Check.That(digest == "eda35c14ef795177367e721f32985f7a53f33ac8a603cda0290dd2fc13ffb136", "Unexpected fixture bytes");
using var document = JsonDocument.Parse(bytes);
var fixture = document.RootElement;
var omitImplicit = args is [_, "--omit-implicit"];
using var overlay = args.Length == 2 && !omitImplicit ? JsonDocument.Parse(File.ReadAllBytes(args[1])) : null;
if (overlay != null)
    Check.That(overlay.RootElement.GetProperty("baseFixtureSha256").GetString() == digest, "Control targets different fixture");
var probe = new HostProbe(fixture);
var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
services.AddSingleton(probe);
services.AddSingleton<IShellSettingsPreparer>(probe);
var authoredSettings = fixture.GetProperty("settings").GetRawText();
services.AddCShells(builder => builder.WithAssemblyContaining<RecordingDesign>()
    .AddShell("staging", shell => shell.WithFeatures("RecordingDesign", "RecordingTrace")
        .WithConfiguration("Fixture:Settings", authoredSettings)
        .WithConfiguration("RecordingDesign:Enabled", fixture.GetProperty("settings").GetProperty("enabled").GetBoolean())
        .WithConfiguration("RecordingDesign:Batch", fixture.GetProperty("settings").GetProperty("batch").GetInt32())));
await using var root = services.BuildServiceProvider();
var registry = root.GetRequiredService<IShellRegistry>();
if (omitImplicit)
{
    var original = await registry.ActivateAsync("staging");
    var originalBindings = new Dictionary<string, string>(probe.Bindings);
    probe.StartAttempt();
    probe.OmitLogMapping = true;
    var reload = await registry.ReloadAsync("staging");
    const string affected = "example.diagnostics/log#store";
    Check.That(reload.Error is MissingEnrollment error && error.MissingSlots.SequenceEqual([affected]),
        "Host did not identify the omitted implicit participant");
    Check.That(probe.Implicit.SequenceEqual(["RecordingLog"]) && probe.RawPatchSize == 2,
        "Expected a successful raw projection for only the two supplied slots");
    var active = registry.GetActive("staging")!;
    Check.That(ReferenceEquals(original, active) && reload.NewShell is null && reload.Drain is null &&
        probe.Events.SequenceEqual(["prepare"]), "Refused candidate affected the running shell");
    Check.That(originalBindings.Count == probe.Bindings.Count &&
        originalBindings.All(pair => probe.Bindings.GetValueOrDefault(pair.Key) == pair.Value),
        "Incomplete enrollment changed authored assignments");
    var activeLog = active.ServiceProvider.GetServices<Observed>().Single(x => x.Feature == "RecordingLog");
    Check.That(activeLog.Handle == "telemetry", "Refusal changed the active log handle");
    Console.WriteLine(JsonSerializer.Serialize(new { missingSlot = affected, nativeFeature = "RecordingLog",
        implicitIds = probe.Implicit, rawPatchSize = probe.RawPatchSize, activeGeneration = active.Descriptor.Generation,
        candidateEvents = probe.Events, activeLogHandle = activeLog.Handle }));
    return;
}
IShell? first = null;
string? historicalReview = null;
foreach (var baselineStep in fixture.GetProperty("steps").EnumerateArray())
{
    var step = overlay != null && baselineStep.GetProperty("action").GetString() == overlay.RootElement.GetProperty("replaceAction").GetString()
        ? overlay.RootElement.GetProperty("step") : baselineStep;
    var action = step.GetProperty("action").GetString()!;
    probe.StartAttempt();
    bool expectRefusal = action is "revoke" or "restrict-role";
    if (expectRefusal)
    {
        var id = step.GetProperty("connection").GetString()!;
        var current = probe.Connections[id];
        probe.Connections[id] = action == "revoke"
            ? current with { Revision = "2", State = "revoked", ReferenceAvailable = false }
            : current with { Revision = "2", Roles = step.GetProperty("roles").Deserialize<string[]>()! };
    }
    if (overlay != null && action != "review")
    {
        var telemetry = probe.Connections["telemetry"];
        Check.That(telemetry.State == "available" && telemetry.Authorized && telemetry.ReferenceAvailable &&
            telemetry.Roles.SequenceEqual(["ro"]), "Read-only control did not preserve availability");
    }
    if (action == "reset")
        foreach (var slot in step.GetProperty("remove").EnumerateArray())
            Check.That(probe.Bindings.Remove(slot.GetString()!), "Expected an authored binding to reset");
    string? blockedStage = null;
    if (action == "review")
        first = await registry.ActivateAsync("staging");
    else
    {
        var reload = await registry.ReloadAsync("staging");
        if (expectRefusal)
        {
            Check.That(reload.Error is Refused && reload.NewShell is null && reload.Drain is null, "Wrong refusal boundary");
            blockedStage = ((Refused)reload.Error!).Stage;
            Check.That(ReferenceEquals(first, registry.GetActive("staging")), "Lost prior generation");
            Check.That(probe.Events.SequenceEqual(["prepare"]), "Candidate side effects on refusal");
            Check.That(probe.Bindings.OrderBy(x => x.Key).SequenceEqual(probe.InitialBindings.OrderBy(x => x.Key)),
                "Revocation changed explicit assignments");
        }
        else
        {
            Check.That(action == "reset" && reload.Error is null && reload.NewShell != null, "Fresh generation failed");
            Check.That(ReferenceEquals(reload.NewShell, registry.GetActive("staging")) &&
                !ReferenceEquals(first, reload.NewShell) && reload.NewShell!.Descriptor.Generation > first!.Descriptor.Generation,
                "Reset did not activate a distinct generation");
            Check.That(probe.Bindings.Count == 0 && probe.Connections["telemetry"].Revision == "2", "Reset restored authority unexpectedly");
        }
    }
    var active = registry.GetActive("staging")!;
    Check.That(active.State == ShellLifecycleState.Active, "Registry did not retain an active generation");
    var registrations = active.ServiceProvider.GetServices<Observed>().ToArray();
    var observed = registrations.ToDictionary(x => x.Feature, x => x.Handle);
    var design = registrations.Single(x => x.Feature == "RecordingDesign");
    Check.That(!design.Enabled && design.Batch == 0, "Native feature lost explicit false or zero");
    var expected = step.GetProperty("expect").EnumerateArray().Select(x => x.GetString()).ToArray();
    Check.That(probe.Slots.Select(k => probe.Decisions[k]).SequenceEqual(expected), "Portable observation differs from fixture");
    Check.That(observed.Count == 3 && probe.PreparedSettings == authoredSettings, "Missing registrations or settings");
    foreach (var (slot, native) in HostProbe.NativeIds)
    {
        var expectedActiveHandle = expectRefusal ? probe.InitialBindings.GetValueOrDefault(slot, probe.Default)
            : probe.Decisions[slot].Split('/')[0];
        Check.That(observed[native] == expectedActiveHandle, "Activated feature observed wrong handle");
    }
    if (!expectRefusal)
    {
        Check.That(probe.Events[0] == "prepare" && probe.Events.Count == 7, "Preparation order or feature count changed");
        foreach (var id in HostProbe.NativeIds.Values)
            Check.That(probe.Events.IndexOf("ctor:" + id) > 0 &&
                probe.Events.IndexOf("register:" + id) > probe.Events.IndexOf("ctor:" + id), "Feature lifecycle order");
    }
    var line = JsonSerializer.Serialize(new { action, fixtureSha256 = digest, scope = active.Descriptor.Name,
        decisions = probe.Decisions, nativeIds = HostProbe.NativeIds, enabled = probe.Enabled, implicitIds = probe.Implicit,
        authoredBindings = probe.Bindings, activeGeneration = active.Descriptor.Generation,
        observedHandles = observed, candidateEvents = probe.Events, settings = fixture.GetProperty("settings"),
        observedDesignSettings = new { enabled = design.Enabled, batch = design.Batch },
        candidateConstructions = probe.Events.Count(x => x.StartsWith("ctor:", StringComparison.Ordinal)),
        candidateRegistrations = probe.Events.Count(x => x.StartsWith("register:", StringComparison.Ordinal)),
        blockedStage });
    if (overlay != null)
    {
        var entry = System.Text.Json.Nodes.JsonNode.Parse(line)!.AsObject();
        entry["connectionFacts"] = JsonSerializer.SerializeToNode(probe.Connections);
        line = entry.ToJsonString();
    }
    Console.WriteLine(line);
    if (action == "review") historicalReview = line;
    else
    {
        using var history = JsonDocument.Parse(historicalReview!);
        var old = history.RootElement;
        Check.That(old.GetProperty("authoredBindings").EnumerateObject().Count() == 2 &&
            old.GetProperty("activeGeneration").GetInt32() == first!.Descriptor.Generation &&
            old.GetProperty("observedHandles").GetProperty("RecordingLog").GetString() == "telemetry", "Historical review changed");
    }
}

public sealed class HostProbe(JsonElement fixture) : IShellSettingsPreparer
{
    public static readonly Dictionary<string, string> NativeIds = new()
    {
        ["example.workflow/design#store"] = "RecordingDesign",
        ["example.diagnostics/log#store"] = "RecordingLog",
        ["example.diagnostics/trace#store"] = "RecordingTrace"
    };
    public string[] Slots { get; } = fixture.GetProperty("slots").Deserialize<string[]>()!;
    public Dictionary<string,string> InitialBindings { get; } = fixture.GetProperty("initialBindings").Deserialize<Dictionary<string,string>>()!;
    public Dictionary<string,string> Bindings { get; } = fixture.GetProperty("initialBindings").Deserialize<Dictionary<string,string>>()!;
    public string Default { get; } = fixture.GetProperty("default").GetString()!;
    private readonly string scope = fixture.GetProperty("scope").GetString()!;
    private readonly string role = fixture.GetProperty("requirement").GetProperty("role").GetString()!;
    private readonly string type = fixture.GetProperty("requirement").GetProperty("type").GetString()!;
    private readonly string provider = fixture.GetProperty("native").GetProperty("foundation").GetProperty("provider").GetString()!;
    public Dictionary<string, Connection> Connections { get; } = CreateConnections(fixture);

    private static Dictionary<string, Connection> CreateConnections(JsonElement input)
    {
        var requirement = input.GetProperty("requirement");
        return input.GetProperty("connections").Deserialize<string[]>()!.ToDictionary(id => id, id => new Connection(
            id, input.GetProperty("scope").GetString()!, requirement.GetProperty("type").GetString()!,
            input.GetProperty("native").GetProperty("foundation").GetProperty("provider").GetString()!,
            [requirement.GetProperty("role").GetString()!], "1", "available", true, true));
    }
    public List<string> Events { get; } = [];
    public Dictionary<string,string> Decisions { get; } = [];
    public string[] Enabled { get; private set; } = [];
    public string[] Implicit { get; private set; } = [];
    public string? PreparedSettings { get; private set; }
    public bool OmitLogMapping { get; set; }
    public int? RawPatchSize { get; private set; }
    public void StartAttempt() { Events.Clear(); Decisions.Clear(); }
    public Task<ShellSettingsPreparationResult> PrepareAsync(ShellSettingsPreparationContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Check.That(Events.Count == 0, "Feature constructed before preparation");
        Events.Add("prepare");
        Enabled = context.EnabledFeatureIds.ToArray();
        Implicit = context.ImplicitFeatureIds.ToArray();
        Check.That(Enabled.Length == 3 && Enabled.ToHashSet().SetEquals(NativeIds.Values) &&
            Implicit.SequenceEqual(["RecordingLog"]) && context.RequestedFeatureIds.ToHashSet().SetEquals(["RecordingDesign","RecordingTrace"]),
            "Expected dependency-enabled log in final feature set");
        Check.That(context.ShellId.Name == fixture.GetProperty("scope").GetString(), "Unexpected shell scope");
        PreparedSettings = context.ConfigurationData["Fixture:Settings"];
        var defaults = new[] { new Designation("staging-default", scope, type, provider, role, Default, "1") };
        var mappings = Slots.Where(key => !OmitLogMapping || NativeIds[key] != "RecordingLog").Select(key =>
        {
            var parts = key.Split('#', 2);
            var slot = new Slot(parts[0], parts[1], type, provider, role);
            return new NamedReferenceMapping(slot, NativeIds[key], "Handle", Bindings.GetValueOrDefault(key));
        }).ToArray();
        var referenceNames = Connections.Keys.ToDictionary(id => id, id => id);
        var projection = NamedReferenceProjection.Prepare(context, scope, mappings, defaults, Connections.Values.ToArray(), referenceNames);
        RawPatchSize = projection.Patch?.ConfigurationData.Count;
        // This fixture's enrollment catalog is independent of the submitted mapping list.
        var mapped = mappings.Select(m => (m.FeatureId, Key: m.Slot.Consumer + "#" + m.Slot.Id)).ToHashSet();
        var missing = NativeIds.Where(pair => Enabled.Contains(pair.Value) && !mapped.Contains((pair.Value, pair.Key)))
            .Select(pair => pair.Key).ToArray();
        if (missing.Length > 0) throw new MissingEnrollment(missing);
        foreach (var decision in projection.Decisions)
        {
            var result = decision.Binding;
            Decisions[decision.Slot.Consumer + "#" + decision.Slot.Id] =
                (result.ReferenceResolved ? result.ConnectionId : result.Status) + "/" + result.Source;
        }
        if (projection.Patch is null) throw new Refused();
        return Task.FromResult(projection.Patch);
    }
}

public sealed class MissingEnrollment(string[] missingSlots) : Exception
{
    public string[] MissingSlots { get; } = missingSlots;
}

public sealed class Refused : Exception
{
    public string Stage => "deployment";
}
public sealed record Observed(string Feature, string Handle, bool Enabled, int Batch);
public abstract class RecordingFeature : IShellFeature
{
    private readonly string id;
    private readonly HostProbe probe;
    protected RecordingFeature(string id, HostProbe probe)
    {
        this.id = id;
        this.probe = probe;
        probe.Events.Add("ctor:" + id);
    }
    public string Handle { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public int Batch { get; set; } = 99;
    public void ConfigureServices(IServiceCollection services)
    {
        probe.Events.Add("register:" + id);
        services.AddSingleton(new Observed(id, Handle, Enabled, Batch));
    }
}
[ShellFeature("RecordingDesign")]
public sealed class RecordingDesign(HostProbe probe) : RecordingFeature("RecordingDesign", probe);
[ShellFeature("RecordingLog")]
public sealed class RecordingLog(HostProbe probe) : RecordingFeature("RecordingLog", probe);
[ShellFeature("RecordingTrace", DependsOn = ["RecordingLog"])]
public sealed class RecordingTrace(HostProbe probe) : RecordingFeature("RecordingTrace", probe);

public static class Check
{
    public static void That(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
