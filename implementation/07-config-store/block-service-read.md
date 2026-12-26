# IConfigBlockService: reads

# 1. Register IConfigBlockService (part 3)

All are *read* methods.

| Method | Takes | Returns |
| --- | --- | --- |
| `ListAsync` | environment id | list of `BlockSummaryDto` |
| `GetAsync` | block id | `BlockDto` with live values and origins |
| `GetVersionAsync` | block id, version id | `BlockVersionDto` |
| `GetHistoryAsync` | block id, `PageRequest` | `Page<BlockHistoryDto>` |
| `DiffAsync` | two (block id, version id) pairs | list of field changes |
| `ResolveStaticAsync` | block id, optional version id | merged values with secret references |
| `GetEnvironmentIndexAsync` | environment id | `EnvironmentIndex` |

# 2. Implement IConfigBlockService (part 3)

Calls: `IConfigBlockRepository`, `IValueValidator`, `IEnvironmentService`

## 2.1 ListAsync

- In an inheriting environment, should include the parent's blocks, marked as inherited.

## 2.2 GetAsync

- Should return secrets as `***` with their secret id, so the dashboard can offer reveal.
- Should give each field's origin: default, inherited or own.

## 2.3 GetVersionAsync

- Masks secrets the same way.

## 2.4 GetHistoryAsync

- Should mark each version: live, can be redone, candidate, break glass.

## 2.5 DiffAsync

- Both blocks should be in the same project and use the same schema.
- Works for two versions of one block, and for one block in two environments.

## 2.6 ResolveStaticAsync

- Order: schema defaults, parent's live values, own values.
- With a version id, uses that version instead of live. Shadows need this.
- Leaves secret references as they are. [Delivery](../12-delivery/delivery-service.md) fills them in.

## 2.7 GetEnvironmentIndexAsync

- One small row per block: id, key, kind, live version, parent block and its live version.
- Loaded in one query. Delivery caches it and uses it on every request.

