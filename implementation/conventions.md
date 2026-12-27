# Conventions

These apply everywhere. Other files only mention exceptions.

# 1. Service methods

- Every method is async, and returns `Task<Result<T>>`, or `Task<Result>` when there is nothing to return. Section 8 has all signature rules.
- **Writes** run inside [`IUnitOfWork.ExecuteAsync`](00-foundations/unit-of-work.md). That gives validation, transaction, outbox and tracing.
- **Reads** call the repository directly, with no transaction. The tables mark them *read*.
- Every write records one audit entry through `IAuditWriter.Record` unless its file says otherwise.
- "Refuse with `X`" means: return that `Error`, never throw.

# 2. Layers

| Layer | Visibility | May use |
| --- | --- | --- |
| Core | `internal`, except enums and small records that a DTO shows | `Tuner.SharedKernel`, `Tuner.Schemas.Rules` |
| Application | service interfaces, DTOs and ports for other modules `public`; repositories and the rest `internal` | own Core, Application of modules in a lower row, `Tuner.Application.Common` |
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

# 8. Signatures

The tables give the exact C# types. These rules explain them, and cover anything a table leaves out.

| Kind | Returns |
| --- | --- |
| Service method | `Task<Result<T>>` or `Task<Result>` |
| Repository, one item | `Task<T?>`, null when missing |
| Repository, many items | `Task<IReadOnlyList<T>>` or `Task<Page<T>>` |
| Repository `Add` | `void`. The unit of work saves |
| Event handler, outbox consumer, job | `Task`. A failure throws |
| Domain method that can refuse | `Result` or `Result<T>` |
| Domain method that can't refuse | `void` |

- **Parameters:** a write takes one `…Request` record, or only the id when that is all it needs. A read takes plain parameters.
- **Order:** `projectId` first, `CancellationToken ct` last.
- **Types:** `Guid` ids, `DateTimeOffset` times, `JsonObject` config values, `IReadOnlyList<T>` lists.
- **Lists in a `Result`:** write `Result.Success(list)`. C# has no implicit conversion from an interface type.
- **Classes:** `sealed`, unless the table says `abstract` or another class inherits it.
- **Endpoint body:** the request record without the ids that are in the route.

# 9. Events

- **Domain events** are `internal` records in Core that implement `IDomainEvent`. They stay in the module, before the commit.
- **Integration events** are `public` records in Application that implement `IIntegrationEvent`. Their names end in `Event`. They go through the outbox, after the commit.
- Every change to values is one integration event, `ChangeNotice`, told apart by its `Kind`.
- A module's `…EventMapper` handles its domain events and appends the matching integration events with `IOutbox.Append`. "Raise" means a domain event, "emit" means `IOutbox.Append`.
- Jobs inherit `PeriodicJob` and override only `RunOnceAsync`.
