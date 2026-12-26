# Hardening pass

Go through once before 1.0.

# 1. Secrets

- [ ] Search logs, traces, audit rows, webhooks and cache for a known secret after a full test run
- [ ] Every caller of `SecretValue.Expose()` is on purpose

# 2. Access

- [ ] Each management route, called by each role, gives the expected status
- [ ] Each route with an id refuses an id from another project
- [ ] A disabled user and a revoked token stop working within a minute

# 3. Web

- [ ] Headers and CSP as in design 9.5
- [ ] Antiforgery on every unsafe management route
- [ ] Rate limits answer 429 with `Retry-After`

# 4. Containers

- [ ] Non-root, read-only file system, no capabilities
- [ ] The [sandbox tests](../09-sandbox/security-tests.md) pass on the release image

# 5. Recovery

- [ ] Restore from a backup of database and master key
- [ ] Rotate the master key on a running system
- [ ] Upgrade from the previous version while clients are connected
