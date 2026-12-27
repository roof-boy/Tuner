# Secrets internals

# 1. ISecretRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetManyAsync` | `IReadOnlyCollection<Guid> secretIds`, `CancellationToken ct` | `Task<SecretSet>` |
| `Add` | `StoredSecret secret` | `void` |
| `Add` | `ExternalSecret secret` | `void` |
| `RemoveAsync` | `IReadOnlyCollection<Guid> secretIds`, `CancellationToken ct` | `Task` |
| `GetDataKeyAsync` | `Guid dataKeyId`, `CancellationToken ct` | `Task<DataKey?>` |
| `GetActiveDataKeyAsync` | `Guid? projectId`, `CancellationToken ct` | `Task<DataKey?>` |
| `GetDataKeysNotAtAsync` | `string masterKeyVersion`, `int limit`, `CancellationToken ct` | `Task<IReadOnlyList<DataKey>>` |
| `CountDataKeysNotAtAsync` | `string masterKeyVersion`, `CancellationToken ct` | `Task<int>` |
| `Add` | `DataKey key` | `void` |
| `GetInstanceKeyAsync` | `CancellationToken ct` | `Task<InstanceKey?>` |
| `AddInstanceKeyIfMissingAsync` | `InstanceKey key`, `CancellationToken ct` | `Task<InstanceKey>` |

# 2. IValueCipher

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Encrypt` | `Guid secretId`, `Guid ownerId`, `SecretValue value`, `ReadOnlySpan<byte> dataKey` | `EncryptedValue` |
| `Decrypt` | `Guid secretId`, `Guid ownerId`, `EncryptedValue encrypted`, `ReadOnlySpan<byte> dataKey` | `SecretValue` |

# 3. IDataKeyCache

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `DataKey key`, `CancellationToken ct` | `Task<byte[]>` |
| `Clear` | none | `void` |

# 4. Records

| Record | Properties |
| --- | --- |
| `SecretSet` | `IReadOnlyList<StoredSecret> Stored`, `IReadOnlyList<ExternalSecret> External` |
| `EncryptedValue` | `byte[] Ciphertext`, `byte[] Nonce`, `byte[] Tag` |
