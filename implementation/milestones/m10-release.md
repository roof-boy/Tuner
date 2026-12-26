# M10 Release 1.0

**Goal:** something a stranger can install and trust.

## Steps

- [ ] 1. [Telemetry and alerts](../17-operations/observability.md)
- [ ] 2. [Helm chart](../17-operations/helm.md)
- [ ] 3. [End-to-end and load tests](../17-operations/e2e-and-load.md)
- [ ] 4. [Hardening pass](../17-operations/hardening.md)
- [ ] 5. [Release workflow](../17-operations/ci-and-release.md)
- [ ] 6. Write the operator docs: install, upgrade, backup and restore, master key rotation
- [ ] 7. Move lasting decisions from [decisions.md](../decisions.md) to `docs/adr/`
- [ ] 8. Tag `server/v1.0.0`, then delete the `implementation/` folder

## Done when

- p95 of cached reads is under 50 ms and propagation under 5 s, with 900 live connections on one node
- A backup of the database and master key restores a working instance
