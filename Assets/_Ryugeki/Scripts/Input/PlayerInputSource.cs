using UnityEngine;
using UnityEngine.InputSystem;

namespace Ryugeki.Controls
{
    /// <summary>
    /// Combines keyboard, gamepad and touch for one player. It runs before CombatTick
    /// (a lower number runs earlier), so each tick sees the newest input.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputSource : InputSourceBehaviour
    {
        private const float StickDeadZone = 0.4f;

        [Tooltip("On: WASD, Left Shift, gamepad and touch. Off: arrow keys and Right Shift.")]
        [SerializeField] private bool isPlayerOne = true;

        [SerializeField] private TouchControl[] touchControls = System.Array.Empty<TouchControl>();

        private InputAction moveAction;
        private InputAction dashAction;
        private InputButtons held;
        private InputButtons sinceLastTick;

        private void Awake()
        {
            moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            dashAction = new InputAction("Dash", InputActionType.Button);

            // mode=1 means digital: every key counts fully, also on diagonals.
            if (isPlayerOne)
            {
                moveAction.AddCompositeBinding("2DVector(mode=1)")
                    .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
                moveAction.AddBinding("<Gamepad>/leftStick");
                moveAction.AddBinding("<Gamepad>/dpad");
                dashAction.AddBinding("<Keyboard>/leftShift");
                dashAction.AddBinding("<Gamepad>/rightShoulder");
            }
            else
            {
                moveAction.AddCompositeBinding("2DVector(mode=1)")
                    .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
                dashAction.AddBinding("<Keyboard>/rightShift");
            }
        }

        private void OnEnable()
        {
            moveAction.Enable();
            dashAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            dashAction.Disable();
            held = sinceLastTick = InputButtons.None;
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            dashAction.Dispose();
        }

        private void Update()
        {
            held = DirectionInput.FromVector(moveAction.ReadValue<Vector2>(), StickDeadZone);
            if (dashAction.IsPressed() || dashAction.WasPressedThisFrame()) held |= InputButtons.Dash;
            for (int i = 0; i < touchControls.Length; i++) held |= touchControls[i].ReadFrame();

            // A frame can pass without a combat tick. Remember presses, so none are lost.
            sinceLastTick |= held;
        }

        public override InputButtons ReadTick()
        {
            InputButtons result = sinceLastTick;
            sinceLastTick = held;
            return result;
        }
    }
}
