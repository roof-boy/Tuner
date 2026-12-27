using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tuner.Application.Common.Contracts;
using Tuner.Infrastructure;
using Tuner.Infrastructure.Persistence;
using Tuner.SharedKernel;

namespace Tuner.IntegrationTests.Support;

/// <summary>The shared infrastructure and the two test modules, on a database of its own and without a web server.</summary>
internal sealed class TestHost : IAsyncDisposable
{
    private readonly ServiceProvider _services;

    private TestHost(ServiceProvider services, string connectionString)
    {
        _services = services;
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public IServiceProvider Services => _services;

    public static async Task<TestHost> CreateAsync(
        PostgresServer postgres, Action<IServiceCollection>? configure = null, CancellationToken ct = default)
    {
        var host = Build(await postgres.CreateDatabaseAsync(ct), configure);

        // The test modules have no migrations, only a model. A real module's first migration makes its schema.
        await host.ExecuteAsync("create schema orders; create schema invoices", ct);
        await host.Get<MigrationRunner>().RunAsync(ct);
        await using var scope = host._services.CreateAsyncScope();
        foreach (DbContext context in new DbContext[]
        {
            scope.ServiceProvider.GetRequiredService<OrdersDbContext>(),
            scope.ServiceProvider.GetRequiredService<InvoicesDbContext>()
        })
        {
            await context.Database.ExecuteSqlRawAsync(context.Database.GenerateCreateScript(), ct);
        }

        return host;
    }

    /// <summary>Doesn't touch the database.</summary>
    public static TestHost Build(string connectionString, Action<IServiceCollection>? configure = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("ConnectionStrings:tuner", connectionString)])
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddTunerInfrastructure(configuration);
        services.AddModuleDbContext<OrdersDbContext>("orders", 1);
        services.AddModuleDbContext<InvoicesDbContext>("invoices", 2);
        services.AddScoped<IDomainEventHandler<OrderPlaced>, OrderEventMapper>();
        services.AddSingleton<FluentValidation.IValidator<PlaceOrder>, PlaceOrderValidator>();
        configure?.Invoke(services);

        return new TestHost(services.BuildServiceProvider(validateScopes: true), connectionString);
    }

    public T Get<T>() where T : notnull => _services.GetRequiredService<T>();

    public AsyncServiceScope CreateScope() => _services.CreateAsyncScope();

    public async Task<Result> PlaceOrderAsync(string name, CancellationToken ct)
    {
        await using var scope = CreateScope();
        return await scope.PlaceOrderAsync(name, ct);
    }

    public async Task<T> QueryAsync<T>(string sql, CancellationToken ct)
    {
        await using var command = Get<NpgsqlDataSource>().CreateCommand(sql);
        return (T)(await command.ExecuteScalarAsync(ct))!;
    }

    public async Task ExecuteAsync(string sql, CancellationToken ct)
    {
        await using var command = Get<NpgsqlDataSource>().CreateCommand(sql);
        await command.ExecuteNonQueryAsync(ct);
    }

    public ValueTask DisposeAsync() => _services.DisposeAsync();
}

internal static class TestScopeExtensions
{
    public static T Get<T>(this AsyncServiceScope scope) where T : notnull => scope.ServiceProvider.GetRequiredService<T>();

    public static Task<Result> PlaceOrderAsync(this AsyncServiceScope scope, string name, CancellationToken ct) =>
        scope.Get<IUnitOfWork>().ExecuteAsync(new PlaceOrder(name), _ =>
        {
            scope.Get<OrdersDbContext>().Orders.Add(new Order(Guid.CreateVersion7(), name, DateTimeOffset.UtcNow));
            return Task.FromResult(Result.Success());
        }, ct);
}
