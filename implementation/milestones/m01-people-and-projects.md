# M1 People and projects

**Goal:** an admin signs in and creates projects and environments through the API.

## Steps

- [ ] 1. [Audit: domain and storage](../01-audit/storage.md)
- [ ] 2. [Audit: IAuditWriter](../01-audit/audit-writer.md)
- [ ] 3. [Audit: IAuditQueryService](../01-audit/audit-query.md)
- [ ] 4. [Secrets: domain and storage](../02-secrets/domain-and-storage.md)
- [ ] 5. [Secrets: file and environment master keys](../02-secrets/master-key.md)
- [ ] 6. [Secrets: IKeyDeriver](../02-secrets/key-deriver.md)
- [ ] 7. [Secrets: ISecretService](../02-secrets/secret-service.md)
- [ ] 8. [Identity: domain and storage](../03-identity/domain-and-storage.md)
- [ ] 9. [Identity: IAccessControl](../03-identity/access-control.md)
- [ ] 10. [Identity: IUserService](../03-identity/user-service.md)
- [ ] 11. [Identity: ISignInService](../03-identity/sign-in-service.md), local accounts only
- [ ] 12. [Identity: IAccountService](../03-identity/account-service.md)
- [ ] 13. [Projects: domain and storage](../04-projects/domain-and-storage.md)
- [ ] 14. [Projects: IProjectService](../04-projects/project-service.md)
- [ ] 15. [Projects: IEnvironmentService](../04-projects/environment-service.md)
- [ ] 16. Endpoints: [audit](../01-audit/endpoints.md), [identity](../03-identity/endpoints.md), [projects](../04-projects/endpoints.md)

## Done when

- The setup link creates the first admin, who can sign in with TOTP
- A Viewer gets 403 when creating an environment
- Every step above shows up in the audit log, failed sign-ins included

