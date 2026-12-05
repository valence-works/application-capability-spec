using System.Reflection;
using System.Runtime.InteropServices;
using ApplicationCapabilities.Reference;

internal static class InspectPackage
{
    public static void Run()
    {
        var core = typeof(BindingResolver).Assembly;
        var consumer = typeof(InspectPackage).Assembly;
        var name = core.GetName();
        if (name.Name != "ApplicationCapabilities.Core" || core == consumer ||
            typeof(Slot).Assembly != core || typeof(Connection).Assembly != core ||
            typeof(Designation).Assembly != core || typeof(Result).Assembly != core)
            throw new InvalidOperationException("Portable policy must come from the installed core assembly.");
        var version = core.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (version?.Split('+')[0] != "0.1.0-preview.1")
            throw new InvalidOperationException("Unexpected core preview version.");
        var references = core.GetReferencedAssemblies().Select(r => r.Name!).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        var allowed = new HashSet<string>(StringComparer.Ordinal) { "System.Runtime", "System.Collections", "System.Linq" };
        if (references.Any(r => !allowed.Contains(r)) ||
            !consumer.GetReferencedAssemblies().Any(r => r.Name == name.Name))
            throw new InvalidOperationException("Unexpected portable assembly references.");
        Console.WriteLine($"core={name.Name}; version={version}; references={string.Join(",", references)}");
        Console.WriteLine($"runtime={RuntimeInformation.FrameworkDescription}; consumer={AppContext.TargetFrameworkName}");
    }
}
