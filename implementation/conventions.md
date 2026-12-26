# Conventions

These apply everywhere. Other files only mention exceptions.

# 1. Service methods

- Every method is async, takes one request DTO (or an id) plus a `CancellationToken`, and returns `Result<T>`.
- **Writes** run inside [`IUnitOfWork.ExecuteAsync`](00-foundations/unit-of-work.md). That gives validation, transaction, outbox and tracing.
- **Reads** call the repository directly, with no transaction. The tables mark them *read*.
- Every write records one audit entry through `IAuditWriter.Record` unless its file says otherwise.
- "Refuse with `X`" means: return that `Error`, never throw.

# 2. Layers

| Layer | Visibility | May use |
| --- | --- | --- |
| Core | all `internal` | `Tuner.SharedKernel` |
| Application | service interfaces, DTOs and ports `public`; the rest `internal` | own Core, Application of modules in a lower row, `Tuner.Application.Common` |
| Infrastructure | only the `Add…Infrastructure` method `public` | own Application and Core, `Tuner.Infrastructure` |
| `Tuner.Api` | n/a | every Application; Infrastructure for registration only |

- Each Application project may use `Microsoft.Extensions.*.Abstractions` and FluentValidation. Nothing from ASP.NET Core, EF Core or Valkey.

# 3. Module rows (a module calls only lower numbers)

1. Audit
2. Secrets
3. Identity, Projects
4. Tokens, Schemas
5. ConfigStore
6. Sources, Shadows
7. Approvals
8. Delivery, Webhooks, Dashboard

# 4. Endpoints

- An endpoint binds input, calls **one** service method, maps the `Result`. Nothing else.
- Project-scoped management routes start with `/api/manage/v1/projects/{projectId}/…`.
- `RequirePermission(…)` checks the project in the route. The service must also check that the loaded entity belongs to that project, and refuse with `NotFound` if not.
- The endpoint tables leave out the `/api/manage/v1` prefix.

# 5. Data

- Ids: `Guid.CreateVersion7()`. Time: `TimeProvider`, UTC, `timestamptz`.
- One Postgres schema and one DbContext per module. No joins or foreign keys across schemas.
- `xmin` is the concurrency token on every aggregate. A lost race becomes `Conflict`.
- Tables and columns are snake_case, plural table names.

# 6. Names and keys

- Projects, environments and blocks have a display `Name` and a lower-case `Key` made from it. Keys appear in URLs and events, and never change.
- Block keys and field names are matched without case.

# 7. Done means

A step is done when its tests pass, the architecture tests pass, and `dotnet format --verify-no-changes` is clean.

