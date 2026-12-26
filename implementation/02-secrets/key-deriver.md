# IKeyDeriver

Request and result types: [types](types.md).

Gives other modules stable keys without showing them the master key. Fixes [C1](../decisions.md).

# 1. Register IKeyDeriver

| Method | Parameters | Returns |
| --- | --- | --- |
| `DeriveAsync` | `string purpose`, `int length`, `CancellationToken ct` | `Task<byte[]>` |

# 2. Implement IKeyDeriver

Calls: `IMasterKeyProvider`, `ISecretRepository`

## 2.1 DeriveAsync

- Should use HKDF-SHA256 over the unwrapped instance key, with the purpose as info.
- Should create the instance key on first use, safely when two replicas start together.
- Should keep the unwrapped instance key in memory.

# 3. Who uses it

| Purpose | User |
| --- | --- |
| `token-pepper` | [Tokens](../05-tokens/token-service.md) |
| `data-protection` | cookie and antiforgery keys, stored in Postgres |

# 4. Tests

- The same purpose gives the same key after a master key rotation
- Different purposes give different keys

