# IDashboardService

Request and result types: [types](types.md).

# 1. Register IDashboardService

| Method | Parameters | Returns |
| --- | --- | --- |
| `ListMyProjectsAsync` *(read)* | `CancellationToken ct` | `Task<Result<IReadOnlyList<MyProjectDto>>>` |
| `GetHomeAsync` *(read)* | `CancellationToken ct` | `Task<Result<HomeDto>>` |
| `DismissAlertAsync` | `Guid alertId`, `CancellationToken ct` | `Task<Result>` |
| `GetPreferencesAsync` *(read)* | `CancellationToken ct` | `Task<Result<PreferencesDto>>` |
| `SavePreferencesAsync` | `PreferencesDto preferences`, `CancellationToken ct` | `Task<Result>` |

# 2. Implement IDashboardService

Calls: `IAccessControl`, `IProjectService`, `IAlertRepository`, `IReviewQueueRepository`, `IPreferenceRepository`, `IActorContext`

## 2.1 ListMyProjectsAsync

- Joins `IAccessControl.ListProjectIdsAsync` with `IProjectService.ListAsync`.

## 2.2 GetHomeAsync

- Queue: open requests the user may review, without their own.
- Alerts: only for projects the user can see. Instance alerts only for Instance Admins.

## 2.3 DismissAlertAsync

- Should hide it for everyone, and check access to its project.
- Not audited.

## 2.4 GetPreferencesAsync

- Should return defaults when nothing is saved.

## 2.5 SavePreferencesAsync

- Not audited.

# 3. Tables

`dashboard.alerts`, `dashboard.review_queue`, `dashboard.preferences`

# 4. Repositories

- `IAlertRepository`: `ListOpenAsync`, `RaiseAsync`, `ClearAsync`
- `IReviewQueueRepository`: `ListAsync`, `Add`, `RemoveAsync`
- `IPreferenceRepository`: `GetAsync`, `SaveAsync`

