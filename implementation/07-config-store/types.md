# ConfigStore types

# 1. Enums

| Enum | Values |
| --- | --- |
| `BlockKind` | `Static`, `Dynamic` |
| `VersionSource` | `Dashboard`, `Api`, `Restore`, `Shadow`, `SchemaMigration`, `EnvironmentCopy` |
| `FieldOrigin` | `Default`, `Inherited`, `Own` |
| `FieldChangeKind` | `Added`, `Removed`, `Changed` |

# 2. Requests

| Record | Properties |
| --- | --- |
| `RegisterConfigBlockRequest` | `Guid ProjectId`, `Guid EnvironmentId`, `string Name`, `Guid SchemaId`, `BlockKind Kind` |
| `PrepareValuesRequest` | `Guid ProjectId`, `Guid BlockId`, `JsonObject Values` |
| `PublishVersionRequest` | `Guid ProjectId`, `Guid BlockId`, `Guid? BaseVersionId`, `PreparedValues Values`, `ActorRef Author`, `VersionSource Source`, `string? Reason`, `bool BreakGlass = false` |
| `PromoteCandidateRequest` | `Guid ProjectId`, `Guid BlockId`, `Guid CandidateVersionId` |
| `MoveLiveVersionRequest` | `Guid ProjectId`, `Guid BlockId`, `Guid ExpectedLiveVersionId`, `ActorRef Author`, `string? Reason` |
| `RestoreVersionRequest` | `Guid ProjectId`, `Guid BlockId`, `Guid ExpectedLiveVersionId`, `Guid VersionId`, `ActorRef Author`, `string? Reason`, `bool BreakGlass = false` |
| `VersionRef` | `Guid BlockId`, `Guid? VersionId` |

# 3. Results

| Record | Properties |
| --- | --- |
| `BlockSummaryDto` | `Guid Id`, `Guid EnvironmentId`, `string Name`, `string Key`, `Guid SchemaId`, `BlockKind Kind`, `int? LiveSeq`, `bool InheritedOnly` |
| `BlockDto` | `BlockSummaryDto Summary`, `Guid? LiveVersionId`, `JsonObject Values`, `IReadOnlyDictionary<string, FieldOrigin> Origins`, `IReadOnlyDictionary<string, Guid> SecretIds`, `bool CanUndo`, `bool CanRedo` |
| `BlockVersionDto` | `Guid Id`, `Guid BlockId`, `int Seq`, `Guid? ParentVersionId`, `JsonObject Values`, `int SchemaVersion`, `ActorRef Author`, `VersionSource Source`, `string? Reason`, `bool BreakGlass`, `DateTimeOffset CreatedAt` |
| `BlockHistoryDto` | `Guid Id`, `int Seq`, `ActorRef Author`, `VersionSource Source`, `string? Reason`, `DateTimeOffset CreatedAt`, `bool IsLive`, `bool CanRedo`, `bool IsCandidate`, `bool BreakGlass` |
| `FieldChangeDto` | `string Path`, `FieldChangeKind Kind`, `JsonNode? Before`, `JsonNode? After`, `bool IsSecret` |
| `ResolvedValues` | `JsonObject Values`, `IReadOnlyDictionary<string, FieldOrigin> Origins`, `IReadOnlyDictionary<string, Guid> SecretIds`, `int SchemaVersion` |
| `EnvironmentIndex` | `Guid EnvironmentId`, `IReadOnlyList<BlockIndexEntry> Blocks` |
| `BlockIndexEntry` | `Guid BlockId`, `string Key`, `BlockKind Kind`, `bool InheritedOnly`, `Guid? LiveVersionId`, `int? LiveSeq`, `Guid? ParentBlockId`, `Guid? ParentLiveVersionId`, `int? ParentLiveSeq` |

# 4. PreparedValues

`public sealed class`

| Property | Type |
| --- | --- |
| `Values` | `JsonObject` |

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor | `JsonObject values` | |
| `FromStored` *(static)* | `JsonObject values` | `PreparedValues` |

# 5. EffectiveVersion

`public readonly record struct`

Properties: `int? OwnSeq`, `int? ParentSeq`, `long? DynamicRevision`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ToString` | none | `string` |
| `ToETag` | `Guid? shadowId`, `bool includesSecrets`, `string? externalSecretsHash` | `string` |
