# EnvironmentSeeder

Implements [`IEnvironmentSeeder`](../04-projects/environment-service.md) for environment copies.

Calls: `IConfigBlockRepository`, `ISecretService`, `IAuditWriter`

# 1. SeedAsync

- Runs inside the operation that creates the environment.
- Should copy each block with its live version only, as v1 of the new block. No history.
- Should copy secrets with `ISecretService.CopyAsync`, then put the new references in the values.
- Should skip blocks that have no live version.
- Should write one audit entry with the number of blocks, not one per block.
- Emits nothing. No client can be reading the new environment yet.

# 2. Dynamic blocks

- The block is copied, but its source definition isn't: Sources is a higher module.
- The dashboard should say which blocks still need a source.

# 3. Tests

- Changing a secret in the copy leaves the original alone
- A failure halfway leaves no environment behind

