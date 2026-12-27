using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Tuner.IntegrationTests.Support;

namespace Tuner.IntegrationTests;

public sealed class ApiTests(PostgresServer postgres, ValkeyServer valkey) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        var database = await postgres.CreateDatabaseAsync(Ct);
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseSetting("ConnectionStrings:tuner", database)
            .UseSetting("ConnectionStrings:valkey", valkey.ConnectionString)
            .UseEnvironment("Production"));
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://tuner.test") });
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return _factory.DisposeAsync();
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    [InlineData("/scalar/")]
    public async Task Answers(string path)
    {
        var response = await _client.GetAsync(path, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ResponsesHaveTheSecurityHeaders()
    {
        var response = await _client.GetAsync("/health/live", Ct);

        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Contains("'wasm-unsafe-eval'", Assert.Single(response.Headers.GetValues("Content-Security-Policy")), StringComparison.Ordinal);
        Assert.True(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Theory]
    [InlineData("/api/unknown")]
    [InlineData("/api/manage/v1/unknown")]
    public async Task AnUnknownApiRouteIsAProblem(string path)
    {
        var response = await _client.GetAsync(path, Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("request.not_found", await GetCodeAsync(response));
    }

    [Fact]
    public async Task UnsafeManagementRequestsNeedTheAntiforgeryHeader()
    {
        var refused = await _client.PostAsync("/api/manage/v1/unknown", null, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.Equal("security.antiforgery", await GetCodeAsync(refused));

        var token = await _client.GetFromJsonAsync<JsonElement>("/api/manage/v1/antiforgery", Ct);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/manage/v1/unknown");
        request.Headers.Add(token.GetProperty("headerName").GetString()!, token.GetProperty("token").GetString());
        var accepted = await _client.SendAsync(request, Ct);

        // Past the check, there is simply no such route.
        Assert.Equal(HttpStatusCode.NotFound, accepted.StatusCode);
    }

    /// <summary>If the change is intended, copy openapi.v1.received.json over openapi.v1.json and commit it.</summary>
    [Fact]
    public async Task TheOpenApiDocumentIsTheAgreedOne()
    {
        var document = await _client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", Ct);
        var received = JsonSerializer.Serialize(document, Indented).ReplaceLineEndings("\n") + "\n";
        var folder = Path.GetDirectoryName(GetThisFile())!;
        var agreed = await File.ReadAllTextAsync(Path.Combine(folder, "openapi.v1.json"), Ct);

        if (agreed.ReplaceLineEndings("\n") != received)
        {
            await File.WriteAllTextAsync(Path.Combine(folder, "openapi.v1.received.json"), received, Ct);
        }

        Assert.Equal(agreed, received, ignoreLineEndingDifferences: true);
    }

    private static async Task<string?> GetCodeAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("code").GetString();

    private static string GetThisFile([CallerFilePath] string path = "") => path;
}
