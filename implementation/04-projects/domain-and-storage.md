# Projects domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. Project (Core)

| Member | Rules |
| --- | --- |
| `Name`, `Key`, `Description` | Key is unique in the instance and never changes |
| `VersionsToKeep` | 2 to 1000, default 50 |
| `Rename`, `SetVersionsToKeep` | |

# 2. ProjectEnvironment (Core)

Not named `Environment`, because that clashes with `System.Environment`.

| Member | Rules |
| --- | --- |
| `ProjectId`, `Name`, `Key` | Key is unique in the project |
| `ParentId` | Set at creation only. The parent must be in the same project and have no parent itself |
| `RequireApproval` | off by default |
| `ReviewerRole` | Reviewer or Admin, default Reviewer |
| `SetApprovalPolicy` | raises `ApprovalPolicyChanged` when something changed |

# 3. Repositories

| Interface | Methods |
| --- | --- |
| `IProjectRepository` | `GetAsync`, `FindByKeyAsync`, `ListAsync`, `Add` |
| `IEnvironmentRepository` | `GetAsync`, `FindByKeysAsync`, `ListAsync`, `ListChildrenAsync`, `Add` |

# 4. Tables

`projects.projects`, `projects.environments` (check: not its own parent)

# 5. Tests

- A child can't become a parent
- Keys: spaces become `-`, only `a-z 0-9 -`, up to 63 characters

