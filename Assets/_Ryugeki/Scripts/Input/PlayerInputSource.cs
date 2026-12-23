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

        // The order matches the binding lists below.
        private static readonly InputButtons[] Buttons =
        {
            InputButtons.Dash, InputButtons.LeftPunch, InputButtons.RightPunch,
            InputButtons.LeftKick, InputButtons.RightKick
        };

        private static readonly string[] PlayerOneKeys =
        {
            "<Keyboard>/leftShift", "<Keyboard>/u", "<Keyboard>/i", "<Keyboard>/j", "<Keyboard>/k"
        };

        private static readonly string[] PlayerOneGamepad =
        {
            "<Gamepad>/rightShoulder", "<Gamepad>/buttonWest", "<Gamepad>/buttonNorth",
            "<Gamepad>/buttonSouth", "<Gamepad>/buttonEast"
        };

        private static readonly string[] PlayerTwoKeys =
        {
            "<Keyboard>/rightShift", "<Keyboard>/numpad4", "<Keyboard>/numpad5",
            "<Keyboard>/numpad1", "<Keyboard>/numpad2"
        };

        [Tooltip("On: WASD, U I J K, Left Shift, gamepad and touch. Off: arrow keys, numpad and Right Shift.")]
        [SerializeField] private bool isPlayerOne = true;

        [SerializeField] private TouchControl[] touchControls = System.Array.Empty<TouchControl>();

        private InputAction moveAction;
        private InputAction[] buttonActions;
        private InputButtons held;
        private InputButtons sinceLastTick;

        private void Awake()
        {
            moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");

            // mode=1 means digital: every key counts fully, also on diagonals.
            if (isPlayerOne)
            {
                moveAction.AddCompositeBinding("2DVector(mode=1)")
                    .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
                moveAction.AddBinding("<Gamepad>/leftStick");
                moveAction.AddBinding("<Gamepad>/dpad");
            }
            else
            {
                moveAction.AddCompositeBinding("2DVector(mode=1)")
                    .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            }

            string[] keys = isPlayerOne ? PlayerOneKeys : PlayerTwoKeys;
            buttonActions = new InputAction[Buttons.Length];
            for (int i = 0; i < Buttons.Length; i++)
            {
                buttonActions[i] = new InputAction(Buttons[i].ToString(), InputActionType.Button, keys[i]);
                if (isPlayerOne) buttonActions[i].AddBinding(PlayerOneGamepad[i]);
            }
        }

        private void OnEnable()
        {
            moveAction.Enable();
            foreach (InputAction action in buttonActions) action.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            foreach (InputAction action in buttonActions) action.Disable();
            held = sinceLastTick = InputButtons.None;
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            foreach (InputAction action in buttonActions) action.Dispose();
        }

        private void Update()
        {
            held = DirectionInput.FromVector(moveAction.ReadValue<Vector2>(), StickDeadZone);
            for (int i = 0; i < buttonActions.Length; i++)
                if (buttonActions[i].IsPressed() || buttonActions[i].WasPressedThisFrame()) held |= Buttons[i];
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
