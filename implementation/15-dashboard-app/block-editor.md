# BlockEditor

The most important component. Draws a form from a `SchemaDefinition`.

# 1. BlockEditor

| Parameter | Type |
| --- | --- |
| `Definition` | `SchemaDefinition` |
| `Values` | `JsonObject` |
| `ValuesChanged` | `EventCallback<JsonObject>` |
| `Origins` | `IReadOnlyDictionary<string, FieldOrigin>`, by path |
| `ServerErrors` | `IReadOnlyList<FieldError>` |
| `ReadOnly` | `bool` |

- Should run `ValueChecker` while typing, with the same options as the server.
- Should match errors to fields by path.

# 2. FieldEditor

Picks a control by type:

| Type | Control |
| --- | --- |
| string, url | `FluentTextInput` |
| integer, decimal | `FluentNumberInput` |
| boolean | `FluentSwitch` |
| enum, allowed values | `FluentSelect` |
| duration | `DurationInput` (own component) |
| list | `ListEditor`, rows with add, remove, reorder |
| object | nested `FieldEditor`s, can be folded |
| secret | `SecretInput` |

# 3. SecretInput

- Shows `***`. Can replace the value, or point to an external store.
- *Reveal* only with the permission. Hides again after 30 seconds, and never enters the form's values.
- An untouched field should send `***` back.

# 4. Inherited fields

- Show the parent's value in grey with an *Override* button. Overridden fields get *Use parent's value*.
- An override in a block that only exists in the parent should first call `RegisterConfigBlockAsync`'s route.

# 5. SaveChangesDialog

- Shows the diff and a reason field.
- The button says what will happen: *Publish*, or *Request review* on a protected environment.
- M5 adds *Break glass* for Admins. M6 adds *Start as shadow*.

# 6. Tests (bUnit)

- Every type: shows, edits, shows an error
- `***` round trip

