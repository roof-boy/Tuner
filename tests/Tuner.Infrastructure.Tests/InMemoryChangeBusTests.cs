using Microsoft.Extensions.Logging.Abstractions;
using Tuner.Application.Common.Messages;
using Tuner.Infrastructure.Bus;

namespace Tuner.Infrastructure.Tests;

public class InMemoryChangeBusTests
{
    private readonly InMemoryChangeBus _bus = new(NullLogger<InMemoryChangeBus>.Instance);

    [Fact]
    public async Task EverySubscriberHearsAMessageEvenWhenOneFails()
    {
        var ct = TestContext.Current.CancellationToken;
        var message = new TokenRevokedMessage(Guid.CreateVersion7());
        var received = new List<BusMessage>();
        await using var failing = await _bus.SubscribeAsync((_, _) => throw new InvalidOperationException(), _ => Task.CompletedTask, ct);
        await using var working = await _bus.SubscribeAsync(Receive(received), _ => Task.CompletedTask, ct);

        await _bus.PublishAsync(message, ct);

        Assert.Equal([message], received);
    }

    [Fact]
    public async Task ADisposedSubscriberHearsNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var received = new List<BusMessage>();
        var subscription = await _bus.SubscribeAsync(Receive(received), _ => Task.CompletedTask, ct);

        await subscription.DisposeAsync();
        await _bus.PublishAsync(new IdentityProvidersChangedMessage(), ct);

        Assert.Empty(received);
    }

    private static Func<BusMessage, CancellationToken, Task> Receive(List<BusMessage> received) => (message, _) =>
    {
        received.Add(message);
        return Task.CompletedTask;
    };
}
