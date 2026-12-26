# Projects and environments

| Page | Route | Shows |
| --- | --- | --- |
| `ProjectListPage` | `/projects` | my projects with my role |
| `EnvironmentPage` | `/p/{project}/{env}` | blocks, kind, live version, inherited or own, shadow badge |
| `ProjectSettingsPage` | `/p/{project}/settings` | name, versions to keep, environments |

# 1. CreateEnvironmentDialog

- Choice of empty, copy or inherit, with one line explaining each.
- Inherit should only offer parents that don't inherit themselves.
- After a copy, should list dynamic blocks that still need a source.

# 2. ApprovalSettings

- Switch for approval, and the reviewer role.
- Should warn when nobody but the current user could review.

# 3. RegisterBlockDialog

- Name, schema, static or dynamic.

