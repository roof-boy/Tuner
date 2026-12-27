using System.Text.Json;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Tuner.Application.Common.Contracts;
using Tuner.Application.Common.Messages;
using Tuner.Infrastructure.Outbox;

namespace Tuner.Infrastructure.Bus
{
    internal sealed partial class ValkeyChangeBus(IConnectionMultiplexer valkey, ILogger<ValkeyChangeBus> logger) : IChangeBus
    {
        private static readonly RedisChannel Channel = RedisChannel.Literal("tuner:changes");

        private IConnectionMultiplexer Valkey => valkey;

        private ILogger Logger => logger;

        public Task PublishAsync(BusMessage message, CancellationToken ct)
        {
            var payload = JsonSerializer.Serialize(message, OutboxSerializer.Options);
            return valkey.GetSubscriber().PublishAsync(Channel, payload).WaitAsync(ct);
        }

        public async Task<IAsyncDisposable> SubscribeAsync(
            Func<BusMessage, CancellationToken, Task> handler,
            Func<CancellationToken, Task> onReconnected,
            CancellationToken ct)
        {
            // Hands out the messages one by one, in the order they came.
            var queue = await valkey.GetSubscriber().SubscribeAsync(Channel).WaitAsync(ct);
            var subscription = new Subscription(this, queue, onReconnected);
            queue.OnMessage(message => subscription.HandleAsync(message.Message, handler));
            return subscription;
        }

        [LoggerMessage(LogLevel.Error, "A subscriber failed on a message from the change bus")]
        private static partial void LogHandlerFailed(ILogger logger, Exception exception);

        [LoggerMessage(LogLevel.Information, "The connection to the change bus is back. Subscribers clear their caches")]
        private static partial void LogReconnected(ILogger logger);

        private sealed class Subscription : IAsyncDisposable
        {
            private readonly ValkeyChangeBus _bus;
            private readonly ChannelMessageQueue _queue;
            private readonly Func<CancellationToken, Task> _onReconnected;
            private readonly CancellationTokenSource _disposing = new();
            private readonly CancellationToken _stopped;

            public Subscription(ValkeyChangeBus bus, ChannelMessageQueue queue, Func<CancellationToken, Task> onReconnected)
            {
                _bus = bus;
                _queue = queue;
                _onReconnected = onReconnected;
                _stopped = _disposing.Token;
                _bus.Valkey.ConnectionRestored += OnConnectionRestored;
            }

            public async Task HandleAsync(RedisValue payload, Func<BusMessage, CancellationToken, Task> handler)
            {
                try
                {
                    var message = JsonSerializer.Deserialize<BusMessage>((string)payload!, OutboxSerializer.Options);
                    if (message is not null)
                    {
                        await handler(message, _stopped);
                    }
                }
                catch (Exception exception) when (!_stopped.IsCancellationRequested)
                {
                    LogHandlerFailed(_bus.Logger, exception);
                }
                catch (OperationCanceledException)
                {
                    // Disposed while a message was being handled.
                }
            }

            public async ValueTask DisposeAsync()
            {
                _bus.Valkey.ConnectionRestored -= OnConnectionRestored;
                await _disposing.CancelAsync();
                await _queue.UnsubscribeAsync();
                _disposing.Dispose();
            }

            private void OnConnectionRestored(object? sender, ConnectionFailedEventArgs args)
            {
                // There is a second connection for commands. Only this one carries messages.
                if (args.ConnectionType == ConnectionType.Subscription)
                {
                    _ = RunReconnectedAsync();
                }
            }

            private async Task RunReconnectedAsync()
            {
                try
                {
                    LogReconnected(_bus.Logger);

                    // Answers only after the client has subscribed again, so nothing falls in between.
                    await _bus.Valkey.GetSubscriber().PingAsync();
                    await _onReconnected(_stopped);
                }
                catch (Exception exception) when (!_stopped.IsCancellationRequested)
                {
                    LogHandlerFailed(_bus.Logger, exception);
                }
                catch (OperationCanceledException)
                {
                    // Disposed in the meantime.
                }
            }
        }
    }
}
