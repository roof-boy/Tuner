using Tuner.Application.Common.Messages;

namespace Tuner.Application.Common.Contracts
{
    public interface IChangeBus
    {
        Task PublishAsync(BusMessage message, CancellationToken ct);

        /// <summary>
        /// <paramref name="onReconnected"/> runs after a lost connection came back. Messages sent in between are gone,
        /// so subscribers should clear their caches there.
        /// </summary>
        Task<IAsyncDisposable> SubscribeAsync(
            Func<BusMessage, CancellationToken, Task> handler,
            Func<CancellationToken, Task> onReconnected,
            CancellationToken ct);
    }
}
