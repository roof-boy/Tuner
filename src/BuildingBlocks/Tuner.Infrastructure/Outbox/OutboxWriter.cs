using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Persistence;

namespace Tuner.Infrastructure.Outbox
{
    /// <summary>Only adds the row. The unit of work saves it, wakes the dispatcher and commits.</summary>
    internal sealed class OutboxWriter(IDbSession session, OutboxDbContext context) : IOutbox
    {
        public void Append<TEvent>(TEvent integrationEvent) where TEvent : IIntegrationEvent
        {
            if (!session.IsActive)
            {
                throw new InvalidOperationException(
                    $"{typeof(TEvent).Name} was appended outside IUnitOfWork.ExecuteAsync, so nothing would save it.");
            }

            context.Messages.Add(OutboxSerializer.ToMessage(integrationEvent));
        }
    }
}
