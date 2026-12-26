# Tokens types

# 1. Enums

| Enum | Values |
| --- | --- |
| `TokenPermissions` | `None = 0`, `Read = 1`, `Write = 2`, `ReadSecrets = 4` |

# 2. Requests

| Record | Properties |
| --- | --- |
| `CreateTokenRequest` | `Guid? ProjectId`, `string Name`, `TokenPermissions Permissions`, `IReadOnlyList<GrantDto> Grants`, `DateTimeOffset? ExpiresAt` |
| `RotateTokenRequest` | `Guid? ProjectId`, `Guid TokenId`, `TimeSpan? Overlap` |
| `RevokeTokenRequest` | `Guid? ProjectId`, `Guid TokenId` |

# 3. Results

| Record | Properties |
| --- | --- |
| `GrantDto` | `Guid? ProjectId`, `Guid? EnvironmentId`, `string? BlockKey` |
| `IssuedTokenDto` | `string TokenText`, `TokenDto Token` |
| `TokenDto` | `Guid Id`, `Guid? ProjectId`, `string Name`, `string Prefix`, `TokenPermissions Permissions`, `IReadOnlyList<GrantDto> Grants`, `DateTimeOffset CreatedAt`, `DateTimeOffset? ExpiresAt`, `DateTimeOffset? RevokedAt`, `DateTimeOffset? LastUsedAt`, `int InstancesSeen` |

# 4. TokenPrincipal

`public sealed record`

Properties: `Guid TokenId`, `string Name`, `TokenPermissions Permissions`, `IReadOnlyList<GrantDto> Grants`, `DateTimeOffset? ExpiresAt`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Has` | `TokenPermissions permission` | `bool` |
| `Covers` | `Guid projectId`, `Guid environmentId`, `string blockKey` | `bool` |
| `CoversAnyIn` | `Guid projectId`, `Guid environmentId` | `bool` |

# 5. Integration events

| Record | Properties |
| --- | --- |
| `TokenCreatedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid TokenId` |
| `TokenRotatedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid OldTokenId`, `Guid NewTokenId` |
| `TokenRevokedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid TokenId` |
