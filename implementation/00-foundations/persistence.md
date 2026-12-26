# Persistence base

Exact signatures: [infrastructure-signatures](infrastructure-signatures.md).

Project `Tuner.Infrastructure`.

# 1. ModuleDbContext

Abstract base class for every module's DbContext.

- Should take the schema name and set it as the default schema.
- Should apply snake_case names, `xmin` concurrency and UTC time conversion to all entities.
- Should keep its migrations history table inside its own schema.
- Should use the unit of work's connection when an operation is running, and a pooled one for reads.

# 2. AddModuleDbContext

Registration helper, called by each `Add…Infrastructure`.

- Should register the DbContext and make it known to the unit of work.
- Should take the module's place in the migration order.

# 3. MigrationRunner

| Method | Does |
| --- | --- |
| `RunAsync` | Applies all modules' migrations, in order |
| `HasPendingAsync` | Used by the readiness check |

- Should take a Postgres advisory lock first, so only one replica migrates.
- Should run at startup, or alone when started as `tuner migrate`.
- Should also create the `outbox` schema.

# 4. Database roles

- `tuner_app`: normal access, but no `UPDATE` or `DELETE` on `audit`.
- `tuner_maintenance`: owns the `SECURITY DEFINER` functions for audit retention.

