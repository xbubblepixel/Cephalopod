# True/False Actions

Use this pattern when an action's primary purpose is testing a condition. Name it `Check...` and derive from `HutongGames.PlayMaker.Actions.BaseTrueFalseAction`.

Implement `Test()`, `TrueSummary`, and `FalseSummary`. The base class already provides optional `TrueEvent`, `FalseEvent`, and `StoreResult` fields. Its `Execute()` writes an assigned `BoolRef` result before sending the chosen event. An unset event sends nothing. Do not redeclare those fields or duplicate `Execute()` just to store a result or dispatch events.

```csharp
using System;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace MyNamespace
{
    [Serializable]
    [ActionCategory("Custom")]
    [ActionDescription("Check whether a value exceeds a threshold.")]
    public sealed class CheckCustomThreshold : BaseTrueFalseAction
    {
        [Tooltip("Value or variable to test.")]
        [SerializeField] private FloatVar _value;

        [Tooltip("Threshold that the value must exceed.")]
        [SerializeField] private FloatVar _threshold;

        public override bool CanExecute() =>
            CheckParameters(_value, _threshold);

        protected override bool Test() => _value.Value > _threshold.Value;

        protected override string TrueSummary => "{_value} > {_threshold}";
        protected override string FalseSummary => "{_value} <= {_threshold}";
    }
}
```

Replace `MyNamespace` with the project's configured PlayMaker Custom namespace. The example uses the default one-shot mode. Select a repeating default only when the requested condition should be evaluated repeatedly.

Branch summaries are clause fragments: the base class adds `If` or `Check if` and the configured output tokens. Exact field names matter. Do not replace them with evaluated numbers or event names.

The base `ErrorCheck()` reports an error if both events and `StoreResult` are unassigned. Preserve that check when adding cross-field validation, for example:

```csharp
public override string ErrorCheck()
{
    var error = base.ErrorCheck();
    if (!string.IsNullOrEmpty(error)) return error;
    // Add checks for this action's own configuration here.
    return null;
}
```

An editor check is not runtime validation. If input variables can become invalid while playing, handle that in `CanExecute()` or the operation itself according to the requested semantics.

Verify a value above, equal to, and below the threshold. Test result-only, event-only, and combined configurations. With both events and storage unset, expect the configuration error rather than a successful no-op.
