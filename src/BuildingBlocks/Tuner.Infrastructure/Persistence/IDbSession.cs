using System.Data.Common;

namespace Tuner.Infrastructure.Persistence
{
    /// <summary>The connection and transaction that all modules share while an operation runs.</summary>
    public interface IDbSession
    {
        bool IsActive { get; }
        DbConnection? Connection { get; }
        DbTransaction? Transaction { get; }

        /// <summary>Puts the context in the running operation, or in the next one that starts in this scope.</summary>
        void Enlist(ModuleDbContext context);
    }
}
