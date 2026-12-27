using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Tuner.Api;
using Tuner.Api.Filters;
using Tuner.Api.Security;
using Tuner.Application.Common.Contracts;
using Tuner.SharedKernel;

namespace Tuner.IntegrationTests;

public class EndpointTests
{
    private static readonly Guid UserId = Guid.CreateVersion7();
    private static readonly Guid ProjectId = Guid.CreateVersion7();

    [Theory]
    [InlineData(ErrorKind.ValidationFailed, 400)]
    [InlineData(ErrorKind.Unauthorized, 401)]
    [InlineData(ErrorKind.Forbidden, 403)]
    [InlineData(ErrorKind.NotFound, 404)]
    [InlineData(ErrorKind.Conflict, 409)]
    [InlineData(ErrorKind.Unavailable, 503)]
    public async Task EveryErrorKindHasItsStatus(ErrorKind kind, int status)
    {
        var (context, body) = await RunAsync(Result.Failure<int>(new Error(kind, "test.code", "Message.")).ToHttpResult());

        Assert.Equal(status, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);
        Assert.Equal("test.code", body.GetProperty("code").GetString());
        Assert.Equal("Message.", body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task AValidationErrorListsItsFields()
    {
        Result result = new Error(ErrorKind.ValidationFailed, "validation.failed", "Message.", [new FieldError("name", "NotEmpty", "Empty.")]);

        var (_, body) = await RunAsync(result.ToHttpResult());

        Assert.Equal("name", body.GetProperty("errors")[0].GetProperty("path").GetString());
    }

    [Fact]
    public async Task SuccessIsOkOrNoContent()
    {
        var (withValue, body) = await RunAsync(Result.Success(42).ToHttpResult());
        Assert.Equal(200, withValue.Response.StatusCode);
        Assert.Equal(42, body.GetInt32());

        var context = CreateContext();
        await Result.Success().ToHttpResult().ExecuteAsync(context);
        Assert.Equal(204, context.Response.StatusCode);
    }

    [Theory]
    [InlineData(false, true, 401)]
    [InlineData(true, false, 403)]
    [InlineData(true, true, 200)]
    public async Task APermissionNeedsAUserWhoHasIt(bool signedIn, bool allowed, int status)
    {
        var context = CreateContext(signedIn, allowed);
        context.Request.RouteValues["projectId"] = ProjectId.ToString();

        Assert.Equal(status, await FilterAsync(context, Permission.EditValues));
    }

    [Fact]
    public async Task AnInstanceAdminNeedsNoProjectButOthersDo()
    {
        Assert.Equal(200, await FilterAsync(CreateContext(true, true), Permission.InstanceAdmin));

        await Assert.ThrowsAsync<InvalidOperationException>(() => FilterAsync(CreateContext(true, true), Permission.Admin));
    }

    [Fact]
    public void TheActorComesFromTheRequest()
    {
        var context = CreateContext(signedIn: true);
        context.Connection.RemoteIpAddress = IPAddress.Parse("::ffff:203.0.113.7");

        var actor = new HttpActorContext(context);

        Assert.Equal(new ActorRef(ActorKind.User, UserId, "Sam"), actor.ToRef());
        Assert.Equal(ChangeSource.Dashboard, actor.ChangeSource);
        Assert.Equal(IPAddress.Parse("203.0.113.7"), actor.SourceIp);
    }

    private static async Task<int> FilterAsync(HttpContext context, Permission permission)
    {
        var result = await new PermissionFilter(permission).InvokeAsync(
            new DefaultEndpointFilterInvocationContext(context), _ => ValueTask.FromResult<object?>(TypedResults.Ok()));
        await ((IResult)result!).ExecuteAsync(context);
        return context.Response.StatusCode;
    }

    private static async Task<(HttpContext Context, JsonElement Body)> RunAsync(IResult result)
    {
        var context = CreateContext();
        await result.ExecuteAsync(context);
        context.Response.Body.Position = 0;
        return (context, await JsonSerializer.DeserializeAsync<JsonElement>(
            context.Response.Body, cancellationToken: TestContext.Current.CancellationToken));
    }

    private static DefaultHttpContext CreateContext(bool signedIn = false, bool allowed = false)
    {
        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        if (signedIn)
        {
            context.User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, UserId.ToString()), new Claim(ClaimTypes.Name, "Sam")], AuthSchemes.Cookie));
        }

        context.RequestServices = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IActorContext>(new HttpActorContext(context))
            .AddSingleton<IPermissionChecker>(new FixedPermissionChecker(allowed))
            .BuildServiceProvider();
        return context;
    }

    private sealed class FixedPermissionChecker(bool allowed) : IPermissionChecker
    {
        public Task<bool> HasPermissionAsync(Guid userId, Guid? projectId, Permission permission, CancellationToken ct) =>
            Task.FromResult(allowed && userId == UserId && projectId == (permission == Permission.InstanceAdmin ? null : ProjectId));
    }
}
