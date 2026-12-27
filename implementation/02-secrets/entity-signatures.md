# Secrets entity signatures

# 1. StoredSecret

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `OwnerId` | `Guid` |
| `DataKeyId` | `Guid` |
| `Ciphertext` | `byte[]` |
| `Nonce` | `byte[]` |
| `Tag` | `byte[]` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid id`, `Guid ownerId`, `Guid dataKeyId`, `byte[] ciphertext`, `byte[] nonce`, `byte[] tag` | `StoredSecret` |

# 2. ExternalSecret

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `OwnerId` | `Guid` |
| `Store` | `string` |
| `Path` | `string` |
| `Field` | `string?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid ownerId`, `string store`, `string path`, `string? field` | `ExternalSecret` |

# 3. DataKey

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid?` |
| `WrappedKey` | `byte[]` |
| `MasterKeyVersion` | `string` |
| `Provider` | `string` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Rewrap` | `byte[] wrappedKey`, `string masterKeyVersion`, `string provider` | `void` |

# 4. InstanceKey

`internal class`, `Entity`

| Property | Type |
| --- | --- |
| `WrappedKey` | `byte[]` |
| `MasterKeyVersion` | `string` |
| `Provider` | `string` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Rewrap` | `byte[] wrappedKey`, `string masterKeyVersion`, `string provider` | `void` |
