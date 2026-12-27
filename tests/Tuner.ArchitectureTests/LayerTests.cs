using System.Reflection;
using NetArchTest.Rules;

namespace Tuner.ArchitectureTests;

public class LayerTests
{
    private static readonly string[] Frameworks =
    [
        "Microsoft.AspNetCore",
        "Microsoft.EntityFrameworkCore",
        "Npgsql",
        "StackExchange.Redis"
    ];

    [Fact]
    public void SharedKernelReferencesNothing()
    {
        Assert.All(
            TunerAssemblies.Get("Tuner.SharedKernel").GetReferences(),
            reference => Assert.StartsWith("System.", reference, StringComparison.Ordinal));
    }

    [Fact]
    public void ApplicationCommonReferencesOnlyTheSharedKernel()
    {
        Assert.Equal(["Tuner.SharedKernel"], GetTunerReferences(TunerAssemblies.Get("Tuner.Application.Common")));
    }

    [Fact]
    public void ApplicationKnowsNoFramework()
    {
        var assemblies = TunerAssemblies.Layers
            .Where(layer => layer.Layer is "Core" or "Application")
            .Select(layer => layer.Assembly)
            .Append(TunerAssemblies.Get("Tuner.Application.Common"));

        var result = Types.InAssemblies(assemblies).ShouldNot().HaveDependencyOnAny(Frameworks).GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void CoreReferencesOnlyTheSharedKernelAndTheRules()
    {
        string[] allowed = ["Tuner.SharedKernel", "Tuner.Schemas.Rules"];

        foreach (var core in TunerAssemblies.Layers.Where(layer => layer.Layer == "Core"))
        {
            var wrong = core.Assembly.GetReferences()
                .Where(reference => !reference.StartsWith("System.", StringComparison.Ordinal) && !allowed.Contains(reference));
            Assert.True(!wrong.Any(), $"{core.Module}.Core references {string.Join(", ", wrong)}");
        }
    }

    [Fact]
    public void OnlyTheApiReferencesInfrastructure()
    {
        foreach (var assembly in TunerAssemblies.All.Where(assembly => assembly.GetName().Name != "Tuner.Api"))
        {
            var name = assembly.GetName().Name!;

            // A module's Infrastructure stands on the shared one, but not on that of another module.
            var isInfrastructure = name.EndsWith(".Infrastructure", StringComparison.Ordinal);
            var wrong = GetTunerReferences(assembly)
                .Where(reference => reference.EndsWith(".Infrastructure", StringComparison.Ordinal))
                .Where(reference => !(isInfrastructure && reference == "Tuner.Infrastructure"));
            Assert.True(!wrong.Any(), $"{name} references {string.Join(", ", wrong)}");
        }
    }

    [Fact]
    public void TheApiUsesModuleInfrastructureOnlyToRegisterIt()
    {
        // Follows from visibility: a module's Infrastructure has one public class, with its Add…Infrastructure method.
        foreach (var infrastructure in TunerAssemblies.Layers.Where(layer => layer.Layer == "Infrastructure"))
        {
            var wrong = infrastructure.Assembly.GetExportedTypes()
                .Where(type => !IsStaticClass(type) && type.Namespace?.EndsWith(".Migrations", StringComparison.Ordinal) != true);
            Assert.True(!wrong.Any(), $"{infrastructure.Module}.Infrastructure shows {string.Join(", ", wrong)}");
        }
    }

    internal static bool IsStaticClass(Type type) => type is { IsAbstract: true, IsSealed: true };

    internal static string Describe(NetArchTest.Rules.TestResult result) =>
        string.Join(", ", (result.FailingTypes ?? []).Select(type => type.FullName));

    private static IEnumerable<string> GetTunerReferences(Assembly assembly) =>
        assembly.GetReferences().Where(reference => reference.StartsWith("Tuner.", StringComparison.Ordinal));
}
