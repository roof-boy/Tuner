using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure.Persistence;
using Tuner.IntegrationTests.Support;
using Tuner.SharedKernel;

namespace Tuner.IntegrationTests;

public class UnitOfWorkTests(PostgresServer postgres)
{
    private const string Counts =
        "select (select count(*) from orders.orders) || ' ' || (select count(*) from invoices.invoices) "
        + "|| ' ' || (select count(*) from outbox.messages)";

    private static readonly Error Refused = new(ErrorKind.Forbidden, "test.refused", "Refused on purpose.");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TwoContextsAndTheOutboxCommitTogether()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();

        var result = await scope.Get<IUnitOfWork>().ExecuteAsync(new PlaceOrder("a"), _ => AddBoth(scope, Result.Success()), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("1 1 1", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task AFailedResultLeavesNothing()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();
        var work = scope.Get<IUnitOfWork>();

        var result = await work.ExecuteAsync(new PlaceOrder("a"), async ct =>
        {
            await AddBoth(scope, Result.Success());
            scope.Get<IOutbox>().Append(new OrderPlacedEvent(Guid.CreateVersion7(), DateTimeOffset.UtcNow, "a"));
            await scope.Get<InvoicesDbContext>().SaveChangesAsync(ct);
            return Refused;
        }, Ct);

        Assert.Same(Refused, result.Error);
        Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, Ct));

        // The next operation in the same scope must not bring the old changes back.
        Assert.True((await work.ExecuteAsync(new PlaceOrder("b"), _ => Task.FromResult(Result.Success()), Ct)).IsSuccess);
        Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task AnExceptionLeavesNothing()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();

        await Assert.ThrowsAsync<TimeoutException>(() => scope.Get<IUnitOfWork>().ExecuteAsync(new PlaceOrder("a"), async ct =>
        {
            await AddBoth(scope, Result.Success());
            await scope.Get<OrdersDbContext>().SaveChangesAsync(ct);
            throw new TimeoutException();
        }, Ct));

        Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task ANestedCallJoinsTheOuterTransaction()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();
        var work = scope.Get<IUnitOfWork>();

