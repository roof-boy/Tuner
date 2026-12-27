using Tuner.SharedKernel;

namespace Tuner.Application.Common.Contracts
{
#pragma warning disable CA1711 // Identifiers should not have incorrect suffix
    public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
#pragma warning restore CA1711 // Identifiers should not have incorrect suffix
    {
        Task HandleAsync(TEvent domainEvent, CancellationToken ct);
    }
}
