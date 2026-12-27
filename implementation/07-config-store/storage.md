# ConfigStore storage

Exact signatures: [ports-signatures](ports-signatures.md).

# 1. IConfigBlockRepository

| Method | Does |
| --- | --- |
| `GetAsync` | block with live version and redo stack |
| `FindAsync` | by environment and key |
| `GetVersionAsync` | one version, only if it belongs to the block |
| `ListAsync` | blocks in an environment, straight to DTO |
| `ListBySchemaAsync` | all blocks that use a schema |
| `GetHistoryAsync` | page of versions, newest first, without values |
| `GetIndexAsync` | small rows for the environment index |
| `Add`, `AddVersion` | |
| `DeleteVersionsAsync` | for retention |

# 2. Tables

| Table | Notes |
| --- | --- |
| `config.blocks` | unique (environment_id, key) |
| `config.block_versions` | unique (block_id, seq); values jsonb |
| `config.block_pointers` | live version, redo stack; concurrency token here |

- The database should refuse `UPDATE` on `block_versions` by trigger, except for clearing `parent_version_id` during clean-up.

# 3. How secret fields are stored

- As `{ "$secret": "<secret id>" }`. Applies to stored and external secrets alike.
- A normal value may never contain a `$secret` key. Refuse with `ValidationFailed`.

# 4. BlockEventMapper

- An `IDomainEventHandler<T>` that turns each domain event into a [`ChangeNotice`](../00-foundations/application-common.md) and appends it to the outbox.
- Should add one more notice for each child environment that inherits any changed field.

