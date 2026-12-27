# Tokens internals

# 1. ApiToken

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid?` |
| `Name` | `string` |
| `Prefix` | `string` |
| `Hash` | `byte[]` |
| `Permissions` | `TokenPermissions` |
| `Grants` | `IReadOnlyList<Grant>` |
| `CreatedAt` | `DateTimeOffset` |
| `ExpiresAt` | `DateTimeOffset?` |
| `RevokedAt` | `DateTimeOffset?` |
| `RotatedFrom` | `Guid?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid? projectId`, `string name`, `string prefix`, `byte[] hash`, `TokenPermissions permissions`, `IReadOnlyList<Grant> grants`, `DateTimeOffset? expiresAt`, `DateTimeOffset now` | `Result<ApiToken>` |
| `IsActive` | `DateTimeOffset now` | `bool` |
| `Rotate` | `string newPrefix`, `byte[] newHash`, `TimeSpan overlap`, `DateTimeOffset now` | `Result<ApiToken>` |
| `Revoke` | `DateTimeOffset now` | `Result` |

# 2. Grant

`internal sealed record`

Properties: `Guid? ProjectId`, `Guid? EnvironmentId`, `string? BlockKey`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Covers` | `Guid projectId`, `Guid environmentId`, `string blockKey` | `bool` |

# 3. ITokenRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid tokenId`, `CancellationToken ct` | `Task<ApiToken?>` |
| `FindByPrefixAsync` | `string prefix`, `CancellationToken ct` | `Task<ApiToken?>` |
| `ListByProjectAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<TokenDto>>` |
| `ListInstanceWideAsync` | `CancellationToken ct` | `Task<IReadOnlyList<TokenDto>>` |
| `Add` | `ApiToken token` | `void` |
| `SaveUsageAsync` | `IReadOnlyCollection<TokenUsage> usage`, `CancellationToken ct` | `Task` |

# 4. Records

| Record | Properties |
| --- | --- |
| `TokenUsage` | `Guid TokenId`, `DateTimeOffset LastUsedAt`, `IReadOnlyCollection<string> InstanceIds` |

# 5. TokenRevocationConsumer

`internal class`, `IIntegrationEventConsumer<TokenRevokedEvent>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `TokenRevokedEvent integrationEvent`, `CancellationToken ct` | `Task` |
