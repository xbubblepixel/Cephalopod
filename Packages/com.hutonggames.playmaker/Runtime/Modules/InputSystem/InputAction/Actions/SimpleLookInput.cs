#if ENABLE_INPUT_SYSTEM && UNITY_INPUT_SYSTEM

using UnityEngine;
using UnityEngine.InputSystem;

namespace HutongGames.PlayMaker.Actions
{
    internal static class SimpleLookInput
    {
        public const string SensitivityTooltip =
            "At 1, each unit of pointer delta turns this axis one degree and a fully deflected stick turns it 60 degrees per second.";

        // Preserve the original stick sensitivity at 60 FPS.
        private const float StickDegreesPerSecond = 60f;

        public static Vector2 ReadDelta(InputAction action, float deltaTime)
        {
            var input = action.ReadValue<Vector2>();
            if (action.activeControl?.device is Gamepad or Joystick)
            {
                input *= StickDegreesPerSecond * deltaTime;
            }

            return input;
        }
    }
}

#endif
