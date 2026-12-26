# Identity endpoints

# 1. Open to anyone (rate limited)

| Route | Calls |
| --- | --- |
| `POST /auth/sign-in` | `ISignInService.SignInLocalAsync` |
| `POST /auth/totp` | `ISignInService.CompleteTotpAsync` |
| `GET /auth/providers` | `IIdentityProviderService.ListEnabledAsync` |
| `GET /auth/external/{providerId}` | starts the OIDC redirect |
| `POST /auth/complete-link` | `IAccountService.CompleteLinkAsync` |

# 2. Signed in

| Route | Calls |
| --- | --- |
| `POST /auth/sign-out` | clears the cookie |
| `GET /me` | `IAccountService.GetMeAsync` |
| `POST /me/password` | `IAccountService.ChangePasswordAsync` |
| `POST /me/totp` | `IAccountService.StartTotpAsync` |
| `POST /me/totp/confirm` | `IAccountService.ConfirmTotpAsync` |
| `POST /me/totp/disable` | `IAccountService.DisableTotpAsync` |

# 3. Instance Admin

| Route | Calls |
| --- | --- |
| `GET /users` | `IUserService.ListAsync` |
| `POST /users` | `IUserService.CreateAsync` |
| `POST /users/{userId}/reset-link` | `IUserService.IssueResetLinkAsync` |
| `PUT /users/{userId}/disabled` | `IUserService.SetDisabledAsync` |
| `PUT /users/{userId}/instance-admin` | `IUserService.SetInstanceAdminAsync` |
| `GET /identity-providers` | `IIdentityProviderService.ListAsync` |
| `POST /identity-providers` | `IIdentityProviderService.CreateAsync` |
| `PUT /identity-providers/{id}` | `IIdentityProviderService.UpdateAsync` |
| `DELETE /identity-providers/{id}` | `IIdentityProviderService.DeleteAsync` |
| `PUT /identity-providers/{id}/mappings` | `IIdentityProviderService.SetGroupMappingsAsync` |

# 4. Project `Admin`

| Route | Calls |
| --- | --- |
| `GET /projects/{projectId}/members` | `IUserService.ListMembersAsync` |
| `PUT /projects/{projectId}/members/{userId}` | `IUserService.AssignRoleAsync` |
| `DELETE /projects/{projectId}/members/{userId}` | `IUserService.RemoveRoleAsync` |
| `PUT /projects/{projectId}/reveal-grants/{role}` | `IUserService.SetRevealGrantAsync` |

