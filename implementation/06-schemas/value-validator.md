# IValueValidator

What other modules use to check values.

# 1. Register IValueValidator

| Method | Takes | Returns |
| --- | --- | --- |
| `ValidateAsync` *(read)* | schema id, optional version, values, options | nothing, or `ValidationFailed` with field errors |
| `DescribeAsync` *(read)* | schema id, optional version | `SchemaDefinition` and version number |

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

