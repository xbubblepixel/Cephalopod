# Test a custom action

After Unity compiles the action, `HutongGames.PlayMaker.Editor.ActionTestHelper.Run(string requestJson)` exercises it in an Edit Mode preview scene through the FSM lifecycle. Each call creates and cleans up its own fixture. For a class and fields you just wrote, send the assertion directly. The quick start in the skill tests a single calculation.

The helper supports `Update` and `UpdateEveryFrame`, top-level Float, Double, Integer, Long, Bool, String and concrete enums, variable bindings and local events. It sends explicit Update ticks. Use Play Mode for elapsed time, physics, coroutines, other phases, scene or asset references and nested action blocks. The preview scene executes the action's own side effects, so use a self-contained operation.

## Discover unfamiliar fields

Use `Describe` when the exact field names or an installed action's parameter metadata are unknown.

```csharp
UnityEngine.Debug.Log(HutongGames.PlayMaker.Editor.ActionTestHelper.Describe("MyNamespace.CustomOffsetFloat"));
```

`parameters` lists field names, types, optional flags and assignment modes. An advertised mode still requires a supported value type. Use a fully qualified class name when short names collide.

## Check one-shot behavior and re-entry

Bind the input to a variable so the same fixture can check entry, an update and re-entry. Omitting `_offset` uses its editor default of `1`. The numeric and Boolean values in request data are invariant-culture **strings**. The doubled quotes below are C# verbatim-string escapes.

```csharp
UnityEngine.Debug.Log(HutongGames.PlayMaker.Editor.ActionTestHelper.Run(@"{
  ""actionType"": ""MyNamespace.CustomOffsetFloat"",
  ""parameters"": [
    { ""field"": ""_input"", ""mode"": ""variable"", ""variable"": ""Input"", ""value"": ""2"" },
    { ""field"": ""_result"", ""mode"": ""variable"", ""variable"": ""Result"", ""value"": ""0"" }
  ],
  ""steps"": [
    { ""operation"": ""start"", ""expect"": [{ ""variable"": ""Result"", ""value"": ""3"" }] },
    { ""operation"": ""setVariable"", ""variable"": ""Input"", ""value"": ""5"" },
    { ""operation"": ""update"", ""expect"": [{ ""variable"": ""Result"", ""value"": ""3"" }] },
    { ""operation"": ""reenter"", ""expect"": [{ ""variable"": ""Result"", ""value"": ""6"" }] }
  ]
}"));
```

For a repeating case, set the root `updateMode` to `UpdateEveryFrame` and expect `6` at the update step. Leave it out to exercise the action's declared default.

## Check both event destinations in one run

This example uses the condition recipe's strict greater-than test. Start above the threshold, then re-enter at equality. `expectOnEntry` reads the stored value when the destination is entered. Starting with the opposite result on each branch detects a late or missing write.

```csharp
UnityEngine.Debug.Log(HutongGames.PlayMaker.Editor.ActionTestHelper.Run(@"{
  ""actionType"": ""MyNamespace.CheckCustomThreshold"",
  ""parameters"": [
    { ""field"": ""_value"", ""mode"": ""variable"", ""variable"": ""Input"", ""value"": ""3"" },
    { ""field"": ""_threshold"", ""mode"": ""constant"", ""value"": ""2"" },
    { ""field"": ""StoreResult"", ""mode"": ""variable"", ""variable"": ""Result"", ""value"": ""false"" },
    { ""field"": ""TrueEvent"", ""mode"": ""event"", ""value"": ""TRUE"" },
    { ""field"": ""FalseEvent"", ""mode"": ""event"", ""value"": ""FALSE"" }
  ],
  ""steps"": [
    { ""operation"": ""start"", ""expectState"": ""TRUE"",
      ""expectOnEntry"": [{ ""variable"": ""Result"", ""value"": ""true"" }] },
    { ""operation"": ""setVariable"", ""variable"": ""Input"", ""value"": ""2"" },
    { ""operation"": ""reenter"", ""expectState"": ""FALSE"",
      ""expectOnEntry"": [{ ""variable"": ""Result"", ""value"": ""false"" }] }
  ]
}"));
```

## Request fields

Supply `actionType`, `steps`, and any `parameters` to change. Fields omitted from `parameters` keep their defaults. Configure each exact field once.

| Parameter mode | Fields after `field` and `mode` | Effect |
| --- | --- | --- |
| `constant` | `value` | Set a Var or supported plain field. A Ref-only field requires a variable. |
| `variable` | `variable`, `value` | Bind a local variable with that name and initial value. Reuse a name when type and initial value agree. |
| `none` | | Clear a Var, Ref or EventRef. |
| `event` | `value` | Create a local event and destination with this unique name. `Action` and `Idle` are reserved. |

| Step | Effect |
| --- | --- |
| `validate` | Inspect `CanExecute()` and `ErrorCheck()`. Use `"expectValidation":"invalid"` for missing outputs or invalid bounds. |
| `start` | Initialize and enter the action state once. Invalid initial configurations fail before execution. |
| `setVariable` | Set an existing `variable` to `value` without advancing the FSM. |
| `update` | After start, send 1 to 10 `ticks`. The default is 1. |
| `reenter` | After start, move through Idle and back to the action state with the current values. |

Up to 32 steps fit in one run. Use a fresh call for different parameter bindings, events or update modes. Assertions can check `expectState`, `expectValidation` (`valid` or `invalid`), `expect` for variables after the step, or `expectOnEntry` for variables on arrival at a **new** destination during that step. Float and Double comparisons use absolute tolerances of 0.00001 and 0.0000001 respectively.

## Interpret the report

- `Passed` confirms all listed assertions and no captured errors. `Failed` identifies setup, execution or assertion failures in `errors` and `checks`. Report relevant `warnings` separately.
- `Observed` means the run had no assertions. `Described` confirms field discovery. `summary` contains the raw template. Use the Action Browser to verify rendering.
- `observations` records values, state, validation and finished status after each step. `transitions` records destination-entry values. A `validate` step exercises configuration checks. Runtime handling of values that become invalid while playing needs its own behavior check.

The DLL distribution exposes the helper in `PlayMaker.Editor.dll` (assembly name `PlayMaker.Editor`). If the editor tool lacks that compilation reference, follow the skill's Common issues guidance and report compilation and behavior verification separately.
