# SchemaMigrationTarget

Implements [`ISchemaMigrationTarget`](../06-schemas/schema-service.md).

Calls: `IConfigBlockRepository`, `IVersionPinSource`, `ISecretService`, `ValueChecker`, `IAuditWriter`

# 1. PreviewAsync

- Should run the same code as `ApplyAsync` without saving, so a preview can't be wrong.
- Should mask secrets in the result.

# 2. ApplyAsync

- Should refuse with `Conflict` when a running shadow covers any affected block. Name the blocks.
- Should apply the field migrations to each block's live values.
- Should validate the result, with parent and child merged.
- Should create a new version for **every** block with this schema, even if its values are the same. A new default changes what clients get.
- Source is `SchemaMigration`, and the notice kind is `migrated`.
- Older versions stay as they were. Undo and restore validate them when used.

# 3. Tests

- Rename, convert, apply default and drop, each on a parent and a child
- One invalid block stops the whole change

