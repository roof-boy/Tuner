# IValueValidator

Request and result types: [types](types.md).

What other modules use to check values.

# 1. Register IValueValidator

| Method | Parameters | Returns |
| --- | --- | --- |
| `ValidateAsync` *(read)* | `Guid schemaId`, `int? version`, `JsonObject values`, `CheckOptions options`, `CancellationToken ct` | `Task<Result>` |
| `DescribeAsync` *(read)* | `Guid schemaId`, `int? version`, `CancellationToken ct` | `Task<Result<DescribedSchema>>` |

# 2. Implement IValueValidator

Calls: `ISchemaRepository`, `ValueChecker`

## 2.1 ValidateAsync

- Should use the current version when none is given.
- Should only turn `ValueChecker` errors into a `Result`. All rules stay in the shared library, so browser and server can't disagree.

## 2.2 DescribeAsync

- Used to find secret fields and defaults.

# 3. Used by

- [ConfigStore](../07-config-store/block-service-write.md) before storing
- [Sources](../08-sources/dynamic-resolver.md) after fetching

