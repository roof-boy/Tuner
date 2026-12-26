# Schemas internals

# 1. Schema

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `Name` | `string` |
| `CurrentVersion` | `int` |
| `Versions` | `IReadOnlyList<SchemaVersion>` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid projectId`, `string name`, `SchemaDefinition definition`, `ActorRef actor`, `DateTimeOffset now` | `Schema` |
| `PublishVersion` | `int baseVersion`, `SchemaDefinition definition`, `IReadOnlyList<FieldMigration> migrations`, `ActorRef actor`, `DateTimeOffset now` | `Result<SchemaVersion>` |

# 2. SchemaVersion

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `Number` | `int` |
| `Definition` | `SchemaDefinition` |
| `Migrations` | `IReadOnlyList<FieldMigration>` |
| `Actor` | `ActorRef` |
| `CreatedAt` | `DateTimeOffset` |

# 3. ISchemaRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid schemaId`, `CancellationToken ct` | `Task<Schema?>` |
| `FindByNameAsync` | `Guid projectId`, `string name`, `CancellationToken ct` | `Task<Schema?>` |
| `GetVersionAsync` | `Guid schemaId`, `int? version`, `CancellationToken ct` | `Task<DescribedSchema?>` |
| `ListAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<SchemaSummaryDto>>` |
| `Add` | `Schema schema` | `void` |

# 4. Domain events

| Record | Properties |
| --- | --- |
| `SchemaVersionPublished` | `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid SchemaId`, `int Version` |

# 5. SchemaEventMapper

`internal class`, `IDomainEventHandler<SchemaVersionPublished>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `HandleAsync` | `SchemaVersionPublished domainEvent`, `CancellationToken ct` | `Task` |
