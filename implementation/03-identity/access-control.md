# IAccessControl

The one place that answers "may this person do this here?"

# 1. Register IAccessControl

| Method | Takes | Returns |
| --- | --- | --- |
| `HasPermissionAsync` *(read)* | user id, project id or null, `Permission` | true or false |
| `GetProjectRoleAsync` *(read)* | user id, project id | role or none |
| `ListProjectIdsAsync` *(read)* | user id | project ids, or "all" |
| `ListMembersAsync` *(read)* | project id, lowest role | user ids |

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

