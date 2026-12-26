# Tuner.Schemas.Rules signatures

# 1. Records and enums

| Record | Properties |
| --- | --- |
| `SchemaDefinition` | `IReadOnlyList<FieldDefinition> Fields`, `IReadOnlyList<CrossFieldRule> CrossFieldRules` |
| `FieldDefinition` | `Guid Id`, `string Name`, `FieldType Type`, `string? Description`, `JsonNode? Default`, `bool Required`, `bool Secret`, `IReadOnlyList<FieldRule> Rules` |
| `FieldType` | `FieldKind Kind`, `FieldType? ItemType = null`, `IReadOnlyList<FieldDefinition>? Fields = null`, `IReadOnlyList<string>? EnumValues = null` |

| Enum | Values |
| --- | --- |
| `FieldKind` | `String`, `Integer`, `Decimal`, `Boolean`, `Enum`, `Duration`, `Url`, `List`, `Object` |

| Record | Properties |
| --- | --- |
| `CrossFieldRule` | `string LeftField`, `ComparisonOperator Operator`, `string RightField`, `string Message` |

| Enum | Values |
| --- | --- |
| `ComparisonOperator` | `Equal`, `NotEqual`, `Less`, `LessOrEqual`, `Greater`, `GreaterOrEqual` |

# 2. Field rules

| Record | Properties |
| --- | --- |
| `FieldRule` *(abstract)* | none |
| `RangeRule` : `FieldRule` | `JsonNode? Min`, `JsonNode? Max` |
| `LengthRule` : `FieldRule` | `int? Min`, `int? Max` |
| `PatternRule` : `FieldRule` | `string Pattern` |
| `AllowedValuesRule` : `FieldRule` | `IReadOnlyList<JsonNode> Values` |
| `ItemCountRule` : `FieldRule` | `int? Min`, `int? Max` |

# 3. Checks

| Record | Properties |
| --- | --- |
| `CheckOptions` | `IReadOnlySet<string> AllowMissing`, `bool Partial = false` |

# 4. ValueChecker

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Check` *(static)* | `SchemaDefinition definition`, `JsonObject values`, `CheckOptions options` | `IReadOnlyList<FieldError>` |

# 5. DefinitionChecker

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Check` *(static)* | `SchemaDefinition definition` | `IReadOnlyList<FieldError>` |

# 6. Defaults

`public static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Fill` *(static)* | `SchemaDefinition definition`, `JsonObject values` | `JsonObject` |

# 7. Migrations

| Record | Properties |
| --- | --- |
| `FieldMigration` | `Guid FieldId`, `FieldMigrationKind Kind`, `Guid? TargetFieldId = null`, `JsonNode? Fallback = null` |

| Enum | Values |
| --- | --- |
| `FieldMigrationKind` | `Rename`, `Convert`, `ApplyDefault`, `Drop` |
