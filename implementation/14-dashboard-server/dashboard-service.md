# IDashboardService

# 1. Register IDashboardService

| Method | Takes | Returns |
| --- | --- | --- |
| `ListMyProjectsAsync` *(read)* | nothing | projects the user can see, with role |
| `GetHomeAsync` *(read)* | nothing | review queue and alerts |
| `DismissAlertAsync` | alert id | nothing |
| `GetPreferencesAsync` *(read)* | nothing | theme, page size, last project |
| `SavePreferencesAsync` | preferences | nothing |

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

