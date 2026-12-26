# ISecretResolver

Turns secret ids into values at read time.

# 1. Register ISecretResolver

| Method | Takes | Returns |
| --- | --- | --- |
| `ResolveAsync` *(read)* | secret ids | id to `SecretValue` map |

# 2. Implement ISecretResolver

Calls: `ISecretRepository`, `IValueCipher`, `ISecretStoreProvider`

## 2.1 ResolveAsync

- Should load all ids in one query.
- Should group external secrets by store and fetch in parallel.
- Should cache external values in process for 60 seconds. Never in Valkey.
- Should return `Unavailable` when a store can't be reached and nothing is cached.

# 3. Register ISecretStoreProvider (port, M8)

| Method | Takes | Returns |
| --- | --- | --- |
| `FetchAsync` | path, field | `SecretValue` |

| Class | Store |
| --- | --- |
| `VaultKvStoreProvider` | HashiCorp Vault KV v2 |
| `AzureKeyVaultStoreProvider` | Azure Key Vault secrets |
| `AwsSecretsManagerStoreProvider` | AWS Secrets Manager |

- Stores are set up in server settings by name, not in the dashboard.
- Each should have a 5 second timeout and the standard resilience handler.

