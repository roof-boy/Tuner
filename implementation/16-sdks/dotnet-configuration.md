# Tuner.Extensions.Configuration (.NET)

Exact signatures: [dotnet-configuration-signatures](dotnet-configuration-signatures.md).

# 1. AddTuner

Extension on `IConfigurationBuilder`. Takes an action for `TunerConfigurationOptions` (all client options plus `Optional`).

# 2. TunerConfigurationSource

- `Build` returns the provider.

# 3. TunerConfigurationProvider

| Method | Does |
| --- | --- |
| `Load` | starts the client and waits for the first values |
| `Dispose` | stops the client |

- `Load` is synchronous in .NET. Should start the client on the thread pool and wait at most 15 seconds, to avoid deadlocks.
- On `Changed`, should rebuild the data and call `OnReload`. `IOptionsMonitor<T>` then updates by itself.

# 4. KeyFlattener

- Block `Payments`, field `Timeout` becomes `Payments:Timeout`. Lists become `:0`, `:1`.
- Should use the block name as the consumer wrote it in `Blocks`.
- A field that is gone should disappear from the data.
- A redacted secret should be left out, not set to `***`. Otherwise a service would use `***` as a password.

# 5. AddTunerClient

- Extension on `IServiceCollection`, for those who want `TunerClient` itself.

# 6. Tests

- Binding of every field type to an options class
- `IOptionsMonitor<T>.OnChange` fires once per change

