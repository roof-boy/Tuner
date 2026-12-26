# ISecretService

Request and result types: [types](types.md).

# 1. Register ISecretService

| Method | Parameters | Returns |
| --- | --- | --- |
| `ProtectAsync` | `Guid? projectId`, `Guid ownerId`, `SecretValue value`, `CancellationToken ct` | `Task<Result<Guid>>` |
| `RegisterReferenceAsync` | `Guid ownerId`, `ExternalSecretReference reference`, `CancellationToken ct` | `Task<Result<Guid>>` |
| `UnprotectAsync` *(read)* | `Guid secretId`, `CancellationToken ct` | `Task<Result<SecretValue>>` |
| `RevealAsync` | `Guid projectId`, `Guid secretId`, `CancellationToken ct` | `Task<Result<SecretValue>>` |
| `CopyAsync` | `IReadOnlyCollection<Guid> secretIds`, `Guid newOwnerId`, `CancellationToken ct` | `Task<Result<IReadOnlyDictionary<Guid, Guid>>>` |
| `DeleteAsync` | `IReadOnlyCollection<Guid> secretIds`, `CancellationToken ct` | `Task<Result>` |

# 2. Implement ISecretService

Calls: `ISecretRepository`, `IValueCipher`, `IMasterKeyProvider`, `ISecretResolver`, `IAuditWriter`

## 2.1 ProtectAsync

- Should create the project's data key on first use.
- Should not audit. The change that contains the secret is audited by its own module.

## 2.2 RegisterReferenceAsync

- Should refuse a store name that isn't configured.
- Should not fetch the value. A store that is down must not block an edit.

## 2.3 UnprotectAsync

- For server-side use only. No endpoint may call it.

## 2.4 RevealAsync

- Used by the dashboard only. The endpoint checks `RevealSecrets`.
- Should check that the secret belongs to the project.
- Should audit every reveal and emit `SecretRevealedEvent`.
- If the audit entry can't be saved, the value must not be returned.

## 2.5 CopyAsync

- Should decrypt and encrypt again, since the owner is part of the encryption.
- External references are copied as they are, with the new owner.

## 2.6 DeleteAsync

- Called when a version is cleaned up or a change request is denied.
- Callers must first make sure no other version uses the id.

