namespace Tuner.Application.Common.Contracts
{
    /// <summary>Renews itself while held. Disposing it releases it.</summary>
    public interface ILease : IAsyncDisposable
    {
        string Name { get; }

        /// <summary>Cancelled when the lease could not be renewed, so another worker may take over.</summary>
        CancellationToken Lost { get; }
    }
}
