# Tuner.Schemas.Rules

Exact signatures: [rules-signatures](rules-signatures.md).

Folder `src/Dashboard/Tuner.Schemas.Rules`. No server dependencies, because it also runs in the browser.

# 1. SchemaDefinition

| Type | Holds |
| --- | --- |
| `SchemaDefinition` | fields, cross-field rules |
| `FieldDefinition` | id, name, type, description, default, required, secret, rules |
| `FieldType` | string, integer, decimal, boolean, enum, duration, url, list (with item type), object (with fields) |
| `CrossFieldRule` | left field, operator (`=`, `!=`, `<`, `<=`, `>`, `>=`), right field, message |

- The field `id` stays the same when a field is renamed. That is how a rename is told apart from remove plus add.
- Durations are written like .NET `TimeSpan`: `00:00:05`.

# 2. Field rules

| Rule | For |
| --- | --- |
| `RangeRule` | integer, decimal, duration |
| `LengthRule` | string |
| `PatternRule` | string |
| `AllowedValuesRule` | string, integer, decimal |
| `ItemCountRule` | list |

- `Pattern` should use `RegexOptions.NonBacktracking`, so no pattern can hang the server.

# 3. ValueChecker

| Method | Parameters | Returns |
| --- | --- | --- |
| `Check` | `SchemaDefinition definition`, `JsonObject values`, `CheckOptions options` | `IReadOnlyList<FieldError>` |

- Should report every error, not stop at the first.
- Should refuse unknown fields.
- Paths look like `retry.delays[2]`.
- Options: `AllowMissing` (names of fields that come from a parent or a source) and `Partial` (overrides only).
- Secret fields can hold plain text, a secret reference, or `***`. Rules can only be checked on plain text.
- Cross-field rules should be skipped when either side is missing or secret.

# 4. DefinitionChecker

`Check(definition)` finds mistakes in the schema itself:

- Duplicate names (without case), more than 5 levels, defaults that break their own rules
- Rules that don't fit the type, cross-field rules on different types
- A secret field with a default, or a secret inside a list

# 5. Defaults

`Fill(definition, values)` adds defaults for missing fields, nested ones too.

