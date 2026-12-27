# .NET configuration signatures

# 1. TunerExtensions

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `AddTuner` *(static)* | `this IConfigurationBuilder builder`, `Action<TunerConfigurationOptions> configure` | `IConfigurationBuilder` |
| `AddTunerClient` *(static)* | `this IServiceCollection services`, `Action<TunerClientOptions> configure` | `IServiceCollection` |

# 2. TunerConfigurationOptions

`public class`, `TunerClientOptions`

| Property | Type |
| --- | --- |
| `Optional` | `bool`, settable |

# 3. TunerConfigurationSource

`public class`, `IConfigurationSource`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Build` | `IConfigurationBuilder builder` | `IConfigurationProvider` |

# 4. TunerConfigurationProvider

`public class`, `ConfigurationProvider`, `IDisposable`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Load` | none | `void` |
| `Dispose` | none | `void` |

# 5. KeyFlattener

`internal static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Flatten` *(static)* | `string blockName`, `JsonElement values` | `IEnumerable<KeyValuePair<string, string?>>` |
