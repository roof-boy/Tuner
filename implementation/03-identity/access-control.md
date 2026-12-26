# IAccessControl

Request and result types: [types](types.md).

The one place that answers "may this person do this here?"

# 1. Register IAccessControl

| Method | Parameters | Returns |
| --- | --- | --- |
| `HasPermissionAsync` *(read)* | `Guid userId`, `Guid? projectId`, `Permission permission`, `CancellationToken ct` | `Task<bool>` |
| `GetProjectRoleAsync` *(read)* | `Guid userId`, `Guid projectId`, `CancellationToken ct` | `Task<ProjectRole?>` |
| `ListProjectIdsAsync` *(read)* | `Guid userId`, `CancellationToken ct` | `Task<VisibleProjects>` |
| `ListMembersAsync` *(read)* | `Guid projectId`, `ProjectRole lowestRole`, `CancellationToken ct` | `Task<IReadOnlyList<Guid>>` |

# 2. Implement IAccessControl

Calls: `IRoleRepository`, `IUserDirectory`

## 2.1 HasPermissionAsync

- Should return false for a disabled user, before anything else.
- Instance Admins should pass everything except `RevealSecrets`.
- `RevealSecrets` should need a `RevealGrant` for the user's exact role in that project.
- Everything else compares the role with the [permission table](../00-foundations/application-common.md).

## 2.2 GetProjectRoleAsync

- Should return Admin for Instance Admins.

## 2.3 ListProjectIdsAsync

- Used by the dashboard's project list.

## 2.4 ListMembersAsync

- Used to find a request's possible reviewers. Includes Instance Admins.

# 3. Caching

- Should cache roles per user for one HTTP request only. A removed role must work at once.

# 4. Tests

- Every role against every permission, as one table-driven test
- An Instance Admin without a reveal grant can't reveal

