using NetArchTest.Rules;
using Tuner.SharedKernel;

namespace Tuner.ArchitectureTests;

public class ModuleTests
{
    private static readonly string[] LayerNames = ["Core", "Application", "Infrastructure"];

    [Fact]
    public void EveryModuleHasARowAndKnownLayers()
    {
        foreach (var layer in TunerAssemblies.Layers)
        {
            Assert.True(ModuleRows.All.ContainsKey(layer.Module), $"Add {layer.Module} to {nameof(ModuleRows)}.");
            Assert.Contains(layer.Layer, LayerNames);
        }
    }

    [Fact]
    public void AModuleReferencesOnlyApplicationsFromLowerRows()
    {
        foreach (var layer in TunerAssemblies.Layers)
        {
            foreach (var other in TunerAssemblies.Layers.Where(other => other.Module != layer.Module))
            {
                if (!layer.Assembly.GetReferences().Contains(other.Assembly.GetName().Name))
                {
                    continue;
                }

                Assert.True(other.Layer == "Application", $"{layer.Assembly.GetName().Name} references {other.Assembly.GetName().Name}.");
                Assert.True(
                    ModuleRows.All[other.Module] < ModuleRows.All[layer.Module],
                    $"{layer.Module} may not call {other.Module}, which isn't in a lower row.");
            }
        }
    }

    [Fact]
    public void CoreShowsOnlyEnumsAndRecords()
    {
        foreach (var core in TunerAssemblies.Layers.Where(layer => layer.Layer == "Core"))
        {
            var wrong = core.Assembly.GetExportedTypes()
                .Where(type => typeof(Entity).IsAssignableFrom(type) || !(type.IsEnum || IsRecord(type)));
            Assert.True(!wrong.Any(), $"{core.Module}.Core shows {string.Join(", ", wrong)}");
        }
    }

    [Fact]
    public void RepositoryInterfacesAreInternal()
    {
        var result = Types.InAssemblies(GetApplications())
            .That().AreInterfaces().And().HaveNameEndingWith("Repository")
            .ShouldNot().BePublic()
            .GetResult();

        Assert.True(result.IsSuccessful, LayerTests.Describe(result));
    }

    [Fact]
    public void ImplementationsOfAModulesInterfacesAreInternalAndSealed()
    {
        foreach (var layer in TunerAssemblies.Layers)
        {
            var wrong = layer.Assembly.GetTypes()
                .Where(type => type is { IsClass: true, IsAbstract: false } && !IsRecord(type))
                .Where(type => type.GetInterfaces().Any(contract =>
                    contract.Assembly.GetName().Name == $"Tuner.Modules.{layer.Module}.Application"))
                .Where(type => type.IsVisible || !type.IsSealed);
            Assert.True(!wrong.Any(), $"Not internal sealed: {string.Join(", ", wrong)}");
        }
    }

    [Fact]
    public void ApplicationShowsOnlyContracts()
    {
        foreach (var application in TunerAssemblies.Layers.Where(layer => layer.Layer == "Application"))
        {
            var wrong = application.Assembly.GetExportedTypes()
                .Where(type => !(type.IsInterface || type.IsEnum || IsRecord(type) || LayerTests.IsStaticClass(type)));
            Assert.True(!wrong.Any(), $"{application.Module}.Application shows {string.Join(", ", wrong)}");
        }
    }

    private static IEnumerable<System.Reflection.Assembly> GetApplications() =>
        TunerAssemblies.Layers.Where(layer => layer.Layer == "Application").Select(layer => layer.Assembly);

    // The compiler gives every record class this method, and every record struct a PrintMembers.
    private static bool IsRecord(Type type) =>
        type.GetMethod("<Clone>$") is not null
        || (type.IsValueType && type.GetMethod("PrintMembers", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic) is not null);
}
