# Tokens domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. ApiToken (Core)

| Member | Rules |
| --- | --- |
| `Name`, `Prefix`, `Hash` | Prefix is unique |
| `Permissions` | any of `Read`, `Write`, `ReadSecrets`, at least one |
| `Grants` | at least one |
| `ExpiresAt`, `RevokedAt`, `RotatedFrom` | |
| `IsActive(now)` | not revoked and not expired |
| `Rotate(overlap, now)` | returns the new token; the old one expires at now plus overlap |
| `Revoke(now)` | cannot be undone |

- `ReadSecrets` should need `Read`.
- Only an active token can rotate, and only once.
- Rotation should never make the old token live longer than it already would.

# 2. Grant (Core)

- Project (or all), environment (or all in it), block key (or all in it).
- "All projects" means all environments and blocks too.
- `Covers(projectId, environmentId, blockKey)`.
- Blocks are matched by key, so a grant for all environments covers that block in each one.

# 3. ITokenRepository

`GetAsync`, `FindByPrefixAsync`, `ListByProjectAsync`, `ListInstanceWideAsync`, `Add`, `SaveUsageAsync`

# 4. Tables

`tokens.api_tokens`, `tokens.grants`, `tokens.usage` (last used per token), `tokens.instances_seen`

# 5. Tests

- `Covers` for every combination of all and specific