        var result = await work.ExecuteAsync(new PlaceOrder("outer"), async ct =>
        {
            var transaction = scope.Get<IDbSession>().Transaction;
            var inner = await scope.PlaceOrderAsync("inner", ct);

            Assert.True(inner.IsSuccess);
            Assert.Same(transaction, scope.Get<IDbSession>().Transaction);
            Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, ct));
            return Result.Success();
        }, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("1 0 1", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task AnIgnoredInnerFailureStillFailsTheWhole()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();
        var work = scope.Get<IUnitOfWork>();

        var result = await work.ExecuteAsync(new PlaceOrder("outer"), async ct =>
        {
            await AddBoth(scope, Result.Success());
            await work.ExecuteAsync(new PlaceOrder("inner"), _ => Task.FromResult<Result>(Refused), ct);
            return Result.Success();
        }, Ct);

        Assert.Same(Refused, result.Error);
        Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task ASwallowedInnerExceptionStillFailsTheWhole()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();
        var work = scope.Get<IUnitOfWork>();

        await Assert.ThrowsAsync<TimeoutException>(() => work.ExecuteAsync(new PlaceOrder("outer"), async ct =>
        {
            await AddBoth(scope, Result.Success());
            await Assert.ThrowsAsync<TimeoutException>(() =>
                work.ExecuteAsync(new PlaceOrder("inner"), Task<Result> (_) => throw new TimeoutException(), ct));
            return Result.Success();
        }, Ct));

        Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task AnInvalidRequestNeverOpensAConnection()
    {
        // Nothing listens on this port, so opening a connection would throw.
        await using var host = TestHost.Build("Host=127.0.0.1;Port=1;Username=x;Password=x;Database=x");
        await using var scope = host.CreateScope();

        var result = await scope.Get<IUnitOfWork>().ExecuteAsync(
            new PlaceOrder(""), Task<Result> (_) => throw new InvalidOperationException("Must not run."), Ct);

        Assert.Equal(ErrorKind.ValidationFailed, result.Error?.Kind);
        Assert.Equal("name", Assert.Single(result.Error!.FieldErrors!).Path);
    }

    [Fact]
    public async Task ALostRaceIsAConflict()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await host.PlaceOrderAsync("a", Ct);
        await using var scope = host.CreateScope();

        var result = await scope.Get<IUnitOfWork>().ExecuteAsync(new PlaceOrder("a"), async ct =>
        {
            var order = await scope.Get<OrdersDbContext>().Orders.SingleAsync(ct);
            await host.ExecuteAsync("update orders.orders set name = 'faster'", ct);
            order.Rename("slower");
            return Result.Success();
        }, Ct);

        Assert.Equal(ErrorKind.Conflict, result.Error?.Kind);
        Assert.Equal("faster", await host.QueryAsync<string>("select name from orders.orders", Ct));
    }

    [Fact]
    public async Task AUniqueViolationIsAConflict()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);

        Assert.True((await host.PlaceOrderAsync("a", Ct)).IsSuccess);
        Assert.Equal(ErrorKind.Conflict, (await host.PlaceOrderAsync("a", Ct)).Error?.Kind);
    }

    [Fact]
    public async Task HandlersThatKeepRaisingEventsAreStopped()
    {
        await using var host = await TestHost.CreateAsync(
            postgres, services => services.AddScoped<IDomainEventHandler<OrderPlaced>, EndlessHandler>(), Ct);

        await Assert.ThrowsAsync<InvalidOperationException>(() => host.PlaceOrderAsync("a", Ct));

        Assert.Equal("0 0 0", await host.QueryAsync<string>(Counts, Ct));
    }

    [Fact]
    public async Task AContextReadsOutsideAndInsideAnOperation()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();
        var orders = scope.Get<OrdersDbContext>().Orders;

        Assert.Equal(0, await orders.CountAsync(Ct));
        await scope.PlaceOrderAsync("a", Ct);
        Assert.Equal(1, await orders.CountAsync(Ct));
        await scope.PlaceOrderAsync("b", Ct);
        Assert.Equal(2, await orders.CountAsync(Ct));
    }

    [Fact]
    public async Task ANewChildOfALoadedAggregateIsInserted()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await host.PlaceOrderAsync("a", Ct);
        await using var scope = host.CreateScope();

        var result = await scope.Get<IUnitOfWork>().ExecuteAsync(new PlaceOrder("a"), async ct =>
        {
            (await scope.Get<OrdersDbContext>().Orders.SingleAsync(ct)).AddLine(Guid.CreateVersion7());
            return Result.Success();
        }, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(1L, await host.QueryAsync<long>("select count(*) from orders.order_line", Ct));
    }

    [Fact]
    public async Task TimesAreStoredInUtc()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await using var scope = host.CreateScope();
        var local = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.FromHours(2));

        var result = await scope.Get<IUnitOfWork>().ExecuteAsync(new PlaceOrder("a"), _ =>
        {
            scope.Get<OrdersDbContext>().Orders.Add(new Order(Guid.CreateVersion7(), "a", local));
            return Task.FromResult(Result.Success());
        }, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(local.UtcDateTime, await host.QueryAsync<DateTime>("select placed_at from orders.orders", Ct));
    }

    private static Task<Result> AddBoth(AsyncServiceScope scope, Result result)
    {
        scope.Get<OrdersDbContext>().Orders.Add(new Order(Guid.CreateVersion7(), "a", DateTimeOffset.UtcNow));
        scope.Get<InvoicesDbContext>().Invoices.Add(new Invoice(Guid.CreateVersion7(), "a"));
        return Task.FromResult(result);
    }

    private sealed class EndlessHandler(OrdersDbContext context) : IDomainEventHandler<OrderPlaced>
    {
        public Task HandleAsync(OrderPlaced domainEvent, CancellationToken ct)
        {
            context.ChangeTracker.Entries<Order>().First().Entity.RaiseAgain(domainEvent.OccurredAt);
            return Task.CompletedTask;
        }
    }
}
