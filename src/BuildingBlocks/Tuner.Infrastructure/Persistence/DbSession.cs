using System.Data.Common;
using System.Runtime.ExceptionServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Npgsql;
using Tuner.SharedKernel;

namespace Tuner.Infrastructure.Persistence
{
    internal sealed class DbSession(NpgsqlDataSource dataSource) : IDbSession
    {
        private readonly List<ModuleDbContext> _contexts = [];
        private NpgsqlConnection? _connection;
        private NpgsqlTransaction? _transaction;
        private bool _committed;

        public bool IsActive => _transaction is not null;

        public DbConnection? Connection => _connection;

        public DbTransaction? Transaction => _transaction;

        /// <summary>A copy, because an event handler can bring in another context while the unit of work loops over them.</summary>
        public IReadOnlyList<ModuleDbContext> Contexts => [.. _contexts];

        /// <summary>The first failed result of an inner call.</summary>
        public Error? InnerError { get; private set; }

        /// <summary>The first exception of an inner call.</summary>
        public ExceptionDispatchInfo? InnerException { get; private set; }

        public void Enlist(ModuleDbContext context)
        {
            if (_contexts.Contains(context))
            {
                return;
            }

            _contexts.Add(context);
            if (IsActive)
            {
                Attach(context);
            }
        }

        public void MarkFailed(Error error)
        {
            if (InnerException is null)
            {
                InnerError ??= error;
            }
        }

        public void MarkFailed(Exception exception)
        {
            if (InnerError is null)
            {
                InnerException ??= ExceptionDispatchInfo.Capture(exception);
            }
        }

        public async Task BeginAsync(CancellationToken ct)
        {
            InnerError = null;
            InnerException = null;
            _committed = false;
            _connection = await dataSource.OpenConnectionAsync(ct);
            _transaction = await _connection.BeginTransactionAsync(ct);

            foreach (var context in _contexts)
            {
                Attach(context);
            }
        }

        public async Task CommitAsync(CancellationToken ct)
        {
            await _transaction!.CommitAsync(ct);
            _committed = true;
        }

        /// <summary>Rolls back unless the operation was committed, and gives every context its own connection back.</summary>
        public async Task EndAsync()
        {
            try
            {
                foreach (var context in _contexts)
                {
                    Detach(context);
                    if (!_committed)
                    {
                        // Otherwise the next operation in this scope would save what was just rolled back.
                        context.ChangeTracker.Clear();
                    }
                }
            }
            finally
            {
                var transaction = _transaction;
                var connection = _connection;
                _transaction = null;
                _connection = null;

                if (transaction is not null)
                {
                    await transaction.DisposeAsync();
                }

                if (connection is not null)
                {
                    await connection.DisposeAsync();
                }
            }
        }

        private void Attach(ModuleDbContext context)
        {
            context.Database.SetDbConnection(_connection, contextOwnsConnection: false);
            context.Database.UseTransaction(_transaction);
        }

        private void Detach(ModuleDbContext context)
        {
            if (!ReferenceEquals(context.Database.GetDbConnection(), _connection))
            {
                return;
            }

            context.Database.UseTransaction(null);
            context.Database.SetDbConnection(dataSource.CreateConnection(), contextOwnsConnection: true);
        }
    }
}
