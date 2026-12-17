using System.Text.Json;
using ValenceWorks.Keelchart;

if (args is not ["plan", var path])
{
    Console.Error.WriteLine("Usage: keelchart plan <intent.json>");
    return 1;
}

try
{
    var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
    byte[] Read(string name) => File.ReadAllBytes(Path.Combine(directory, name + ".json"));
    var plan = KeelchartPlanner.Plan(File.ReadAllBytes(path), Read("catalog"), Read("preset"),
        Read("mappings"), Read("inventory"));
    Console.WriteLine(JsonSerializer.Serialize(plan, new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    }));
    return 0;
}
catch (PlanException error)
{
    return Fail(error.Code, error.Message);
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    return Fail("input-error", "Cannot read the intent or its adjacent catalog, preset, mappings and inventory.");
}

static int Fail(string code, string message)
{
    Console.Error.WriteLine(JsonSerializer.Serialize(new { code, message }));
    return 2;
}
