using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Tuner.Application.Common.Contracts;
using Tuner.Application.Common.Messages;

namespace Tuner.Infrastructure.Bus
{
    /// <summary>For one server without Valkey, and for tests. There is no connection to lose.</summary>
    internal sealed partial class InMemoryChangeBus(ILogger<InMemoryChangeBus> logger) : IChangeBus
    {
        private readonly ConcurrentDictionary<Subscription, Func<BusMessage, CancellationToken, Task>> _handlers = new();

        public async Task PublishAsync(BusMessage message, CancellationToken ct)
        {
            foreach (var handler in _handlers.Values)
            {
                try
                {
                    await handler(message, ct);
                }
                catch (Exception exception) when (!ct.IsCancellationRequested)
                {
                    // As with Valkey, the sender never hears about a failing subscriber.
                    LogHandlerFailed(logger, exception, message.GetType().Name);
                }
            }
        }

        public Task<IAsyncDisposable> SubscribeAsync(
            Func<BusMessage, CancellationToken, Task> handler,
            Func<CancellationToken, Task> onReconnected,
            CancellationToken ct)
        {
            var subscription = new Subscription(this);
            _handlers[subscription] = handler;
            return Task.FromResult<IAsyncDisposable>(subscription);
        }

        [LoggerMessage(LogLevel.Error, "A subscriber failed on {MessageType}")]
        private static partial void LogHandlerFailed(ILogger logger, Exception exception, string messageType);

        private sealed class Subscription(InMemoryChangeBus bus) : IAsyncDisposable
        {
            public ValueTask DisposeAsync()
            {
                bus._handlers.TryRemove(this, out _);
                return ValueTask.CompletedTask;
            }
        }
    }
}
