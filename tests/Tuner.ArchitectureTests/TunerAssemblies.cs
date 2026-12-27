using System.Reflection;

namespace Tuner.ArchitectureTests;

/// <summary>
/// Everything Tuner that was built next to this test. Tuner.Api references every module, so a new one shows up by itself.
/// </summary>
internal static class TunerAssemblies
{
    private const string ModulePrefix = "Tuner.Modules.";

    public static IReadOnlyList<Assembly> All { get; } =
    [
        .. Directory.GetFiles(AppContext.BaseDirectory, "Tuner.*.dll")
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .Where(name => name != typeof(TunerAssemblies).Assembly.GetName().Name)
            .Select(Assembly.Load)
    ];

    public static IReadOnlyList<ModuleLayer> Layers { get; } =
    [
        .. All
            .Select(assembly => (Assembly: assembly, Name: assembly.GetName().Name!))
            .Where(item => item.Name.StartsWith(ModulePrefix, StringComparison.Ordinal))
            .Select(item => ModuleLayer.Parse(item.Assembly, item.Name[ModulePrefix.Length..]))
    ];

    public static Assembly Get(string name) => All.Single(assembly => assembly.GetName().Name == name);

    public static IEnumerable<string> GetReferences(this Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(reference => reference.Name!);
}

/// <param name="Assembly">For example Tuner.Modules.Audit.Core.</param>
/// <param name="Module">For example Audit.</param>
/// <param name="Layer">Core, Application or Infrastructure.</param>
internal sealed record ModuleLayer(Assembly Assembly, string Module, string Layer)
{
    public static ModuleLayer Parse(Assembly assembly, string name)
    {
        var dot = name.LastIndexOf('.');
        return dot < 0 ? new ModuleLayer(assembly, name, "") : new ModuleLayer(assembly, name[..dot], name[(dot + 1)..]);
    }
}
