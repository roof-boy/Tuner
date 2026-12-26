# Identity internals

# 1. ProjectRoleAssignment

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `UserId` | `Guid` |
| `ProjectId` | `Guid` |
| `Role` | `ProjectRole` |
| `Origin` | `RoleOrigin` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid userId`, `Guid projectId`, `ProjectRole role`, `RoleOrigin origin`, `DateTimeOffset now` | `ProjectRoleAssignment` |
| `Change` | `ProjectRole role`, `RoleOrigin origin`, `DateTimeOffset now` | `void` |

# 2. RevealGrant

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `Role` | `ProjectRole` |

# 3. IdentityProvider

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `Name` | `string` |
| `Authority` | `Uri` |
| `ClientId` | `string` |
| `ClientSecretId` | `Guid` |
| `GroupClaim` | `string` |
| `Scopes` | `IReadOnlyList<string>` |
| `Enabled` | `bool` |
| `Mappings` | `IReadOnlyList<GroupMapping>` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Update` | `string name`, `Uri authority`, `string clientId`, `Guid clientSecretId`, `IReadOnlyList<string> scopes`, `string groupClaim`, `bool enabled` | `void` |
| `SetMappings` | `IReadOnlyList<GroupMapping> mappings` | `void` |
| `RolesFor` | `IReadOnlyCollection<string> groups` | `IReadOnlyDictionary<Guid, ProjectRole>` |

# 4. OneTimeLink

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `UserId` | `Guid` |
| `Purpose` | `LinkPurpose` |
| `TokenHash` | `byte[]` |
| `ExpiresAt` | `DateTimeOffset` |
| `UsedAt` | `DateTimeOffset?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid userId`, `LinkPurpose purpose`, `byte[] tokenHash`, `DateTimeOffset now` | `OneTimeLink` |
| `Use` | `DateTimeOffset now` | `Result` |

# 5. Records

| Record | Properties |
| --- | --- |
| `GroupMapping` | `string Group`, `Guid ProjectId`, `ProjectRole Role` |

# 6. IdentityProviderChangeConsumer

`internal class`, `IIntegrationEventConsumer<IdentityProvidersChangedEvent>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `IdentityProvidersChangedEvent integrationEvent`, `CancellationToken ct` | `Task` |
