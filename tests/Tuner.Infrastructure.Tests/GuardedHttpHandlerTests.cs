using System.Net;
using System.Net.Sockets;
using System.Text;
using Tuner.Infrastructure.Http;

namespace Tuner.Infrastructure.Tests;

public sealed class GuardedHttpHandlerTests : IDisposable
{
    private readonly TcpListener _server = new(IPAddress.Loopback, 0);

    public GuardedHttpHandlerTests()
    {
        _server.Start();
    }

    private Uri Url => new($"http://localhost:{((IPEndPoint)_server.LocalEndpoint).Port}/");

    [Fact]
    public async Task RefusesAHostNameThatPointsToAPrivateAddress()
    {
        using var client = new HttpClient(GuardedHttpHandler.Create(new OutboundAddressPolicy([])));

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync(Url, TestContext.Current.CancellationToken));
        Assert.False(_server.Pending());
    }

    [Fact]
    public async Task ReachesAnAllowedAddress()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = new HttpClient(GuardedHttpHandler.Create(new OutboundAddressPolicy([IPNetwork.Parse("127.0.0.0/8")])));

        var answering = AnswerAsync("HTTP/1.1 200 OK\r\nContent-Length: 2\r\n\r\nok", ct);
        Assert.Equal("ok", await client.GetStringAsync(Url, ct));
        await answering;
    }

    [Fact]
    public async Task ChecksRedirectsToo()
    {
        var ct = TestContext.Current.CancellationToken;
        using var client = new HttpClient(GuardedHttpHandler.Create(new OutboundAddressPolicy([IPNetwork.Parse("127.0.0.0/8")])));

        var answering = AnswerAsync("HTTP/1.1 302 Found\r\nLocation: http://169.254.169.254/\r\nContent-Length: 0\r\n\r\n", ct);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync(Url, ct));
        await answering;
    }

    public void Dispose() => _server.Dispose();

    private async Task AnswerAsync(string response, CancellationToken ct)
    {
        using var connection = await _server.AcceptTcpClientAsync(ct);
        await using var stream = connection.GetStream();
        await stream.ReadAtLeastAsync(new byte[1024], 1, cancellationToken: ct);
        await stream.WriteAsync(Encoding.ASCII.GetBytes(response), ct);
    }
}
