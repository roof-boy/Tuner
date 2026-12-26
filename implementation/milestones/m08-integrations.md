# M8 Integrations

**Goal:** connect Tuner to the rest of an organization.

## Steps

- [ ] 1. [Webhooks: domain and storage](../13-webhooks/domain-and-storage.md)
- [ ] 2. [Webhooks: IWebhookService](../13-webhooks/webhook-service.md)
- [ ] 3. [Webhooks: delivery](../13-webhooks/delivery.md)
- [ ] 4. [Webhooks: endpoints](../13-webhooks/endpoints.md)
- [ ] 5. [Identity: IIdentityProviderService](../03-identity/identity-provider-service.md)
- [ ] 6. [Identity: external sign-in](../03-identity/sign-in-service.md)
- [ ] 7. [Secrets: cloud master keys and rotation](../02-secrets/master-key.md)
- [ ] 8. [Secrets: external stores](../02-secrets/secret-resolver.md)
- [ ] 9. [Webhook, OIDC and key pages](../15-dashboard-app/admin-pages.md)

## Done when

- A receiver can verify a signature with only the published rule
- A Keycloak user gets project roles from groups at sign-in
- Rotating the master key leaves every token, session and secret working

