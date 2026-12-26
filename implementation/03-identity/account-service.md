# IAccountService

For a person managing their own account.

# 1. Register IAccountService

| Method | Takes | Returns |
| --- | --- | --- |
| `CompleteLinkAsync` | link token, new password | nothing |
| `GetMeAsync` *(read)* | nothing | profile, instance role, project roles |
| `ChangePasswordAsync` | old and new password | nothing |
| `StartTotpAsync` | nothing | key and `otpauth` address |
| `ConfirmTotpAsync` | code | recovery codes |
| `DisableTotpAsync` | password | nothing |

# 2. Implement IAccountService

Calls: `IUserDirectory`, `IRoleRepository`, `IOneTimeLinkRepository`, `IAuditWriter`, `IActorContext`

## 2.1 CompleteLinkAsync

- Works for setup and reset links. No sign-in needed.
- Should give one answer for unknown, used and expired links.
- Password: at least 12 characters, no composition rules.

## 2.2 GetMeAsync

- The dashboard uses this to show or hide actions. The server still checks each one.

## 2.3 ChangePasswordAsync

- Should end all other sessions.

## 2.4 StartTotpAsync

- Should not turn TOTP on yet.

## 2.5 ConfirmTotpAsync

- Should turn it on, and return 10 recovery codes once.

## 2.6 DisableTotpAsync

- Should remove the key and all recovery codes.

