using Npgsql;
using Tuner.Infrastructure.Persistence;
using Tuner.IntegrationTests.Support;

namespace Tuner.IntegrationTests;

public class MigrationTests(PostgresServer postgres)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ServersThatStartTogetherMigrateOnce()
    {
        var database = await postgres.CreateDatabaseAsync(Ct);
        await using var left = TestHost.Build(database);
        await using var right = TestHost.Build(database);
        await left.ExecuteAsync("create schema orders; create schema invoices", Ct);
        Assert.True(await left.Get<MigrationRunner>().HasPendingAsync(Ct));

        await Task.WhenAll(left.Get<MigrationRunner>().RunAsync(Ct), right.Get<MigrationRunner>().RunAsync(Ct));

        Assert.False(await left.Get<MigrationRunner>().HasPendingAsync(Ct));
        Assert.Equal(1L, await left.QueryAsync<long>("select count(*) from outbox.__ef_migrations_history", Ct));
        Assert.Equal(0L, await left.QueryAsync<long>("select count(*) from pg_locks where locktype = 'advisory' "
            + "and database = (select oid from pg_database where datname = current_database())", Ct));
    }

    [Fact]
    public async Task AServerCanWorkAsAMemberOfTheAppRole()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        var login = $"server_{Guid.NewGuid():N}";
        await host.ExecuteAsync($"create role {login} login password 'secret' in role tuner_app", Ct);
        var connectionString = new NpgsqlConnectionStringBuilder(host.ConnectionString) { Username = login, Password = "secret" };

        await using var dataSource = NpgsqlDataSource.Create(connectionString);
        await using var allowed = dataSource.CreateCommand("select count(*) from outbox.messages");
        await using var refused = dataSource.CreateCommand("drop table outbox.messages");

        Assert.Equal(0L, await allowed.ExecuteScalarAsync(Ct));
        await Assert.ThrowsAsync<PostgresException>(() => refused.ExecuteNonQueryAsync(Ct));
    }

    [Fact]
    public async Task TheAppRoleCannotChangeTheAuditLog()
    {
        await using var host = await TestHost.CreateAsync(postgres, ct: Ct);
        await host.ExecuteAsync("create schema audit; create table audit.entries (id int)", Ct);

        await using var connection = new NpgsqlConnection(host.ConnectionString);
        await connection.OpenAsync(Ct);
        await DatabaseRoles.GrantAsync(connection, "audit", Ct);

        Assert.Equal(
            "true true false false",
            await host.QueryAsync<string>(
                "select string_agg(has_table_privilege('tuner_app', 'audit.entries', p)::text, ' ' order by n) "
                + "from unnest(array['select', 'insert', 'update', 'delete']) with ordinality as rights(p, n)", Ct));
    }
}
