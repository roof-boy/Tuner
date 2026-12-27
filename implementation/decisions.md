# Decisions that fill gaps in the design

Writing the steps showed places where the design was silent or didn't work as written. Each has a default that the sub-specs already use. Change one here, then in the linked file.

# 1. Corrections to the technical design

| # | Problem | Used here | Where |
| --- | --- | --- | --- |
| C1 | Token pepper is derived from the master key. A KMS never hands that key out, and rotating it would break every token | A random **instance key**, wrapped by the master key. Pepper and cookie keys derive from it | [key-deriver](02-secrets/key-deriver.md) |
| C2 | Identity must encrypt OIDC client secrets, but sits in the same row as Secrets | Secrets gets its own row below Identity and Projects | [conventions](conventions.md) |
| C3 | Version clean-up must skip versions a shadow uses, but ConfigStore can't call Shadows | Port `IVersionPinSource` in ConfigStore, implemented by Shadows | [ports](07-config-store/ports.md) |
| C4 | `v42` alone doesn't change when a parent environment or a dynamic value changes, so clients would get a wrong 304 | An **effective version** made of several parts | [effective-version](12-delivery/effective-version.md) |
| C5 | SDKs ignore events for a version they hold. When a shadow shrinks, an instance would stay on the shadow | SDKs never ignore `shadow_*` events | [sdk protocol](16-sdks/protocol.md) |
| C6 | A failed operation rolls back, which would also lose the audit entry for a failed sign-in | `RecordDetachedAsync` writes in its own transaction | [audit-writer](01-audit/audit-writer.md) |
| C7 | A change request stores proposed values, which could hold plain secrets | Values are *prepared* first: validated, secrets swapped for references | [block-service-write](07-config-store/block-service-write.md) |
| C8 | Sample route `/blocks/{blockId}/versions` has no project for the permission filter to read | All project routes include `{projectId}` | [conventions](conventions.md) |
| C9 | The sandbox runs as a sidecar with its own network policy. Kubernetes applies policies to whole pods | The policy covers the pod; the sandbox's own address checks do the rest | [helm](17-operations/helm.md) |

# 2. Behaviour the spec leaves open

| # | Question | Default used |
| --- | --- | --- |
| B1 | Does undo create a version? | No. Undo and redo move the live pointer. Restore creates a new version |
| B2 | Does committing a shadow need a second approval? | No. The candidate was approved when the shadow started |
| B3 | Do schema changes need approval on protected environments? | No. Admin only, with a preview and an audit entry |
| B4 | Do dynamic source changes need approval? | No. Admin only, audited |
| B5 | How is the first admin created? | From an email setting, plus a one-time setup link in the server log |
| B6 | How do people reset passwords? | An Instance Admin creates a one-time link. Tuner sends no email |
| B7 | Can projects, environments and blocks be deleted? | Not in 1.0 |
| B8 | Which databases can SQL sources read? | PostgreSQL and SQL Server |
| B9 | Can an author take back a change request? | Yes, `WithdrawAsync` |
| B10 | Is an Instance Admin also Admin in every project? | Yes, except for revealing secrets |
| B11 | A change in a parent environment flows into a protected child without review. Allowed? | No. A protected environment can only inherit from a protected one |
| B12 | A block shadow is committed while a project shadow also covers that block. What then? | The block leaves the project shadow, so its old candidate can't overwrite the commit |
| B13 | Who sees repository interfaces? | Only their own module. They return internal Core types, so C# doesn't allow them to be public |
| B14 | Where do `ProjectRole` and `ActorRef` live? | In `Tuner.SharedKernel`, because several Cores need them |

# 3. Checked in December 2026

- **Prometheus exporter** for ASP.NET Core is still beta on NuGet. Following design section 14: scrape through an OpenTelemetry Collector, no `/metrics` endpoint.
- **HybridCache** does not clear the in-process cache on other servers ([docs](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid)). The bus subscriber on every replica must do it.
- **Jint** marks promises and Task interop as experimental ([package page](https://www.nuget.org/packages/Jint)). M7 starts with a spike.
- **Fluent UI Blazor** is on version 5. The dashboard files use v5 component names.

