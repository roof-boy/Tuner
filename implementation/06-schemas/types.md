# Schemas types

# 1. Requests

| Record | Properties |
| --- | --- |
| `CreateSchemaRequest` | `Guid ProjectId`, `string Name`, `SchemaDefinition Definition` |
| `PreviewSchemaRequest` | `Guid ProjectId`, `Guid SchemaId`, `SchemaDefinition Definition`, `IReadOnlyList<FieldMigration> Migrations` |
| `PublishSchemaRequest` | `Guid ProjectId`, `Guid SchemaId`, `int BaseVersion`, `SchemaDefinition Definition`, `IReadOnlyList<FieldMigration> Migrations` |

# 2. Results

| Record | Properties |
| --- | --- |
| `SchemaDto` | `Guid Id`, `Guid ProjectId`, `string Name`, `int Version`, `SchemaDefinition Definition` |
| `SchemaSummaryDto` | `Guid Id`, `string Name`, `int CurrentVersion` |
| `DescribedSchema` | `Guid SchemaId`, `int Version`, `SchemaDefinition Definition` |
| `SchemaMigration` | `Guid SchemaId`, `SchemaDefinition OldDefinition`, `SchemaDefinition NewDefinition`, `int NewVersion`, `IReadOnlyList<FieldMigration> Migrations` |
| `MigrationPreviewDto` | `IReadOnlyList<BlockMigrationDto> Blocks` |
| `BlockMigrationDto` | `Guid EnvironmentId`, `Guid BlockId`, `string BlockName`, `IReadOnlyList<string> ChangedPaths`, `IReadOnlyList<string> DroppedPaths`, `IReadOnlyList<FieldError> Errors` |

# 3. Integration events

| Record | Properties |
| --- | --- |
| `SchemaVersionPublishedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid SchemaId`, `int Version` |
