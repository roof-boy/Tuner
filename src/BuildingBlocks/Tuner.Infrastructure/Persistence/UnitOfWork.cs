using System.Diagnostics;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Outbox;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Persistence
{
    internal sealed class UnitOfWork(
        DbSession session,
        IActorContext actor,
        IServiceProvider services,
        ILogger<UnitOfWork> logger) : IUnitOfWork
    {
        private const int MaxEventRounds = 10;

        private static readonly Error LostRace = new(
            ErrorKind.Conflict, "concurrency.conflict", "Someone else changed this at the same time. Load it again and retry.");

        private static readonly Error AlreadyExists = new(
            ErrorKind.Conflict, "concurrency.already_exists", "Something with the same unique value already exists.");

        public Task<Result<T>> ExecuteAsync<TRequest, T>(
            TRequest request, Func<CancellationToken, Task<Result<T>>> work, CancellationToken ct) =>
            TraceAsync(request, work, Result.Failure<T>, ct);

        public Task<Result> ExecuteAsync<TRequest>(
            TRequest request, Func<CancellationToken, Task<Result>> work, CancellationToken ct) =>
            TraceAsync(request, work, Result.Failure, ct);

        private async Task<TResult> TraceAsync<TRequest, TResult>(
            TRequest request, Func<CancellationToken, Task<TResult>> work, Func<Error, TResult> fail, CancellationToken ct)
            where TResult : Result
        {
            var operation = typeof(TRequest).Name;
            using var activity = TunerTelemetry.Source.StartActivity(operation);
            using var scope = logger.BeginScope(new Dictionary<string, object?>
            {
                ["Operation"] = operation,
                ["ActorKind"] = actor.Kind,
                ["ActorId"] = actor.Id
            });

            try
            {
                var result = session.IsActive
                    ? await JoinAsync(request, work, fail, ct)
                    : await RunAsync(request, work, fail, ct);

                if (result.IsFailure)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, result.Error!.Code);
                }

                return result;
            }
            catch (Exception exception)
            {
                activity?.SetStatus(ActivityStatusCode.Error, exception.GetType().Name);
                throw;
            }
        }

        /// <summary>An inner call. The outermost one commits, unless this one failed.</summary>
        private async Task<TResult> JoinAsync<TRequest, TResult>(
            TRequest request, Func<CancellationToken, Task<TResult>> work, Func<Error, TResult> fail, CancellationToken ct)
            where TResult : Result
        {
            try
            {
                var invalid = await ValidateAsync(request, ct);
                var result = invalid is null ? await work(ct) : fail(invalid);
                if (result.IsFailure)
                {
                    session.MarkFailed(result.Error!);
                }

                return result;
            }
            catch (Exception exception)
            {
                session.MarkFailed(exception);
                throw;
            }
        }

        private async Task<TResult> RunAsync<TRequest, TResult>(
            TRequest request, Func<CancellationToken, Task<TResult>> work, Func<Error, TResult> fail, CancellationToken ct)
            where TResult : Result
        {
            if (await ValidateAsync(request, ct) is { } invalid)
            {
                return fail(invalid);
            }

            try
            {
                try
                {
                    await session.BeginAsync(ct);

                    var result = await work(ct);
                    if (result.IsFailure)
                    {
                        return result;
                    }

                    await HandleDomainEventsAsync(ct);

                    // The outer code may have ignored a failure further down.
                    session.InnerException?.Throw();
                    if (session.InnerError is { } innerError)
                    {
                        return fail(innerError);
                    }

                    await SaveAsync(ct);
                    await session.CommitAsync(ct);
                    return result;
                }
                finally
                {
                    await session.EndAsync();
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                return fail(LostRace);
            }
            catch (Exception exception) when (IsUniqueViolation(exception))
            {
                return fail(AlreadyExists);
            }
        }

        private async Task<Error?> ValidateAsync<TRequest>(TRequest request, CancellationToken ct)
        {
            if (services.GetService<IValidator<TRequest>>() is not { } validator)
            {
                return null;
            }

            var validation = await validator.ValidateAsync(request, ct);
            if (validation.IsValid)
            {
                return null;
            }

            return new Error(
                ErrorKind.ValidationFailed,
                "validation.failed",
                "Some fields are not valid.",
                [.. validation.Errors.Select(error => new FieldError(ToJsonPath(error.PropertyName), error.ErrorCode, error.ErrorMessage))]);
        }

        private async Task HandleDomainEventsAsync(CancellationToken ct)
        {
            for (var round = 1; ; round++)
            {
                var events = TakeDomainEvents();
                if (events.Count == 0)
                {
                    return;
                }

                if (round > MaxEventRounds)
                {
                    throw new InvalidOperationException(
                        $"Handlers still raise new domain events after {MaxEventRounds} rounds. The last was {events[0].GetType().Name}.");
                }

                foreach (var domainEvent in events)
                {
                    await DomainEventDispatcher.DispatchAsync(services, domainEvent, ct);
                }
            }
        }

        private List<IDomainEvent> TakeDomainEvents()
        {
            var events = new List<IDomainEvent>();
            foreach (var context in session.Contexts)
            {
                foreach (var entry in context.ChangeTracker.Entries<AggregateRoot>())
                {
                    events.AddRange(entry.Entity.DomainEvents);
                    entry.Entity.ClearDomainEvents();
                }
            }

            return events;
        }

        private async Task SaveAsync(CancellationToken ct)
        {
            foreach (var context in session.Contexts.Where(context => context is not OutboxDbContext))
            {
                await context.SaveChangesAsync(ct);
            }

            // The outbox rows go last.
            foreach (var outbox in session.Contexts.OfType<OutboxDbContext>())
            {
                var hasMessages = outbox.ChangeTracker.Entries<OutboxMessage>().Any(entry => entry.State == EntityState.Added);
                await outbox.SaveChangesAsync(ct);
                if (hasMessages)
                {
                    await outbox.Database.ExecuteSqlRawAsync(OutboxSchema.NotifySql, ct);
                }
            }
        }

        private static bool IsUniqueViolation(Exception exception) =>
            (exception as PostgresException ?? exception.InnerException as PostgresException)
                ?.SqlState == PostgresErrorCodes.UniqueViolation;

        // Clients see JSON, so Items[0].DisplayName becomes items[0].displayName.
        private static string ToJsonPath(string propertyName) =>
            string.Join('.', propertyName.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
    }
}
