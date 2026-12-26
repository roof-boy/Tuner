# ISchemaService

# 1. Register ISchemaService

| Method | Takes | Returns |
| --- | --- | --- |
| `CreateAsync` | project id, name, definition | `SchemaDto` |
| `PreviewAsync` *(read)* | schema id, definition, migrations | effect per environment |
| `PublishVersionAsync` | schema id, base version, definition, migrations | `SchemaDto` |
| `ListAsync` *(read)* | project id | names and current versions |
| `GetAsync` *(read)* | schema id, optional version | `SchemaDto` |

# 2. Implement ISchemaService

Calls: `ISchemaRepository`, `DefinitionChecker`, `ISchemaMigrationTarget`, `IAuditWriter`

## 2.1 CreateAsync

- Should run `DefinitionChecker` and return its errors.

## 2.2 PreviewAsync

- Should call `ISchemaMigrationTarget.PreviewAsync`. Changes nothing.
- Should list, per environment and block: values changed, values dropped, and blocks that would become invalid.

## 2.3 PublishVersionAsync

- Should refuse with `Conflict` when the base version isn't the current one.
- Should call `ISchemaMigrationTarget.ApplyAsync` in the same operation.
- If one block can't be migrated, nothing changes anywhere.
- Doesn't go through Approvals ([B3](../decisions.md)).

## 2.4 ListAsync

- Plain list.

## 2.5 GetAsync

- Current version when none is given.

# 3. Register ISchemaMigrationTarget (port)

| Method | Takes | Returns |
| --- | --- | --- |
| `PreviewAsync` *(read)* | schema id, new definition, migrations | effect per block |
| `ApplyAsync` | the same | number of blocks changed |

- Implemented in [ConfigStore](../07-config-store/schema-migration-target.md).

