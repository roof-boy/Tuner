using Tuner.Application.Common.Contracts;
using Tuner.IntegrationTests.Support;

namespace Tuner.IntegrationTests;

public class LeaseTests(PostgresServer postgres)
{
    private static readonly TimeSpan Long = TimeSpan.FromMinutes(1);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task OnlyOneOfManyWorkersGetsTheLease()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        var leases = host.Get<ILeaseManager>();

        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => leases.TryAcquireAsync("job", Long, Ct)));

        var held = Assert.Single(results, lease => lease is not null);
        await held!.DisposeAsync();
    }

    [Fact]
    public async Task AReleasedLeaseIsFreeAtOnce()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        var leases = host.Get<ILeaseManager>();

        await using (var first = await leases.TryAcquireAsync("job", Long, Ct))
        {
            Assert.NotNull(first);
            await using var other = await leases.TryAcquireAsync("another job", Long, Ct);
            Assert.NotNull(other);
        }

        await using var second = await leases.TryAcquireAsync("job", Long, Ct);
        Assert.NotNull(second);
    }

    [Fact]
    public async Task AHeldLeaseRenewsItself()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        var leases = host.Get<ILeaseManager>();
        var duration = TimeSpan.FromSeconds(3);

        await using var held = await leases.TryAcquireAsync("job", duration, Ct);
        await Task.Delay(duration * 1.5, Ct);

        Assert.False(held!.Lost.IsCancellationRequested);
        Assert.Null(await leases.TryAcquireAsync("job", duration, Ct));
    }

    [Fact]
    public async Task ALeaseThatRanOutCanBeTakenAndTheOldHolderHearsOfIt()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        var leases = host.Get<ILeaseManager>();
        await using var old = await leases.TryAcquireAsync("job", TimeSpan.FromSeconds(3), Ct);
        var lost = new TaskCompletionSource();
        await using var registration = old!.Lost.Register(lost.SetResult);

        // As if this worker had been frozen for longer than its lease.
        await host.ExecuteAsync("update outbox.leases set expires_at = now()", Ct);
        await using var taken = await leases.TryAcquireAsync("job", Long, Ct);

        Assert.NotNull(taken);
        await lost.Task.WaitAsync(TimeSpan.FromSeconds(20), Ct);

        // The old holder must not release what now belongs to someone else.
        await old.DisposeAsync();
        Assert.Null(await leases.TryAcquireAsync("job", Long, Ct));
    }
}
