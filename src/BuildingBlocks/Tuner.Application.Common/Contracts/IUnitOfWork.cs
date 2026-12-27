using Tuner.SharedKernel;

namespace Tuner.Application.Common.Contracts
{
    public interface IUnitOfWork
    {
        Task<Result<T>> ExecuteAsync<TRequest, T>(TRequest request, Func<CancellationToken, Task<Result<T>>> work, CancellationToken ct);

        Task<Result> ExecuteAsync<TRequest>(TRequest request, Func<CancellationToken, Task<Result>> work, CancellationToken ct);
    }
}
