# Schemas domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. Schema (Core)

| Member | Rules |
| --- | --- |
| `ProjectId`, `Name` | Name is unique in the project |
| `Versions`, `Current` | Versions count up from 1 and never change |
| `PublishVersion(definition, migrations)` | raises `SchemaVersionPublished` |

- Every removed or retyped field should need a `FieldMigration`. Without one, refuse with `ValidationFailed`.

# 2. FieldMigration (Core)

| Kind | Effect on stored values |
| --- | --- |
| `Rename` | moves the value |
| `Convert` | changes type; needs a fallback for values that can't be converted |
| `ApplyDefault` | replaces the value with the new default |
| `Drop` | removes the value |

- Turning `secret` on is a `Convert`: stored plain text gets encrypted.
- Turning `secret` off should be refused. Remove the field and add a new one.

# 3. ISchemaRepository

`GetAsync`, `GetVersionAsync`, `ListAsync`, `Add`

# 4. Tables

`schemas.schemas`, `schemas.schema_versions` (definition and migrations as jsonb)

- Schema versions never change, so `GetVersionAsync` results can be cached for good.

