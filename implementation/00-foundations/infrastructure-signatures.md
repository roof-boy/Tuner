# Infrastructure and host signatures

# 1. ModuleDbContext

`public abstract class`, `DbContext`

| Property | Type |
| --- | --- |
| `Schema` | `string` |

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor (protected) | `DbContextOptions options`, `string schema` | |

# 2. PersistenceRegistration

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `AddModuleDbContext<TContext> where TContext : ModuleDbContext` *(static)* | `this IServiceCollection services`, `string schema`, `int migrationOrder` | `IServiceCollection` |

# 3. MigrationRunner

`public class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `RunAsync` | `CancellationToken ct` | `Task` |
| `HasPendingAsync` | `CancellationToken ct` | `Task<bool>` |

# 4. IDbSession

`public interface`

| Property | Type |
| --- | --- |
| `IsActive` | `bool` |
| `Connection` | `DbConnection?` |
| `Transaction` | `DbTransaction?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Enlist` | `ModuleDbContext context` | `void` |

# 5. OutboxDispatcher

`public class`, `BackgroundService`

| Method | Parameters | Returns |
| --- | --- | --- |
| `DispatchBatchAsync` *(protected)* | `CancellationToken ct` | `Task<int>` |

# 6. PeriodicJob

`public abstract class`, `BackgroundService`

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor (protected) | `IServiceScopeFactory scopes`, `ILeaseManager leases`, `TimeProvider time`, `string name`, `TimeSpan interval` | |
| `RunOnceAsync` *(protected)* | `IServiceProvider services`, `CancellationToken ct` | `Task` |

# 7. GuardedHttpHandler

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `OutboundAddressPolicy policy` | `SocketsHttpHandler` |

# 8. OutboundAddressPolicy

`public class`

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor | `IReadOnlyList<IPNetwork> allowedPrivateRanges` | |
| `IsAllowed` | `IPAddress address` | `bool` |

# 9. EndpointExtensions

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `RequirePermission` *(static)* | `this RouteHandlerBuilder builder`, `Permission permission` | `RouteHandlerBuilder` |
| `ToHttpResult` *(static)* | `this Result result` | `IResult` |
| `ToHttpResult<T>` *(static)* | `this Result<T> result` | `IResult` |
