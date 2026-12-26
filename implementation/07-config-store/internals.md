# ConfigStore domain signatures

# 1. ConfigBlock

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `EnvironmentId` | `Guid` |
| `Name` | `string` |
| `Key` | `string` |
| `SchemaId` | `Guid` |
| `Kind` | `BlockKind` |
| `LiveVersionId` | `Guid?` |
| `RedoStack` | `IReadOnlyList<Guid>` |
| `LastSeq` | `int` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid projectId`, `Guid environmentId`, `string name`, `Guid schemaId`, `BlockKind kind`, `DateTimeOffset now` | `Result<ConfigBlock>` |
| `Publish` | `NewVersion version`, `DateTimeOffset now` | `Result<BlockVersion>` |
| `AddCandidate` | `NewVersion version`, `DateTimeOffset now` | `Result<BlockVersion>` |
| `Promote` | `BlockVersion candidate`, `DateTimeOffset now` | `Result` |
| `Undo` | `BlockVersion live`, `DateTimeOffset now` | `Result` |
| `Redo` | `DateTimeOffset now` | `Result` |
| `Restore` | `BlockVersion old`, `ActorRef author`, `string? reason`, `DateTimeOffset now` | `Result<BlockVersion>` |

# 2. BlockVersion

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `BlockId` | `Guid` |
| `Seq` | `int` |
| `ParentVersionId` | `Guid?` |
| `Values` | `JsonObject` |
| `SchemaVersion` | `int` |
| `Author` | `ActorRef` |
| `Source` | `VersionSource` |
| `Reason` | `string?` |
| `BreakGlass` | `bool` |
| `CreatedAt` | `DateTimeOffset` |

# 3. ValueMerger

`internal static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Merge` *(static)* | `JsonObject defaults`, `JsonObject? parent`, `JsonObject? child` | `MergedValues` |

# 4. ValueDiff

`internal static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Compare` *(static)* | `JsonObject left`, `JsonObject right` | `IReadOnlyList<ValueChange>` |

# 5. Records

| Record | Properties |
| --- | --- |
| `NewVersion` | `JsonObject Values`, `int SchemaVersion`, `ActorRef Author`, `VersionSource Source`, `string? Reason`, `bool BreakGlass` |
| `MergedValues` | `JsonObject Values`, `IReadOnlyDictionary<string, FieldOrigin> Origins` |
| `ValueChange` | `string Path`, `FieldChangeKind Kind`, `JsonNode? Before`, `JsonNode? After` |

# 6. Domain events

| Record | Properties |
| --- | --- |
| `BlockVersionPublished` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `Guid VersionId` |
| `BlockMigrated` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `Guid VersionId` |
| `BlockUndone` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `Guid VersionId` |
| `BlockRedone` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `Guid VersionId` |
| `BlockRestored` | `DateTimeOffset OccurredAt`, `Guid BlockId`, `Guid VersionId` |
