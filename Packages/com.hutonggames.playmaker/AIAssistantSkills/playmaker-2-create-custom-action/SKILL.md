---
name: "playmaker-2-create-custom-action"
description: "Use this skill whenever a Unity user asks to make or adapt a project-owned PlayMaker 2 C# action, such as 'wrap my component', 'check a condition', or 'tween this property'. Check the installed PlayMaker package metadata if the version is uncertain. FSM editing and ordinary MonoBehaviours have separate workflows."
metadata:
  asset: "PlayMaker 2"
  publisher: "Hutong Games"
  asset-version: "2.0.2"
  skill-version: "1.3.0"
  unity: "2022.3+"
  package: "com.hutonggames.playmaker"
  documentation-url: "https://hutonggames.com/playmaker/docs/welcome/"
  last-verified: "2026-11-22"
---

# Create a PlayMaker 2 Custom Action

Write a project-owned C# action with bindable parameters, the requested timing, and a readable Action Browser summary. This experimental skill uses the public API in the installed PlayMaker 2 DLL package.

## When to use this skill

Use it for an explicit custom-action request, even when PlayMaker ships a similar action. For a wrapper around a project component, read that component's actual API. For an existing custom action, preserve its location, namespace and serialized fields where the request allows.

## Prerequisites

- When this skill is in the installed package, `../../package.json` relative to this file identifies PlayMaker and its version. For a copied skill, check `Packages/manifest.json` or the installed package metadata for `com.hutonggames.playmaker`. A non-UPM installation can be identified by `HutongGames.PlayMaker.BaseAction` and the Var/Ref types in the runtime assembly or its XML. If PM2 is missing, report the installation requirement.
- For a new action, honor the requested path and namespace. Resolve any unspecified value from the project convention or read `_customActionsPath` and `_customNamespace` together from `ProjectSettings/PlayMaker/PlayMakerSettings.asset`. Their defaults are `Assets/PlayMaker/CustomActions` and `MyNamespace`. Use one matching class and filename in a runtime folder under `Assets`.
- Use the pattern below directly for standard operations. Unity project compilation checks the action against the installed runtime API. An editor command tool can have a different set of assembly references.

## Quick start

This one-shot action accepts constants or variables and writes to a Float variable. Substitute the configured namespace. Use the project's category or `"Custom"` for an ordinary new action.

```csharp
using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace MyNamespace
{
    [Serializable]
    [ActionCategory("Custom")]
    [ActionDescription("Add an offset to a value and store the result.")]
    public sealed class CustomOffsetFloat : BaseAction
    {
        [Tooltip("Input value or variable.")]
        [SerializeField] private FloatVar _input;

        [Tooltip("Offset to add.")]
        [SerializeField, DefaultValue(1f)] private FloatVar _offset;

        [Tooltip("Variable that receives the result.")]
        [SerializeField, WriteOnly] private FloatRef _result;

        public override bool CanExecute() =>
            CheckParameters(_input, _offset, _result);

        public override void Execute() =>
            _result.Value = _input.Value + _offset.Value;

        public override string GetSummary() =>
            "Add {_offset} to {_input} -> {_result}";
    }
}
```

## Workflows

### Workflow: Write a value or component action

1. Use a `Var` for a constant-or-variable input and a `Ref` for a variable to update. A `TransformVar` suffices to move a referenced transform. Mark a store-only output `[WriteOnly]`. For optional storage, add `[OptionalField]` and guard the write with `IsAssigned`.
2. Check required inputs and outputs in `CanExecute()`. For an operation that accepts null, check the assignment separately. Use `ErrorCheck()` for invalid configurations and set `ErrorMessage` when rejecting a runtime value in `CanExecute()`. Variables can change between executions.
3. Implement the operation in `Execute()`. The default `UpdateMode.Update` runs once on state entry and finishes automatically. For repeated work, set `DefaultUpdateMode` to `UpdateMode.UpdateEveryFrame`, or `UpdateMode.FixedUpdateEveryFrame` for physics. For a rate, expose `CanUsePerSecond => true` and multiply by `PerSecond`.
4. For a finite effect that needs repeated updates, default to `UpdateMode.UpdateEveryFrame` and override `RequiredUpdateModes => UpdateMode.EveryFrame` and `CanFinish => true`. Reset elapsed time and capture the target in `OnStart()`. Accumulate `DeltaTime` or `UnscaledDeltaTime` in `Execute()`, apply the final value before `Finish()`, and restore temporary changes in `OnStop()` when appropriate.
5. Return a summary template with exact serialized field names, including underscores. Use `{_result}` for a required output, `{_optionalResult:output}` for optional storage, and `{PerSecond}` when applicable.

