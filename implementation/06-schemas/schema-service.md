# ISchemaService

Request and result types: [types](types.md).

# 1. Register ISchemaService

| Method | Parameters | Returns |
| --- | --- | --- |
| `CreateAsync` | `CreateSchemaRequest request`, `CancellationToken ct` | `Task<Result<SchemaDto>>` |
| `PreviewAsync` *(read)* | `PreviewSchemaRequest request`, `CancellationToken ct` | `Task<Result<MigrationPreviewDto>>` |
| `PublishVersionAsync` | `PublishSchemaRequest request`, `CancellationToken ct` | `Task<Result<SchemaDto>>` |
| `ListAsync` *(read)* | `Guid projectId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<SchemaSummaryDto>>>` |
| `GetAsync` *(read)* | `Guid projectId`, `Guid schemaId`, `int? version`, `CancellationToken ct` | `Task<Result<SchemaDto>>` |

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

| Method | Parameters | Returns |
| --- | --- | --- |
| `PreviewAsync` *(read)* | `SchemaMigration migration`, `CancellationToken ct` | `Task<Result<MigrationPreviewDto>>` |
| `ApplyAsync` | `SchemaMigration migration`, `CancellationToken ct` | `Task<Result<int>>` |

- Implemented in [ConfigStore](../07-config-store/schema-migration-target.md).

