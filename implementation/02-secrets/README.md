# Secrets

Row 2. Schema `secrets`. Encrypts sensitive values and resolves external ones.

| File | Builds | Milestone |
| --- | --- | --- |
| [domain-and-storage](domain-and-storage.md) | Entities, tables, `SecretValue` | M1 |
| [master-key](master-key.md) | `IMasterKeyProvider`, `IMasterKeyService` | M1, cloud in M8 |
| [key-deriver](key-deriver.md) | `IKeyDeriver` | M1 |
| [secret-service](secret-service.md) | `ISecretService` | M1 |
| [secret-resolver](secret-resolver.md) | `ISecretResolver`, external stores | M3, external in M8 |
| [endpoints](endpoints.md) | Routes | M4, rotation in M8 |
| [types](types.md) | Exact requests, results, enums, events | M1 |
| [entity-signatures](entity-signatures.md) | Exact members of the entities | M1 |
| [internals](internals.md) | Exact members of the repository and cipher | M1 |

- **Calls:** Audit
- **Emits:** `SecretRevealedEvent`, `MasterKeyRotatedEvent`

## The layers of keys

1. The **master key** belongs to the operator and lives outside Tuner.
2. It wraps **data keys** (one set per project, one for the instance) and the **instance key**.
3. Data keys encrypt **secret values**.

