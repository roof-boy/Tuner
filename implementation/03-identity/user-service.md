# IUserService

For administrators managing other people.

# 1. Register IUserService

| Method | Takes | Returns |
| --- | --- | --- |
| `CreateAsync` | email, display name | user and setup link |
| `ListAsync` *(read)* | search, `PageRequest` | `Page<UserDto>` |
| `IssueResetLinkAsync` | user id | reset link |
| `SetDisabledAsync` | user id, flag | nothing |
| `SetInstanceAdminAsync` | user id, flag | nothing |
| `ListMembersAsync` *(read)* | project id | members with role and origin |
| `AssignRoleAsync` | project id, user id, role | nothing |
| `RemoveRoleAsync` | project id, user id | nothing |
| `SetRevealGrantAsync` | project id, role, flag | nothing |

# 2. Implement IUserService

Calls: `IUserDirectory`, `IRoleRepository`, `IOneTimeLinkRepository`, `IAuditWriter`

## 2.1 CreateAsync

- Should refuse with `Conflict` when the email exists.
- Should return the setup link once. Only its hash is stored.

## 2.2 ListAsync

- Should show whether each user is local, external, disabled, locked, or uses TOTP.

## 2.3 IssueResetLinkAsync

- Should cancel earlier unused links for that user.
- Should refuse for users who only sign in externally.

## 2.4 SetDisabledAsync

- Should end the user's sessions.
- Should refuse to disable the last active Instance Admin.

## 2.5 SetInstanceAdminAsync

- Should refuse to remove the last one.

## 2.6 ListMembersAsync

- Should mark roles that come from an identity provider group. Those are set again at each sign-in.

## 2.7 AssignRoleAsync

- Should replace the existing role.
- Should emit `UserRoleChanged`.

## 2.8 RemoveRoleAsync

- Should succeed when there is no role. Emits `UserRoleChanged` only when something changed.

## 2.9 SetRevealGrantAsync

- Should apply to one exact role, not the ones above it.

