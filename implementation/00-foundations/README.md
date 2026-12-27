# Foundations

Milestone [M0](../milestones/m00-foundations.md). Shared code that every module stands on.

| File | Builds |
| --- | --- |
| [solution-setup](solution-setup.md) | Repository, projects, package versions |
| [shared-kernel](shared-kernel.md) | `Result`, `Error`, `Entity`, `AggregateRoot` |
| [application-common](application-common.md) | Contracts that Application layers use |
| [persistence](persistence.md) | DbContext base, migrations |
| [unit-of-work](unit-of-work.md) | `IUnitOfWork` |
| [outbox](outbox.md) | Outbox table, dispatcher, reader |
| [bus-and-leases](bus-and-leases.md) | `IChangeBus`, `ILeaseManager` |
| [api-host](api-host.md) | `Program.cs`, filters, Problem Details |
| [architecture-tests](architecture-tests.md) | Layer and module rules |
| [shared-kernel-signatures](shared-kernel-signatures.md) | Exact members: `Result`, `Error`, `Entity` |
| [common-signatures](common-signatures.md) | Exact members: handlers, outbox, leases, actor |
| [message-signatures](message-signatures.md) | Exact records: `ChangeNotice`, bus messages, paging, enums |
| [infrastructure-signatures](infrastructure-signatures.md) | Exact members: DbContext base, jobs, endpoint helpers |

