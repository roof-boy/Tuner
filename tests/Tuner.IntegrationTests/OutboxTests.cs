using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Tuner.Application.Common.Contracts;
using Tuner.Application.Common.Messages;
using Tuner.Infrastructure.Outbox;
using Tuner.IntegrationTests.Support;
using Tuner.SharedKernel;

namespace Tuner.IntegrationTests;

public class OutboxTests(PostgresServer postgres)
{
    private const string Pending = "select count(*) from outbox.messages where dispatched_at is null and parked_at is null";

    private readonly Journal _journal = new();
    private readonly FakeTimeProvider _time = new(DateTimeOffset.UtcNow);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ACommittedMessageReachesItsConsumerExactlyOnce()
    {
        await using var host = await CreateHostAsync();
        await host.PlaceOrderAsync("a", Ct);
        using var dispatcher = CreateDispatcher(host);

        Assert.Equal(1, await dispatcher.RunBatchAsync(Ct));
        Assert.Equal(0, await dispatcher.RunBatchAsync(Ct));

        Assert.Equal(["first a", "second a"], _journal.Entries.Order());
        Assert.Equal(0L, await host.QueryAsync<long>(Pending, Ct));
    }

    [Fact]
    public async Task TheRunningDispatcherPicksUpNewMessages()
    {
        await using var host = await CreateHostAsync();
        using var dispatcher = CreateDispatcher(host, TimeProvider.System);
        await dispatcher.StartAsync(Ct);

        await host.PlaceOrderAsync("a", Ct);
        await host.PlaceOrderAsync("b", Ct);
        while (await host.QueryAsync<long>(Pending, Ct) > 0)
        {
            await Task.Delay(20, Ct);
        }

        await dispatcher.StopAsync(Ct);
        Assert.Equal(4, _journal.Entries.Count);
    }

    [Fact]
    public async Task OnlyTheConsumerThatFailedRunsAgain()
    {
        await using var host = await CreateHostAsync();
        await host.PlaceOrderAsync("a", Ct);
        using var dispatcher = CreateDispatcher(host);
        _journal.FailuresLeft = 1;

        await dispatcher.RunBatchAsync(Ct);
        Assert.Equal(["second a"], _journal.Entries);
        Assert.Equal(0, await dispatcher.RunBatchAsync(Ct));

        _time.Advance(TimeSpan.FromMinutes(1));
        await dispatcher.RunBatchAsync(Ct);
        Assert.Equal(["second a", "first a"], _journal.Entries);
    }

    [Fact]
    public async Task AFailingConsumerLeavesNoChangesAndNoReceipt()
    {
        await using var host = await CreateHostAsync();
        await host.PlaceOrderAsync("a", Ct);
        using var dispatcher = CreateDispatcher(host);
        _journal.FailuresLeft = 1;

        await dispatcher.RunBatchAsync(Ct);

        Assert.Equal(0L, await host.QueryAsync<long>("select count(*) from invoices.invoices", Ct));
        Assert.Equal(1L, await host.QueryAsync<long>("select count(*) from outbox.receipts", Ct));
    }

    [Fact]
    public async Task TwoDispatchersNeverHandleOneMessageTwice()
    {
        const int count = 100;
        await using var host = await CreateHostAsync();
        for (var i = 0; i < count; i++)
        {
            await host.PlaceOrderAsync($"order {i}", Ct);
        }

        using var left = CreateDispatcher(host);
        using var right = CreateDispatcher(host);
        var handled = await Task.WhenAll(DrainAsync(left), DrainAsync(right));

        Assert.All(handled, share => Assert.True(share > 0));
        Assert.Equal(count, handled.Sum());
        Assert.Equal(count * 2, _journal.Entries.Count);
        Assert.Equal(count * 2, _journal.Entries.Distinct().Count());
        Assert.Equal((long)count, await host.QueryAsync<long>("select count(*) from invoices.invoices", Ct));
    }

    [Fact]
    public async Task AMessageIsParkedAfterTenAttemptsAndRaisesAnAlert()
    {
        await using var host = await CreateHostAsync();
        await host.PlaceOrderAsync("a", Ct);
        using var dispatcher = CreateDispatcher(host);
        _journal.FailuresLeft = int.MaxValue;

        for (var i = 0; i < OutboxDispatcher.MaxAttempts; i++)
        {
            Assert.Equal(1, await dispatcher.RunBatchAsync(Ct));
            _time.Advance(TimeSpan.FromMinutes(6));
        }

        Assert.Equal(1L, await host.QueryAsync<long>("select count(*) from outbox.messages where parked_at is not null", Ct));
        Assert.Equal(
            typeof(FirstConsumer).FullName,
            await host.QueryAsync<string>(
                "select payload ->> 'consumer' from outbox.messages where type = 'OutboxMessageParkedEvent'", Ct));

        // The alert itself goes out, and the parked message stays where it is.
        Assert.Equal(1, await dispatcher.RunBatchAsync(Ct));
        Assert.Equal(0, await dispatcher.RunBatchAsync(Ct));
    }

    [Fact]
    public async Task AppendingOutsideAnOperationThrows()
    {
        await using var host = await CreateHostAsync();
        await using var scope = host.CreateScope();
        var outbox = scope.Get<IOutbox>();

        Assert.Throws<InvalidOperationException>(() =>
            outbox.Append(new OrderPlacedEvent(Guid.CreateVersion7(), DateTimeOffset.UtcNow, "a")));
    }

