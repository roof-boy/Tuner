var builder = DistributedApplication.CreateBuilder(args);

// For development only. It is public, so it must never protect real secrets.
var developmentMasterKey = Convert.ToBase64String("tuner-development-master-key-32b"u8);

var database = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("tuner");

var valkey = builder.AddValkey("valkey");

builder.AddDotnetProject("api", "../../Api/Tuner.Api/Tuner.Api.csproj")
    .WithReference(database)
    .WithReference(valkey)
    .WithEnvironment("TUNER_MASTER_KEY", developmentMasterKey)
    .WithHttpHealthCheck("/health/ready")
    .WaitFor(database)
    .WaitFor(valkey);

builder.Build().Run();
