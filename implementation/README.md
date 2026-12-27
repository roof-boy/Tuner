# Tuner implementation spec

Start here. Every file is short and covers one thing.

> Temporary folder. Delete `implementation/` when 1.0 ships. Anything worth keeping moves to `docs/adr/` first (last step of [M10](milestones/m10-release.md)).

**How to use it:** open the current milestone, take the next unticked step, follow its link.

## Milestones

| # | Result when done |
| --- | --- |
| [M0](milestones/m00-foundations.md) | Empty server runs, with transactions, outbox and architecture tests |
| [M1](milestones/m01-people-and-projects.md) | An admin signs in and creates projects and environments |
| [M2](milestones/m02-config-core.md) | Schemas, blocks, publish, undo, redo, restore |
| [M3](milestones/m03-delivery-and-dotnet-sdk.md) | A .NET service reads config and hears about changes |
| [M4](milestones/m04-dashboard.md) | All of the above from the browser |
| [M5](milestones/m05-approvals.md) | Review and break glass on protected environments |
| [M6](milestones/m06-shadows.md) | Shadow configs on a share of instances |
| [M7](milestones/m07-dynamic-sources.md) | HTTP, SQL, reference and script sources |
| [M8](milestones/m08-integrations.md) | Webhooks, OIDC, cloud keys, external secret stores |
| [M9](milestones/m09-more-sdks.md) | TypeScript and Python SDKs |
| [M10](milestones/m10-release.md) | Helm, load test, hardening, 1.0 |

## Read once before coding

- [conventions.md](conventions.md): rules every class follows, so the other files don't repeat them. Section 8 explains the signatures
- Files named `types`, `internals` and `…signatures` are for looking things up. No need to read them through
- [decisions.md](decisions.md): where this spec fills a gap in the technical design

## Subsystems

| Folder | What it is |
| --- | --- |
| [00-foundations](00-foundations/README.md) | Shared kernel, unit of work, outbox, host |
| [01-audit](01-audit/README.md) | Audit log |
| [02-secrets](02-secrets/README.md) | Encryption, master key, external stores |
| [03-identity](03-identity/README.md) | Users, sign-in, roles |
| [04-projects](04-projects/README.md) | Projects and environments |
| [05-tokens](05-tokens/README.md) | API tokens |
| [06-schemas](06-schemas/README.md) | Schemas and validation |
| [07-config-store](07-config-store/README.md) | Blocks and versions |
| [08-sources](08-sources/README.md) | Dynamic sources |
| [09-sandbox](09-sandbox/README.md) | Script sandbox process |
| [10-shadows](10-shadows/README.md) | Shadow configs |
| [11-approvals](11-approvals/README.md) | The single write entry point |
| [12-delivery](12-delivery/README.md) | Delivery API and live channel |
| [13-webhooks](13-webhooks/README.md) | Webhooks |
| [14-dashboard-server](14-dashboard-server/README.md) | Alerts, home, preferences |
| [15-dashboard-app](15-dashboard-app/README.md) | Blazor app |
| [16-sdks](16-sdks/README.md) | .NET, TypeScript, Python, conformance |
| [17-operations](17-operations/README.md) | Compose, Helm, telemetry, CI, release |

## Sources of truth

1. *What* Tuner does: [product spec](https://claude.ai/artifact/GCBbAMA5HuqeSFvvXXLuNM)
2. *How* it is built: [technical design](https://claude.ai/artifact/JMZ5YhhokR77UCF4M2HZsQ)
3. *In which steps*: this folder

