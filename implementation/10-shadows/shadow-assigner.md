# IShadowAssigner

Request and result types: [types](types.md).

Decides which version an instance gets. No database, no clock.

# 1. Register IShadowAssigner

| Method | Parameters | Returns |
| --- | --- | --- |
| `Assign` | `IReadOnlyList<RunningShadow> shadows`, `Guid blockId`, `string? instanceId` | `ShadowAssignment?` |

# 2. Implement IShadowAssigner

## 2.1 Assign

1. No instance id: none.
2. If a **block** shadow covers the block, use only that one. If the instance isn't in its group, it gets live, even when it is in the project shadow.
3. Otherwise use the **project** shadow, if it has a candidate for the block.
4. The instance is in the group when it is pinned, or when its bucket is below `percentage × 100`.

**Bucket:** `SHA-256(shadowId + instanceId)`, first 8 bytes as an unsigned big-endian number, modulo 10,000. Shadow id as lower-case text with dashes.

# 3. Tests

- Fixed examples for the bucket, so it can never change by accident
- Going from 10% to 60% only adds instances, over 10,000 ids
- Block shadow beats project shadow, both for members and non-members

