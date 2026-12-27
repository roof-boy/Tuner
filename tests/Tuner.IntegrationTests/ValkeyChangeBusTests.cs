using System.Threading.Channels;
using Microsoft.Extensions.Logging.Abstractions;
using StackExchange.Redis;
using Tuner.Application.Common.Messages;
using Tuner.Infrastructure.Bus;
using Tuner.IntegrationTests.Support;

namespace Tuner.IntegrationTests;

public class ValkeyChangeBusTests(ValkeyServer valkey)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task MessagesReachAnotherReplicaInOrder()
    {
        await using var here = await ConnectAsync();
        await using var there = await ConnectAsync();
        var received = Channel.CreateUnbounded<BusMessage>();
        await using var subscription = await CreateBus(there).SubscribeAsync(
            (message, ct) => received.Writer.WriteAsync(message, ct).AsTask(), _ => Task.CompletedTask, Ct);
        BusMessage[] messages = [.. Enumerable.Range(0, 20).Select(_ => new TokenRevokedMessage(Guid.CreateVersion7()))];

        foreach (var message in messages)
        {
            await CreateBus(here).PublishAsync(message, Ct);
        }

        foreach (var message in messages)
        {
            Assert.Equal(message, await received.Reader.ReadAsync(Ct));
        }
    }

    [Fact]
    public async Task TellsWhenTheConnectionCameBackAndHearsMessagesAgain()
    {
        await using var here = await ConnectAsync();
        await using var there = await ConnectAsync();
        var received = Channel.CreateUnbounded<BusMessage>();
        var reconnected = new TaskCompletionSource();
        await using var subscription = await CreateBus(there).SubscribeAsync(
            (message, ct) => received.Writer.WriteAsync(message, ct).AsTask(),
            _ =>
            {
                reconnected.TrySetResult();
                return Task.CompletedTask;
            }, Ct);

        await here.GetDatabase().ExecuteAsync("CLIENT", "KILL", "TYPE", "pubsub");
        await reconnected.Task.WaitAsync(TimeSpan.FromSeconds(30), Ct);

        var message = new TokenRevokedMessage(Guid.CreateVersion7());
        await CreateBus(here).PublishAsync(message, Ct);
        while (await received.Reader.ReadAsync(Ct) != message)
        {
            // The other test shares the channel.
        }
    }

    private async Task<ConnectionMultiplexer> ConnectAsync() => await ConnectionMultiplexer.ConnectAsync(valkey.ConnectionString);

    private static ValkeyChangeBus CreateBus(ConnectionMultiplexer connection) => new(connection, NullLogger<ValkeyChangeBus>.Instance);
}
