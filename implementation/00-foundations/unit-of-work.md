# IUnitOfWork

Interface in `Tuner.Application.Common`, class `UnitOfWork` in `Tuner.Infrastructure`. Scoped.

# 1. Register IUnitOfWork

| Method | Parameters | Returns |
| --- | --- | --- |
| `ExecuteAsync<TRequest, T>` | `TRequest request`, `Func<CancellationToken, Task<Result<T>>> work`, `CancellationToken ct` | `Task<Result<T>>` |
| `ExecuteAsync<TRequest>` | `TRequest request`, `Func<CancellationToken, Task<Result>> work`, `CancellationToken ct` | `Task<Result>` |

- The second one is for methods that return nothing.

# 2. Implement IUnitOfWork

## 2.1 ExecuteAsync

**Before the work**

- Should start one `ActivitySource` span and one log scope, named after the request type.
- Should resolve `IValidator<TRequest>` and return `ValidationFailed` before opening anything.
- Should join the running operation if there is one. Only the outermost call commits.
- Otherwise should open one `NpgsqlConnection` and transaction.

**After the work succeeds**

1. Collect domain events from every enlisted DbContext.
2. Run their `IDomainEventHandler<T>`s. Repeat until no new events appear (stop at 10 rounds with an exception).
3. Save every enlisted DbContext, then the outbox rows.
4. Commit.

**When it fails**

- A failed `Result` or an exception should roll back everything.
- A failure in an inner call should mark the whole operation as failed, even if the outer code ignores it.
- `DbUpdateConcurrencyException` and unique violations should become `Conflict`.

# 3. Tests

- Two DbContexts commit together, and roll back together
- A nested call joins the outer transaction
- An invalid request never opens a connection

