# IUserService

Request and result types: [types](types.md).

For administrators managing other people.

# 1. Register IUserService

| Method | Parameters | Returns |
| --- | --- | --- |
| `CreateAsync` | `CreateUserRequest request`, `CancellationToken ct` | `Task<Result<UserLinkDto>>` |
| `ListAsync` *(read)* | `string? search`, `PageRequest page`, `CancellationToken ct` | `Task<Result<Page<UserDto>>>` |
| `IssueResetLinkAsync` | `Guid userId`, `CancellationToken ct` | `Task<Result<UserLinkDto>>` |
| `SetDisabledAsync` | `SetUserDisabledRequest request`, `CancellationToken ct` | `Task<Result>` |
| `SetInstanceAdminAsync` | `SetInstanceAdminRequest request`, `CancellationToken ct` | `Task<Result>` |
| `ListMembersAsync` *(read)* | `Guid projectId`, `CancellationToken ct` | `Task<Result<ProjectMembersDto>>` |
| `AssignRoleAsync` | `AssignRoleRequest request`, `CancellationToken ct` | `Task<Result>` |
| `RemoveRoleAsync` | `RemoveRoleRequest request`, `CancellationToken ct` | `Task<Result>` |
| `SetRevealGrantAsync` | `SetRevealGrantRequest request`, `CancellationToken ct` | `Task<Result>` |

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
- Should emit `UserRoleChangedEvent`.

## 2.8 RemoveRoleAsync

- Should succeed when there is no role. Emits `UserRoleChangedEvent` only when something changed.

## 2.9 SetRevealGrantAsync

- Should apply to one exact role, not the ones above it.