    [Fact]
    public async Task ReplayStartsTenSecondsEarlierAndLeavesOutOtherEvents()
    {
        await using var host = await CreateHostAsync();
        var now = DateTimeOffset.UtcNow;
        var tooOld = await AppendNoticeAsync(host, now.AddSeconds(-60));
        var slow = await AppendNoticeAsync(host, now.AddSeconds(-35));
        var last = await AppendNoticeAsync(host, now.AddSeconds(-30));
        var next = await AppendNoticeAsync(host, now);
        await host.PlaceOrderAsync("a", Ct);

        var replay = await host.Get<IOutboxReader>().ReadSinceAsync(last, Ct);

        Assert.False(replay.HasGap);
        Assert.Equal([slow, next], replay.Notices.Select(notice => notice.Id));
        Assert.DoesNotContain(tooOld, replay.Notices.Select(notice => notice.Id));
    }

    [Fact]
    public async Task ReplayReportsAGapForOldAndUnknownIds()
    {
        await using var host = await CreateHostAsync();
        var reader = host.Get<IOutboxReader>();

        Assert.True((await reader.ReadSinceAsync(Guid.CreateVersion7(DateTimeOffset.UtcNow.AddHours(-24)), Ct)).HasGap);
        Assert.True((await reader.ReadSinceAsync(Guid.NewGuid(), Ct)).HasGap);
        Assert.False((await reader.ReadSinceAsync(Guid.CreateVersion7(DateTimeOffset.UtcNow.AddHours(-23)), Ct)).HasGap);
    }

    [Fact]
    public async Task CleanUpDeletesOnlyOldDispatchedMessages()
    {
        await using var host = await CreateHostAsync();
        foreach (var name in new[] { "old", "parked", "recent", "waiting" })
        {
            await host.PlaceOrderAsync(name, Ct);
        }

        await host.ExecuteAsync(
            """
            update outbox.messages set dispatched_at = now() - interval '25 hours' where payload ->> 'name' = 'old';
            update outbox.messages set parked_at = now() - interval '25 hours' where payload ->> 'name' = 'parked';
            update outbox.messages set dispatched_at = now() - interval '23 hours' where payload ->> 'name' = 'recent';
            insert into outbox.receipts select id, 'x', now() from outbox.messages;
            """, Ct);

        using var job = new OutboxCleanupJob(host.Get<IServiceScopeFactory>(), host.Get<ILeaseManager>(), TimeProvider.System);
        await job.StartAsync(Ct);
        while (await host.QueryAsync<long>("select count(*) from outbox.receipts", Ct) > 3)
        {
            await Task.Delay(20, Ct);
        }

        await job.StopAsync(Ct);
        Assert.Equal(
            "parked recent waiting",
            await host.QueryAsync<string>(
                "select string_agg(payload ->> 'name', ' ' order by payload ->> 'name') from outbox.messages", Ct));
    }

    private Task<TestHost> CreateHostAsync() => TestHost.CreateAsync(postgres, services =>
    {
        services.AddSingleton(_journal);
        services.AddIntegrationEventConsumer<OrderPlacedEvent, FirstConsumer>();
        services.AddIntegrationEventConsumer<OrderPlacedEvent, SecondConsumer>();
    }, Ct);

    private TestDispatcher CreateDispatcher(TestHost host, TimeProvider? time = null) => new(
        host.Get<NpgsqlDataSource>(),
        host.Get<IServiceScopeFactory>(),
        host.Services.GetServices<OutboxConsumerRegistration>(),
        time ?? _time);

    private static async Task<int> DrainAsync(TestDispatcher dispatcher)
    {
        var total = 0;
        while (await dispatcher.RunBatchAsync(Ct) is > 0 and var handled)
        {
            total += handled;
        }

        return total;
    }

    private static async Task<Guid> AppendNoticeAsync(TestHost host, DateTimeOffset at)
    {
        var project = new KeyedRef(Guid.CreateVersion7(), "billing");
        var notice = new ChangeNotice(
            Guid.CreateVersion7(at), at, project, project, project, "v1", ChangeKind.Published, new ActorRef(ActorKind.System, null, "Tuner"));

        await using var scope = host.CreateScope();
        await scope.Get<IUnitOfWork>().ExecuteAsync("append", _ =>
        {
            scope.Get<IOutbox>().Append(notice);
            return Task.FromResult(Result.Success());
        }, Ct);
        return notice.Id;
    }

    private sealed class Journal
    {
        public ConcurrentQueue<string> Entries { get; } = new();

        public int FailuresLeft { get; set; }
    }

    private sealed class FirstConsumer(Journal journal, InvoicesDbContext invoices) : IIntegrationEventConsumer<OrderPlacedEvent>
    {
        public async Task ConsumeAsync(OrderPlacedEvent integrationEvent, CancellationToken ct)
        {
            invoices.Invoices.Add(new Invoice(Guid.CreateVersion7(), integrationEvent.Name));
            await invoices.SaveChangesAsync(ct);
            if (journal.FailuresLeft > 0)
            {
                journal.FailuresLeft--;
                throw new InvalidOperationException("Fails on purpose.");
            }

            journal.Entries.Enqueue($"first {integrationEvent.Name}");
        }
    }

    private sealed class SecondConsumer(Journal journal) : IIntegrationEventConsumer<OrderPlacedEvent>
    {
        public Task ConsumeAsync(OrderPlacedEvent integrationEvent, CancellationToken ct)
        {
            journal.Entries.Enqueue($"second {integrationEvent.Name}");
            return Task.CompletedTask;
        }
    }

    private sealed class TestDispatcher(
        NpgsqlDataSource dataSource,
        IServiceScopeFactory scopes,
        IEnumerable<OutboxConsumerRegistration> registrations,
        TimeProvider time)
        : OutboxDispatcher(dataSource, scopes, registrations, time, NullLogger<OutboxDispatcher>.Instance)
    {
        public Task<int> RunBatchAsync(CancellationToken ct) => DispatchBatchAsync(ct);
    }
}
