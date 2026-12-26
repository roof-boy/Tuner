# Identity ports and repositories

# 1. IUserDirectory

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `FindAsync` | `Guid userId`, `CancellationToken ct` | `Task<UserAccount?>` |
| `FindByEmailAsync` | `string email`, `CancellationToken ct` | `Task<UserAccount?>` |
| `ListAsync` | `string? search`, `PageRequest page`, `CancellationToken ct` | `Task<Page<UserAccount>>` |
| `CreateAsync` | `string email`, `string displayName`, `CancellationToken ct` | `Task<Result<UserAccount>>` |
| `CheckPasswordAsync` | `string email`, `string password`, `CancellationToken ct` | `Task<PasswordCheck>` |
| `SetPasswordAsync` | `Guid userId`, `string newPassword`, `CancellationToken ct` | `Task<Result>` |
| `VerifyTotpAsync` | `Guid userId`, `string code`, `CancellationToken ct` | `Task<bool>` |
| `StartTotpAsync` | `Guid userId`, `CancellationToken ct` | `Task<TotpSetupDto>` |
| `ConfirmTotpAsync` | `Guid userId`, `string code`, `CancellationToken ct` | `Task<Result<IReadOnlyList<string>>>` |
| `DisableTotpAsync` | `Guid userId`, `CancellationToken ct` | `Task` |
| `UseRecoveryCodeAsync` | `Guid userId`, `string code`, `CancellationToken ct` | `Task<bool>` |
| `FindOrCreateExternalAsync` | `Guid providerId`, `string subject`, `string? email`, `string displayName`, `CancellationToken ct` | `Task<UserAccount>` |
| `SetDisabledAsync` | `Guid userId`, `bool disabled`, `CancellationToken ct` | `Task` |
| `SetInstanceAdminAsync` | `Guid userId`, `bool isInstanceAdmin`, `CancellationToken ct` | `Task` |
| `ListActiveInstanceAdminIdsAsync` | `CancellationToken ct` | `Task<IReadOnlyList<Guid>>` |
| `AnyAsync` | `CancellationToken ct` | `Task<bool>` |

# 2. IRoleRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid userId`, `Guid projectId`, `CancellationToken ct` | `Task<ProjectRoleAssignment?>` |
| `ListForUserAsync` | `Guid userId`, `CancellationToken ct` | `Task<IReadOnlyList<ProjectRoleAssignment>>` |
| `ListForProjectAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<ProjectRoleAssignment>>` |
| `Add` | `ProjectRoleAssignment assignment` | `void` |
| `Remove` | `ProjectRoleAssignment assignment` | `void` |
| `HasRevealGrantAsync` | `Guid projectId`, `ProjectRole role`, `CancellationToken ct` | `Task<bool>` |
| `ListRevealGrantsAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<ProjectRole>>` |
| `SetRevealGrantAsync` | `Guid projectId`, `ProjectRole role`, `bool granted`, `CancellationToken ct` | `Task` |

# 3. IIdentityProviderRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid providerId`, `CancellationToken ct` | `Task<IdentityProvider?>` |
| `ListAsync` | `CancellationToken ct` | `Task<IReadOnlyList<IdentityProvider>>` |
| `Add` | `IdentityProvider provider` | `void` |
| `Remove` | `IdentityProvider provider` | `void` |

# 4. IOneTimeLinkRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `FindByHashAsync` | `byte[] tokenHash`, `CancellationToken ct` | `Task<OneTimeLink?>` |
| `RemoveUnusedAsync` | `Guid userId`, `CancellationToken ct` | `Task` |
| `Add` | `OneTimeLink link` | `void` |

# 5. Records

| Record | Properties |
| --- | --- |
| `UserAccount` | `Guid Id`, `string Email`, `string DisplayName`, `bool IsInstanceAdmin`, `bool IsDisabled`, `bool IsLocked`, `bool HasPassword`, `bool HasTotp`, `IReadOnlyList<Guid> ProviderIds`, `string SecurityStamp` |
| `PasswordCheck` | `bool Succeeded`, `UserAccount? User` |
