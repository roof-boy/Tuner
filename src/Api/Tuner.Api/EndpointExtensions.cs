using Tuner.Api.Filters;
using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.Api
{
    public static class EndpointExtensions
    {
        /// <summary>Checks the permission in the project of the route's <c>projectId</c>.</summary>
        public static RouteHandlerBuilder RequirePermission(this RouteHandlerBuilder builder, Permission permission) =>
            builder
                .AddEndpointFilter(new PermissionFilter(permission))
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden);

        public static IResult ToHttpResult(this Result result) =>
            result.IsSuccess ? TypedResults.NoContent() : ToProblem(result.Error!);

        public static IResult ToHttpResult<T>(this Result<T> result) =>
            result.IsSuccess ? TypedResults.Ok(result.Value) : ToProblem(result.Error!);

        internal static IResult ToProblem(Error error)
        {
            var extensions = new Dictionary<string, object?> { ["code"] = error.Code };
            if (error.Kind == ErrorKind.ValidationFailed)
            {
                extensions["errors"] = error.FieldErrors ?? [];
            }

            return TypedResults.Problem(error.Message, statusCode: GetStatus(error.Kind), extensions: extensions);
        }

        private static int GetStatus(ErrorKind kind) => kind switch
        {
            ErrorKind.ValidationFailed => StatusCodes.Status400BadRequest,
            ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            ErrorKind.Unavailable => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
