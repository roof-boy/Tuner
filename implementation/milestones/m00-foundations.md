# M0 Foundations

**Goal:** an empty server that starts, migrates, and proves the transaction and outbox plumbing.

## Steps

- [ ] 1. [Create the solution and projects](../00-foundations/solution-setup.md)
- [ ] 2. [Shared kernel](../00-foundations/shared-kernel.md)
- [ ] 3. [Application.Common contracts](../00-foundations/application-common.md)
- [ ] 4. [Module DbContext base and migrations](../00-foundations/persistence.md)
- [ ] 5. [Unit of work](../00-foundations/unit-of-work.md)
- [ ] 6. [Outbox writer and dispatcher](../00-foundations/outbox.md)
- [ ] 7. [Change bus and leases](../00-foundations/bus-and-leases.md)
- [ ] 8. [API host](../00-foundations/api-host.md)
- [ ] 9. [Architecture tests](../00-foundations/architecture-tests.md)
- [ ] 10. [CI workflow](../17-operations/ci-and-release.md), only `ci.yml`

## Done when

- `dotnet run` on the AppHost starts the server, PostgreSQL and Valkey
- A test operation commits a row and its outbox message together, and a failing one leaves neither
- The dispatcher delivers that message to a test consumer exactly once

