using Microsoft.Extensions.Configuration;
using Tuner.Infrastructure.Hosting;

namespace Tuner.Infrastructure.Tests;

public class TunerRolesTests
{
    [Theory]
    [InlineData(null, TunerRoles.All)]
    [InlineData("", TunerRoles.All)]
    [InlineData("api", TunerRoles.Api)]
    [InlineData("Worker", TunerRoles.Worker)]
    [InlineData("api, worker", TunerRoles.All)]
    public void ReadsTheSetting(string? setting, TunerRoles expected)
    {
        Assert.Equal(expected, Configure(setting).GetTunerRoles());
    }

    [Fact]
    public void AnUnknownRoleThrows()
    {
        Assert.Throws<InvalidOperationException>(() => Configure("apy").GetTunerRoles());
    }

    private static IConfiguration Configure(string? setting) =>
        new ConfigurationBuilder().AddInMemoryCollection([new("Tuner:Roles", setting)]).Build();
}
