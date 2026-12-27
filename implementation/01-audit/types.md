# Audit types

# 1. Records and enums

| Record | Properties |
| --- | --- |
| `AuditRecord` | `AuditAction Action`, `AuditTarget Target`, `Guid? ProjectId = null`, `Guid? EnvironmentId = null`, `JsonNode? Before = null`, `JsonNode? After = null` |
| `AuditTarget` | `string Kind`, `string Id`, `string Name` |
| `AuditFilter` | `Guid? ProjectId`, `Guid? EnvironmentId`, `Guid? ActorId`, `AuditAction? Action`, `DateTimeOffset? From`, `DateTimeOffset? To` |
| `AuditEntryDto` | `Guid Id`, `DateTimeOffset OccurredAt`, `ActorRef Actor`, `AuditAction Action`, `AuditTarget Target`, `Guid? ProjectId`, `Guid? EnvironmentId`, `JsonNode? Before`, `JsonNode? After`, `string? SourceIp` |
| `AuditExport` | `string FileName`, `string ContentType`, `IAsyncEnumerable<string> Lines` |
| `SetAuditRetentionRequest` | `int Months` |

| Enum | Values |
| --- | --- |
| `AuditExportFormat` | `Csv`, `Json` |
| `AuditAction` | `SignInSucceeded`, `SignInFailed`, `UserCreated`, `UserDisabled`, `UserEnabled`, `UserLinkIssued`, `UserPasswordChanged`, `UserTotpChanged`, `UserInstanceAdminChanged`, `RoleAssigned`, `RoleRemoved`, `RevealGrantChanged`, `IdentityProviderCreated`, `IdentityProviderUpdated`, `IdentityProviderDeleted`, `IdentityProviderMappingsChanged`, `TokenCreated`, `TokenRotated`, `TokenRevoked`, `SchemaCreated`, `SchemaVersionPublished`, `ProjectCreated`, `ProjectUpdated`, `EnvironmentCreated`, `EnvironmentSeeded`, `EnvironmentApprovalChanged`, `BlockRegistered`, `VersionPublished`, `VersionUndone`, `VersionRedone`, `VersionRestored`, `VersionMigrated`, `VersionsCollected`, `ChangeRequestOpened`, `ChangeRequestApproved`, `ChangeRequestDenied`, `ChangeRequestRebased`, `ChangeRequestWithdrawn`, `ChangeRequestOutOfDate`, `BreakGlassUsed`, `ShadowStarted`, `ShadowResized`, `ShadowPinned`, `ShadowUnpinned`, `ShadowCommitted`, `ShadowRolledBack`, `SourceSaved`, `SourceRemoved`, `SourceTested`, `SecretRevealed`, `SecretRevealRefused`, `MasterKeyRotated`, `WebhookRegistered`, `WebhookUpdated`, `WebhookRemoved`, `WebhookSecretRotated`, `RetentionChanged`, `AuditPartitionDropped` |
