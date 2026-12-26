# IProjectService

# 1. Register IProjectService

| Method | Takes | Returns |
| --- | --- | --- |
| `CreateAsync` | name, optional key, description | `ProjectDto` |
| `UpdateAsync` | project id, name, description | `ProjectDto` |
| `SetRetentionAsync` | project id, versions to keep | nothing |
| `GetAsync` *(read)* | project id | `ProjectDto` |
| `ListAsync` *(read)* | optional project ids | list of `ProjectDto` |

# 2. Implement IProjectService

Calls: `IProjectRepository`, `IAuditWriter`

## 2.1 CreateAsync

- Should make the key from the name when none is given.
- Should refuse with `Conflict` when the key exists.
- Creates no environments and no roles. The Instance Admin already has access.

## 2.2 UpdateAsync

- Should not allow changing the key, since clients have it in their settings.

## 2.3 SetRetentionAsync

- Should not delete anything itself. The [retention job](../07-config-store/retention-job.md) reads this value.

## 2.4 GetAsync

- Plain lookup.

## 2.5 ListAsync

- Returns all when no ids are given. Limiting it to a person's projects happens in [`IDashboardService`](../14-dashboard-server/dashboard-service.md).