### Workflow: Branch on a condition

Derive from `BaseTrueFalseAction` to store a Boolean before sending the selected event. Implement the test and branch descriptions. The base owns the two optional events, result and no-output validation. [Condition example](references/condition-actions.md)

### Workflow: Tween a component property

Use `BaseTweenAction` for standard easing, duration or speed, looping and completion. Capture endpoints on entry and apply the eased value after the base update. For target selection, interpolation and Play Mode checks, use the [component tween example](references/tween-actions.md).

## Verification

Let Unity compile the script. For a self-contained value or event action with known fields, run an assertion directly through an available Unity editor execution tool in Edit Mode. Adapt this call to the class and fields just written. Here the omitted `_offset` exercises its default of `1`.

```csharp
UnityEngine.Debug.Log(HutongGames.PlayMaker.Editor.ActionTestHelper.Run(@"{
  ""actionType"": ""MyNamespace.CustomOffsetFloat"",
  ""parameters"": [
    { ""field"": ""_input"", ""mode"": ""constant"", ""value"": ""2"" },
    { ""field"": ""_result"", ""mode"": ""variable"", ""variable"": ""Result"", ""value"": ""0"" }
  ],
  ""steps"": [{ ""operation"": ""start"", ""expect"": [{ ""variable"": ""Result"", ""value"": ""3"" }] }]
}"));
```

`Passed` confirms the listed assertions. `Observed` means the run had no assertions. On `Failed`, read `errors` and failed `checks`. Use the [testing reference](references/testing-actions.md) for unknown fields, variable changes, re-entry or result ordering at an event destination.

Use a Play Mode fixture for elapsed time, physics, component references or nested blocks. When Unity or the relevant tool is unavailable, give concrete inputs and expected outcomes. Report the script path, parameters and timing, plus which compilation, behavior and Action Browser checks actually ran. In `PlayMaker > Action Browser`, check the category, defaults, and rendered summary when accessible.

## API quick reference

| Type | Purpose |
| --- | --- |
| `HutongGames.PlayMaker.BaseAction` | Standard action lifecycle, parameter checks, update modes and summaries. |
| `HutongGames.PlayMaker.Actions.BaseTrueFalseAction` | Inherited `TrueEvent`, `FalseEvent` and `StoreResult`. |
| `HutongGames.PlayMaker.Actions.BaseTweenAction` | Progress, easing, update, loop and event blocks. |
| `HutongGames.PlayMaker.Editor.ActionTestHelper` | `Run(requestJson)` checks behavior. `Describe(actionType)` lists fields when discovery is needed. |

## Common issues

- If the action fails project compilation, check the Unity diagnostic. An action in an assembly with explicit references needs the PM2 runtime DLL and the assembly containing any wrapped component. Consult the installed API or assembly XML for a version mismatch.
- If only the editor tool cannot compile the helper call, retain its diagnostic. Use a documented compilation-reference option for `PlayMaker.Editor.dll` once if available. If the call remains unavailable or the tool rejects it, use the manual check. Keep editor dependencies out of the runtime action and avoid reflection probes or replacement runners.

## Boundaries

Keep customer scripts compatible with their Unity version and outside the installed package and `Editor` folders. Use a disposable FSM for verification. Production FSM editing and changes to bundled PlayMaker code are separate tasks.
