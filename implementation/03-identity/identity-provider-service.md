# IIdentityProviderService

# 1. Register IIdentityProviderService

| Method | Takes | Returns |
| --- | --- | --- |
| `ListEnabledAsync` *(read)* | nothing | id and name, for the sign-in page |
| `ListAsync` *(read)* | nothing | full settings, secret masked |
| `CreateAsync` | name, authority, client id, client secret, scopes, group claim | provider |
| `UpdateAsync` | the same, secret optional | provider |
| `DeleteAsync` | provider id | nothing |
| `SetGroupMappingsAsync` | provider id, list of mappings | nothing |

# 2. Implement IIdentityProviderService

Calls: `IIdentityProviderRepository`, `ISecretService`, `IAuditWriter`

## 2.1 ListEnabledAsync

- Open to anyone. Should return nothing else about the provider.

## 2.2 ListAsync

- Should show the redirect address to register at the provider.

## 2.3 CreateAsync

- Should load the authority's discovery document, and refuse with a field error if that fails.
- Should require HTTPS.
- Should store the client secret with `ISecretService.ProtectAsync`.

## 2.4 UpdateAsync

- Should keep the stored secret when none is sent.

## 2.5 DeleteAsync

- Should refuse if no Instance Admin could sign in afterwards.

## 2.6 SetGroupMappingsAsync

- Should replace the whole list. Applies at each person's next sign-in.

# 3. DynamicOidcSchemes (Tuner.Api)

- Should add, change and remove OpenID Connect schemes through `IAuthenticationSchemeProvider`.
- Should refresh on every replica when a provider changes, through [`IChangeBus`](../00-foundations/bus-and-leases.md).
- Uses authorization code with PKCE.

