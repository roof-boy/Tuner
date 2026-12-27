namespace Tuner.Application.Common.Contracts
{
    public interface ILeaseManager
    {
        /// <summary>Returns null when another worker holds the lease.</summary>
        Task<ILease?> TryAcquireAsync(string name, TimeSpan duration, CancellationToken ct);
    }
}
