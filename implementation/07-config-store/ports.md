# ConfigStore ports

Request and result types: [types](types.md).

ConfigStore needs facts from modules above it. It declares the questions, they answer.

# 1. Register IVersionPinSource

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetPinnedVersionIdsAsync` | `IReadOnlyCollection<Guid> blockIds`, `CancellationToken ct` | `Task<IReadOnlySet<Guid>>` |
| `GetShadowedBlockIdsAsync` | `IReadOnlyCollection<Guid> blockIds`, `CancellationToken ct` | `Task<IReadOnlySet<Guid>>` |

- Implemented by [Shadows](../10-shadows/version-pins.md) in M6.
- Used by retention and schema migration.

# 2. Register ISourcedFieldSource

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetSourcedFieldsAsync` | `Guid blockId`, `CancellationToken ct` | `Task<IReadOnlySet<string>>` |

- Implemented by [Sources](../08-sources/domain-and-storage.md) in M7.
- Used so a required field that comes from a source isn't reported as missing.

# 3. Until then

- Register versions that return empty lists.

