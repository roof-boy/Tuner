using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tuner.Application.Common.Contracts;

namespace Tuner.Infrastructure.Outbox
{
    /// <summary>Tells the dispatcher which consumer wants which event.</summary>
    public sealed class OutboxConsumerRegistration
    {
        private readonly Func<IServiceProvider, IIntegrationEvent, CancellationToken, Task> _consume;

        internal OutboxConsumerRegistration(
            Type eventType, string consumer, Func<IServiceProvider, IIntegrationEvent, CancellationToken, Task> consume)
        {
            EventType = eventType;
            Consumer = consumer;
            _consume = consume;
        }

        public Type EventType { get; }

        /// <summary>Stored in the receipts. Renaming a consumer class lets it see its unfinished messages again.</summary>
        public string Consumer { get; }

        internal Task ConsumeAsync(IServiceProvider services, IIntegrationEvent integrationEvent, CancellationToken ct) =>
            _consume(services, integrationEvent, ct);
    }

    public static class OutboxRegistration
    {
        /// <summary>Call once for each event that the consumer handles.</summary>
        public static IServiceCollection AddIntegrationEventConsumer<TEvent, TConsumer>(this IServiceCollection services)
            where TEvent : class, IIntegrationEvent
            where TConsumer : class, IIntegrationEventConsumer<TEvent>
        {
            services.TryAddScoped<TConsumer>();
            return services.AddSingleton(new OutboxConsumerRegistration(
                typeof(TEvent),
                typeof(TConsumer).FullName!,
                (provider, integrationEvent, ct) =>
                    provider.GetRequiredService<TConsumer>().ConsumeAsync((TEvent)integrationEvent, ct)));
        }
    }
}
