# Secrets types

# 1. SecretValue

`public sealed class`

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor | `string value` | |
| `Expose` | none | `string` |
| `ToString` | none | `string` |

# 2. Records

| Record | Properties |
| --- | --- |
| `ExternalSecretReference` | `string Store`, `string Path`, `string? Field` |
| `WrappedKey` | `byte[] Bytes`, `string MasterKeyVersion` |
| `MasterKeyStatusDto` | `string Provider`, `string CurrentVersion`, `int KeysToRewrap` |
| `SecretRevealedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid ProjectId`, `Guid SecretId`, `ActorRef Actor` |
| `MasterKeyRotatedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `string Version` |
