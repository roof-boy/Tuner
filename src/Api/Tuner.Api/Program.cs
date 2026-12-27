using Scalar.AspNetCore;
using Tuner.Api;
using Tuner.Api.Endpoints;
using Tuner.Api.Security;
using Tuner.Infrastructure;
using Tuner.Infrastructure.Hosting;
using Tuner.Infrastructure.Persistence;
using Tuner.ServiceDefaults;

// "tuner migrate" applies the migrations and stops, for operators who want that as a separate step.
var migrateOnly = args is ["migrate", ..];

var builder = WebApplication.CreateBuilder(args);
var roles = builder.Configuration.GetTunerRoles();

builder.AddTunerDefaults();
builder.Services.AddTunerInfrastructure(builder.Configuration);

// Each module adds its Add…Application() and Add…Infrastructure(builder.Configuration) here, in the order of its row.

builder.Services.AddTunerSecurity(builder.Configuration);
builder.Services.AddTunerProblemDetails();
builder.Services.AddOpenApi("v1");

var app = builder.Build();

// Before the server listens and before any job starts.
await app.Services.GetRequiredService<MigrationRunner>().RunAsync(app.Lifetime.ApplicationStopping);
if (migrateOnly)
{
    return;
}

app.UseTunerSecurity();
app.MapTunerHealth();

if (roles.HasFlag(TunerRoles.Api))
{
    app.MapOpenApi("/openapi/{documentName}.json");
    app.MapScalarApiReference("/scalar", options => options.WithOpenApiRoutePattern("/openapi/{documentName}.json").DisableDefaultFonts());

    app.MapManagementApi();
    app.MapDeliveryApi();
    app.MapDashboard();
}

await app.RunAsync();
