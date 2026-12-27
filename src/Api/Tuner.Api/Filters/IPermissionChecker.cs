using Tuner.Application.Common.Contracts;

namespace Tuner.Api.Filters
{
    /// <summary>
    /// Stands in for <c>IAccessControl.HasPermissionAsync</c> of the Identity module, which comes in M1.
    /// Then <see cref="PermissionFilter"/> can call that one, and this file can go.
    /// </summary>
    internal interface IPermissionChecker
    {
        Task<bool> HasPermissionAsync(Guid userId, Guid? projectId, Permission permission, CancellationToken ct);
    }

    /// <summary>There are no roles yet, so nobody may do anything.</summary>
    internal sealed class DenyAllPermissionChecker : IPermissionChecker
    {
        public Task<bool> HasPermissionAsync(Guid userId, Guid? projectId, Permission permission, CancellationToken ct) =>
            Task.FromResult(false);
    }
}
