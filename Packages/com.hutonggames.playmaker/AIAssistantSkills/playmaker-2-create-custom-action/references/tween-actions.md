# Tween a Component Property

Use `HutongGames.PlayMaker.Actions.BaseTweenAction` when the user wants PlayMaker's easing, duration or speed, loop and finished-event controls. Check the requested property's getter, setter, type and range. Those determine the target wrapper and interpolation.

The example below tweens `Light.shadowStrength`, a float property, toward a configured value. Replace the component, property, wrapper, value type, distance, and interpolation for the user's request. Use the project's configured custom namespace and action path.

```csharp
using System;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace MyNamespace
{
    [Serializable]
    [ActionCategory(Category.Tween)]
    [ActionDescription("Tween a Light's shadow strength.")]
    public sealed class TweenLightShadowStrength : BaseTweenAction
    {
        [Tooltip("The Light to tween.")]
        [SerializeField] private LightVar _light;

        [Tooltip("Tween from or to the given value.")]
        [SerializeField] private TweenDirection _direction;

        [Tooltip("Shadow strength to tween from or to.")]
        [SerializeField, DefaultValue(1f), VarSlider(0, 1)]
        private FloatVar _shadowStrength;

        [NonSerialized] private float _fromValue;
        [NonSerialized] private float _toValue;

        public override bool CanExecute() =>
            CheckParameters(_light, _shadowStrength) && base.CanExecute();

        public override void OnStart()
        {
            base.OnStart();

            var current = _light.Value.shadowStrength;
            if (_direction == TweenDirection.To)
            {
                _fromValue = current;
                _toValue = _shadowStrength.Value;
            }
            else
            {
                _fromValue = _shadowStrength.Value;
                _toValue = current;
            }

            Distance = Mathf.Abs(_toValue - _fromValue);
        }

        public override void Execute()
        {
            base.Execute();
            var strength = Mathf.LerpUnclamped(_fromValue, _toValue, Easing.Evaluate(Progress));
            _light.Value.shadowStrength = Mathf.Clamp01(strength);
        }

        public override string GetSummary() =>
            "Tween {_light} shadow strength {_direction} {_shadowStrength}" + base.GetSummary();
    }
}
```

Chain `base.CanExecute()` to validate the Easing and Tween Update blocks. Call `base.OnStart()` before capturing endpoints at each entry, then set `Distance` for speed-based timing. In `Execute()`, call the base first to update `Progress`. Apply the eased value before returning. The base handles repetition, loops and non-looping completion. Append `base.GetSummary()` to include the configured timing and easing.

For a project component selected via GameObject, `HutongGames.PlayMaker.Actions.GameObjectTweenAction` already supplies the owner-default `GameObjectVar GameObject`. Resolve the typed component from `GameObject.Value` with `TryGetComponent` after checking the object is available. Set a useful `ErrorMessage` when it is missing. The action's assembly must be able to reference that component.

Built-in tweens preserve easing overshoot with `Mathf.LerpUnclamped`, `Vector2.LerpUnclamped`, `Vector3.LerpUnclamped`, `Color.LerpUnclamped` or `Quaternion.SlerpUnclamped`. For integers, round the interpolated float with `Mathf.RoundToInt`. If the property has a hard range, clamp the resulting value. Here an eased fraction of 1.25 on a tween from 0.2 to 0.8 produces 0.95, still a valid shadow strength.

## Verify in Play Mode

1. Check the target, endpoint, direction, tween blocks and rendered summary in the Action Browser.
2. On a disposable GameObject with the component and an FSM, set the value to 0.2 and tween `To` 0.8 over one second with linear easing and Loop unset. Observe an intermediate value and the endpoint. If using the finished event, read the property at destination entry and confirm it fires once.
3. Re-enter from a different value to verify endpoint capture. Exercise a missing component, speed mode, overshoot or a variable-bound endpoint when relevant. Report the values and transitions actually observed. Elapsed time and component references require a Play Mode fixture.
