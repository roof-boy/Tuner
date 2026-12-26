# ISecretResolver

Request and result types: [types](types.md).

Turns secret ids into values at read time.

# 1. Register ISecretResolver

| Method | Parameters | Returns |
| --- | --- | --- |
| `ResolveAsync` *(read)* | `IReadOnlyCollection<Guid> secretIds`, `CancellationToken ct` | `Task<Result<IReadOnlyDictionary<Guid, SecretValue>>>` |

# 2. Implement ISecretResolver

Calls: `ISecretRepository`, `IValueCipher`, `ISecretStoreProvider`

## 2.1 ResolveAsync

- Should load all ids in one query.
- Should group external secrets by store and fetch in parallel.
- Should cache external values in process for 60 seconds. Never in Valkey.
- Should return `Unavailable` when a store can't be reached and nothing is cached.

# 3. Register ISecretStoreProvider (port, M8)

| Method | Parameters | Returns |
| --- | --- | --- |
| `FetchAsync` | `string path`, `string? field`, `CancellationToken ct` | `Task<Result<SecretValue>>` |

Property: `string StoreName`

| Class | Store |
| --- | --- |
| `VaultKvStoreProvider` | HashiCorp Vault KV v2 |
| `AzureKeyVaultStoreProvider` | Azure Key Vault secrets |
| `AwsSecretsManagerStoreProvider` | AWS Secrets Manager |

- Stores are set up in server settings by name, not in the dashboard.
- Each should have a 5 second timeout and the standard resilience handler.

