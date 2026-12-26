# IAuditWriter

Request and result types: [types](types.md).

# 1. Register IAuditWriter

| Method | Parameters | Returns |
| --- | --- | --- |
| `Record` | `AuditRecord record` | `void` |
| `RecordDetachedAsync` | `AuditRecord record`, `CancellationToken ct` | `Task` |

# 2. Implement IAuditWriter

Calls: `IAuditRepository`, `IActorContext`, `TimeProvider`

## 2.1 Record

- Should fill in actor, IP and time itself. Callers never pass them.
- Should only add to the DbContext. The unit of work saves it with the change.
- Should throw when no operation is running, so an entry can't be lost silently.
- Should write `***` for any `SecretValue` in before or after.

## 2.2 RecordDetachedAsync

- Should write in its own transaction, even if the surrounding operation rolls back.
- Use only for things that fail on purpose: failed sign-ins, and refused reveals.

# 3. Tests

- An entry disappears when the operation rolls back, and a detached one stays
- A `SecretValue` never reaches the column

