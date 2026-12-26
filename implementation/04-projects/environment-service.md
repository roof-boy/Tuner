# IEnvironmentService

Request and result types: [types](types.md).

# 1. Register IEnvironmentService

| Method | Parameters | Returns |
| --- | --- | --- |
| `CreateAsync` | `CreateEnvironmentRequest request`, `CancellationToken ct` | `Task<Result<EnvironmentDto>>` |
| `SetApprovalPolicyAsync` | `SetApprovalPolicyRequest request`, `CancellationToken ct` | `Task<Result>` |
| `GetAsync` *(read)* | `Guid projectId`, `Guid environmentId`, `CancellationToken ct` | `Task<Result<EnvironmentDto>>` |
| `ResolveKeysAsync` *(read)* | `string projectKey`, `string environmentKey`, `CancellationToken ct` | `Task<Result<ResolvedEnvironment>>` |
| `ListAsync` *(read)* | `Guid projectId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<EnvironmentDto>>>` |
| `ListChildrenAsync` *(read)* | `Guid environmentId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<EnvironmentDto>>>` |

Mode is `Empty`, `Copy` or `Inherit`.

# 2. Implement IEnvironmentService

Calls: `IEnvironmentRepository`, `IProjectRepository`, `IEnvironmentSeeder`, `IAuditWriter`

## 2.1 CreateAsync

- **Empty:** should refuse a source environment.
- **Copy:** should call `IEnvironmentSeeder.SeedAsync` in the same operation. If the copy fails, the environment isn't created.
- **Inherit:** should set the parent, and refuse if the parent itself inherits.
- Copying an inheriting environment should give the copy the same parent and overrides.
- New environments should always start with approval off, even for a copy.
- Should emit `EnvironmentCreatedEvent`.

## 2.2 SetApprovalPolicyAsync

- Should leave open change requests as they are. They still need a review.
- An environment that requires approval may only inherit from one that also requires it. Otherwise a change in the parent would skip the child's review. Refuse with `Conflict`, both when turning it on in the child and when turning it off in the parent.

## 2.3 GetAsync

- Plain lookup.

## 2.4 ResolveKeysAsync

- Used on every delivery call. The caller caches it.

## 2.5 ListAsync

- Ordered by creation.

## 2.6 ListChildrenAsync

- ConfigStore uses it to validate and notify children when a parent changes.

# 3. Register IEnvironmentSeeder (port)

| Method | Parameters | Returns |
| --- | --- | --- |
| `SeedAsync` | `Guid projectId`, `Guid sourceEnvironmentId`, `Guid newEnvironmentId`, `CancellationToken ct` | `Task<Result<int>>` |

- Implemented in [ConfigStore](../07-config-store/environment-seeder.md) in M2. Until then, register one that returns 0.

