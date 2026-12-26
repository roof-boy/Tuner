# ConfigStore ports

ConfigStore needs facts from modules above it. It declares the questions, they answer.

# 1. Register IVersionPinSource

| Method | Takes | Returns |
| --- | --- | --- |
| `GetPinnedVersionIdsAsync` | block ids | version ids that must be kept |
| `GetShadowedBlockIdsAsync` | block ids | blocks covered by a running shadow |

- Implemented by [Shadows](../10-shadows/version-pins.md) in M6.
- Used by retention and schema migration.

# 2. Register ISourcedFieldSource

| Method | Takes | Returns |
| --- | --- | --- |
| `GetSourcedFieldsAsync` | block id | field names filled by a dynamic source |

- Implemented by [Sources](../08-sources/domain-and-storage.md) in M7.
- Used so a required field that comes from a source isn't reported as missing.

# 3. Until then

- Register versions that return empty lists.

