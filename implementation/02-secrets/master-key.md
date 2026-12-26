# Master key

Request and result types: [types](types.md).

# 1. Register IMasterKeyProvider (port)

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetCurrentVersionAsync` | `CancellationToken ct` | `Task<string>` |
| `WrapAsync` | `ReadOnlyMemory<byte> key`, `CancellationToken ct` | `Task<WrappedKey>` |
| `UnwrapAsync` | `WrappedKey wrapped`, `CancellationToken ct` | `Task<byte[]>` |

Property: `string Name`

# 2. Implement the providers (Infrastructure)

| Class | Source | Milestone |
| --- | --- | --- |
| `FileMasterKeyProvider` | mounted file | M1 |
| `EnvironmentMasterKeyProvider` | `TUNER_MASTER_KEY`, base64, 32 bytes | M1 |
| `AzureKeyVaultMasterKeyProvider` | Key Vault wrap and unwrap | M8 |
| `AwsKmsMasterKeyProvider` | AWS KMS | M8 |
| `VaultTransitMasterKeyProvider` | Vault Transit | M8 |

- One is chosen by setting and checked at startup. A wrong key should stop the server with a clear message.
- File and environment providers should accept an optional **previous** key, so rotation can still unwrap old data keys.
- The version of a file or environment key is a short hash of the key.

# 3. Register IMasterKeyService

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetStatusAsync` *(read)* | `CancellationToken ct` | `Task<Result<MasterKeyStatusDto>>` |
| `RotateAsync` | `CancellationToken ct` | `Task<Result<int>>` |

# 4. Implement IMasterKeyService

Calls: `IMasterKeyProvider`, `ISecretRepository`, `IAuditWriter`

## 4.1 GetStatusAsync

- Should never return key material.

## 4.2 RotateAsync

- Should re-wrap every data key and the instance key that isn't at the current version.
- Should work in batches, and be safe to run again after a stop.
- Should not touch secret values.
- Should emit `MasterKeyRotatedEvent` and audit it.
- Runs from `MasterKeyRotationJob` when startup sees a new version, or from the endpoint.

# 5. DataKeyCache

- Keeps unwrapped data keys in memory for 5 minutes, then clears the bytes.

