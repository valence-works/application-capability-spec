using System.Security.Cryptography;
using System.Text.Json;
using CShells;
using CShells.DependencyInjection;
using CShells.Features;
using CShells.Lifecycle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

if (args.Length != 1) throw new ArgumentException("Pass the shared revoked-binding.json path.");
var bytes = File.ReadAllBytes(args[0]);
var digest = Convert.ToHexStringLower(SHA256.HashData(bytes));
Check.That(digest == "eda35c14ef795177367e721f32985f7a53f33ac8a603cda0290dd2fc13ffb136", "Unexpected fixture bytes");
using var document = JsonDocument.Parse(bytes);
var fixture = document.RootElement;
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
IShell? first = null;
string? historicalReview = null;
foreach (var step in fixture.GetProperty("steps").EnumerateArray())
{
    var action = step.GetProperty("action").GetString()!;
    probe.StartAttempt();
    if (action == "revoke")
        Check.That(probe.Revoked.Add(step.GetProperty("connection").GetString()!), "Repeated revocation");
    if (action == "reset")
        foreach (var slot in step.GetProperty("remove").EnumerateArray())
            Check.That(probe.Bindings.Remove(slot.GetString()!), "Expected an authored binding to reset");
    string? blockedStage = null;
    if (action == "review")
        first = await registry.ActivateAsync("staging");
    else
    {
        var reload = await registry.ReloadAsync("staging");
        if (action == "revoke")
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
            Check.That(probe.Bindings.Count == 0 && probe.Revoked.Contains("telemetry"), "Reset restored authority unexpectedly");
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
        var expectedActiveHandle = action == "revoke" ? probe.InitialBindings.GetValueOrDefault(slot, probe.Default)
            : probe.Decisions[slot].Split('/')[0];
        Check.That(observed[native] == expectedActiveHandle, "Activated feature observed wrong handle");
    }
    if (action != "revoke")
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
    public HashSet<string> Eligible { get; } = fixture.GetProperty("connections").Deserialize<HashSet<string>>()!;
    public string Default { get; } = fixture.GetProperty("default").GetString()!;
    public HashSet<string> Revoked { get; } = [];
    public List<string> Events { get; } = [];
    public Dictionary<string,string> Decisions { get; } = [];
    public string[] Enabled { get; private set; } = [];
    public string[] Implicit { get; private set; } = [];
    public string? PreparedSettings { get; private set; }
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
        var patch = new Dictionary<string,string?>();
        bool refused = false;
        foreach (var slot in Slots)
        {
            var explicitBinding = Bindings.TryGetValue(slot, out var value);
            var handle = explicitBinding ? value! : Default;
            Check.That(Eligible.Contains(handle), "Unrecognized fixture handle");
            var revoked = Revoked.Contains(handle);
            Decisions[slot] = (revoked ? "revoked" : handle) + "/" + (explicitBinding ? "explicit" : "default");
            if (revoked) refused = true;
            else patch[NativeIds[slot] + ":Handle"] = handle;
        }
        if (refused) throw new Refused();
        return Task.FromResult(new ShellSettingsPreparationResult(patch));
    }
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
