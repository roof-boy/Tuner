# Secrets domain and storage

Exact signatures: [entity-signatures](entity-signatures.md), [internals](internals.md), [types](types.md).

# 1. Core types

| Type | Holds | Rules |
| --- | --- | --- |
| `StoredSecret` | ciphertext, nonce, tag, data key id, owner id | Never changes. A new value is a new secret |
| `ExternalSecret` | store name, path, optional field, owner id | Holds no value |
| `DataKey` | project id (null for instance), wrapped key, master key version, provider | One active per project |
| `InstanceKey` | wrapped 32 random bytes | Exactly one row |

- `ownerId` is the block id for config values, and the webhook, provider or user id for others.

# 2. SecretValue (Application, public)

- Wraps plain text. `ToString()` and JSON output give `***`.
- `Expose()` returns the text. It should be easy to find every caller of it.

# 3. ISecretRepository

| Method | Does |
| --- | --- |
| `GetManyAsync` | by ids, stored and external |
| `Add` | either kind |
| `RemoveAsync` | by ids |
| `GetActiveDataKeyAsync` | by project |
| `GetDataKeysNotAtAsync` | keys wrapped by an older master key version |

# 4. Tables

`secrets.secret_values`, `secrets.external_secrets`, `secrets.data_keys`, `secrets.instance_key`

# 5. ValueCipher (Infrastructure)

| Method | Does |
| --- | --- |
| `Encrypt` | AES-256-GCM, fresh nonce, associated data `{secretId}:{ownerId}` |
| `Decrypt` | the reverse; a mismatch is an error, never an empty value |

- `IValueCipher`: `Encrypt`, `Decrypt`. The port in Application.

# 6. Tests

- Round trip
- Ciphertext moved to another id or owner fails to decrypt

