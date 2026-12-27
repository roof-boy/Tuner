using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.Api.Filters
{
    internal sealed class PermissionFilter(Permission permission) : IEndpointFilter
    {
        private static readonly Error NotSignedIn = new(ErrorKind.Unauthorized, "auth.not_signed_in", "Sign in first.");
        private static readonly Error NotAllowed = new(ErrorKind.Forbidden, "auth.forbidden", "You don't have the permission for this.");
        private static readonly Error NoProject = new(ErrorKind.NotFound, "projects.not_found", "Project not found.");

        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var http = context.HttpContext;
            var actor = http.RequestServices.GetRequiredService<IActorContext>();
            if (actor is not { Kind: ActorKind.User, Id: { } userId })
            {
                return EndpointExtensions.ToProblem(NotSignedIn);
            }

            Guid? projectId = null;
            if (permission != Permission.InstanceAdmin)
            {
                if (!http.Request.RouteValues.TryGetValue("projectId", out var value))
                {
                    throw new InvalidOperationException($"RequirePermission({permission}) needs {{projectId}} in the route.");
                }

                if (!Guid.TryParse(value?.ToString(), out var parsed))
                {
                    return EndpointExtensions.ToProblem(NoProject);
                }

                projectId = parsed;
            }

            var permissions = http.RequestServices.GetRequiredService<IPermissionChecker>();
            return await permissions.HasPermissionAsync(userId, projectId, permission, http.RequestAborted)
                ? await next(context)
                : EndpointExtensions.ToProblem(NotAllowed);
        }
    }
}
