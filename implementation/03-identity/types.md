# Identity types

# 1. Enums

| Enum | Values |
| --- | --- |
| `RoleOrigin` | `Manual`, `Group` |
| `LinkPurpose` | `Setup`, `PasswordReset` |

# 2. Requests

| Record | Properties |
| --- | --- |
| `CreateUserRequest` | `string Email`, `string DisplayName` |
| `SetUserDisabledRequest` | `Guid UserId`, `bool Disabled` |
| `SetInstanceAdminRequest` | `Guid UserId`, `bool IsInstanceAdmin` |
| `AssignRoleRequest` | `Guid ProjectId`, `Guid UserId`, `ProjectRole Role` |
| `RemoveRoleRequest` | `Guid ProjectId`, `Guid UserId` |
| `SetRevealGrantRequest` | `Guid ProjectId`, `ProjectRole Role`, `bool Granted` |
| `LocalSignInRequest` | `string Email`, `string Password` |
| `TotpSignInRequest` | `string Ticket`, `string Code`, `bool IsRecoveryCode` |
| `ExternalSignInRequest` | `Guid ProviderId`, `string Subject`, `string? Email`, `string DisplayName`, `IReadOnlyList<string> Groups` |
| `CompleteLinkRequest` | `string Token`, `string NewPassword` |
| `ChangePasswordRequest` | `string OldPassword`, `string NewPassword` |
| `ConfirmTotpRequest` | `string Code` |
| `DisableTotpRequest` | `string Password` |
| `CreateIdentityProviderRequest` | `string Name`, `Uri Authority`, `string ClientId`, `string ClientSecret`, `IReadOnlyList<string> Scopes`, `string GroupClaim` |
| `UpdateIdentityProviderRequest` | `Guid ProviderId`, `string Name`, `Uri Authority`, `string ClientId`, `string? ClientSecret`, `IReadOnlyList<string> Scopes`, `string GroupClaim`, `bool Enabled` |
| `SetGroupMappingsRequest` | `Guid ProviderId`, `IReadOnlyList<GroupMappingDto> Mappings` |

# 3. Results

| Record | Properties |
| --- | --- |
| `UserDto` | `Guid Id`, `string Email`, `string DisplayName`, `bool IsInstanceAdmin`, `bool IsDisabled`, `bool IsLocked`, `bool HasPassword`, `bool HasTotp`, `bool IsExternal` |
| `UserLinkDto` | `Guid UserId`, `string Link`, `DateTimeOffset ExpiresAt` |
| `ProjectMembersDto` | `IReadOnlyList<MemberDto> Members`, `IReadOnlyList<ProjectRole> RolesThatReveal` |
| `MemberDto` | `Guid UserId`, `string DisplayName`, `string Email`, `ProjectRole Role`, `RoleOrigin Origin` |
| `SignInOutcome` | `SignedInUser? User`, `string? TotpTicket` |
| `SignedInUser` | `Guid Id`, `string DisplayName`, `string SecurityStamp` |
| `MeDto` | `Guid Id`, `string Email`, `string DisplayName`, `bool IsInstanceAdmin`, `bool HasTotp`, `IReadOnlyList<MyRoleDto> Roles` |
| `MyRoleDto` | `Guid ProjectId`, `ProjectRole Role`, `bool CanRevealSecrets` |
| `TotpSetupDto` | `string Key`, `string OtpAuthUri` |
| `VisibleProjects` | `bool All`, `IReadOnlyList<Guid> ProjectIds` |
| `ProviderButtonDto` | `Guid Id`, `string Name` |
| `IdentityProviderDto` | `Guid Id`, `string Name`, `Uri Authority`, `string ClientId`, `IReadOnlyList<string> Scopes`, `string GroupClaim`, `bool Enabled`, `string RedirectUri`, `IReadOnlyList<GroupMappingDto> Mappings` |
| `GroupMappingDto` | `string Group`, `Guid ProjectId`, `ProjectRole Role` |

# 4. Integration events

| Record | Properties |
| --- | --- |
| `UserRoleChangedEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid UserId`, `Guid ProjectId`, `ProjectRole? Role` |
| `UserSignedInEvent` | `Guid Id`, `DateTimeOffset OccurredAt`, `Guid UserId`, `Guid? ProviderId` |
| `IdentityProvidersChangedEvent` | `Guid Id`, `DateTimeOffset OccurredAt` |
