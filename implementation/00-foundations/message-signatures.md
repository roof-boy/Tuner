# Events, messages and paging signatures

# 1. ChangeNotice

`public sealed record`, `IIntegrationEvent`

Properties: `Guid Id`, `DateTimeOffset OccurredAt`, `KeyedRef Project`, `KeyedRef Environment`, `KeyedRef Block`, `string Version`, `ChangeKind Kind`, `ActorRef Actor`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ToWire` | none | `ChangeEnvelope` |

# 2. Records and enums

| Record | Properties |
| --- | --- |
| `OutboxReplay` | `bool HasGap`, `IReadOnlyList<ChangeNotice> Notices` |
| `BusMessage` *(abstract)* | none |
| `ChangeNoticeMessage` : `BusMessage` | `ChangeNotice Notice` |
| `TokenRevokedMessage` : `BusMessage` | `Guid TokenId` |
| `IdentityProvidersChangedMessage` : `BusMessage` | none |
| `KeyedRef` | `Guid Id`, `string Key` |
| `ChangeEnvelope` | `Guid Id`, `string Type`, `DateTimeOffset OccurredAt`, `string Project`, `string Environment`, `string Block`, `string Version`, `EnvelopeActor Actor`, `string Kind` |
| `EnvelopeActor` | `string Kind`, `Guid? Id` |
| `OutboxMessageParkedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid MessageId`, `string MessageType`, `string Consumer`, `string LastError` |
| `PageRequest` | `string? Cursor = null`, `int Size = 50` |
| `Page<T>` | `IReadOnlyList<T> Items`, `string? NextCursor` |

| Enum | Values |
| --- | --- |
| `ChangeKind` | `Published`, `Undone`, `Redone`, `Restored`, `Migrated`, `DynamicChanged`, `ShadowStarted`, `ShadowResized`, `ShadowCommitted`, `ShadowRolledBack` |
| `ChangeSource` | `Dashboard`, `Api` |
| `Permission` | `ViewValues`, `EditValues`, `Review`, `Admin`, `RevealSecrets`, `InstanceAdmin` |
