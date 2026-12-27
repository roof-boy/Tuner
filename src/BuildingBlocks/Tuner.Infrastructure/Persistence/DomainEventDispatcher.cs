using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Persistence
{
    /// <summary>Finds the handlers for an event by its real type. The list of raised events only knows <see cref="IDomainEvent"/>.</summary>
    internal static class DomainEventDispatcher
    {
        private static readonly ConcurrentDictionary<Type, Invoker> Invokers = new();

        public static Task DispatchAsync(IServiceProvider services, IDomainEvent domainEvent, CancellationToken ct)
        {
            var invoker = Invokers.GetOrAdd(
                domainEvent.GetType(),
                type => (Invoker)Activator.CreateInstance(typeof(Invoker<>).MakeGenericType(type))!);

            return invoker.InvokeAsync(services, domainEvent, ct);
        }

        private abstract class Invoker
        {
            public abstract Task InvokeAsync(IServiceProvider services, IDomainEvent domainEvent, CancellationToken ct);
        }

        private sealed class Invoker<TEvent> : Invoker where TEvent : IDomainEvent
        {
            public override async Task InvokeAsync(IServiceProvider services, IDomainEvent domainEvent, CancellationToken ct)
            {
                foreach (var handler in services.GetServices<IDomainEventHandler<TEvent>>())
                {
                    await handler.HandleAsync((TEvent)domainEvent, ct);
                }
            }
        }
    }
}
