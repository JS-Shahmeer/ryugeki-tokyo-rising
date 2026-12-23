using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Ryugeki.Controls
{
    /// <summary>
    /// Base for on-screen controls. Each control follows the one finger that pressed it, so
    /// several can be used at the same time.
    /// </summary>
    public abstract class TouchControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const int NoPointer = int.MinValue;

        private int activePointer = NoPointer;
        private InputButtons held;
        private InputButtons pressedSinceRead;

        /// <summary>What is held, plus anything tapped since the last read, so quick taps count.</summary>
        public InputButtons ReadFrame()
        {
            // If the app loses focus mid-press, the finger-up event may never arrive.
            if (activePointer != NoPointer && !IsAnythingPressingTheScreen()) Release();

            InputButtons result = held | pressedSinceRead;
            pressedSinceRead = InputButtons.None;
            return result;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // The newest finger takes over, so a lost finger-up event can never block the control.
            activePointer = eventData.pointerId;
            OnTouch(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (IsActivePointer(eventData)) Release();
        }

        protected bool IsActivePointer(PointerEventData eventData) => eventData.pointerId == activePointer;

        protected void SetHeld(InputButtons buttons)
        {
            held = buttons;
            pressedSinceRead |= buttons;
        }

        protected abstract void OnTouch(PointerEventData eventData);

        protected virtual void OnReleased() { }

        // Switching to another app can swallow the finger-up event, so let go here too.
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) Release();
        }

        private void OnDisable() => Release();

        private static bool IsAnythingPressingTheScreen()
        {
            if (Mouse.current != null && Mouse.current.leftButton.isPressed) return true;
            if (Pen.current != null && Pen.current.tip.isPressed) return true;

            Touchscreen screen = Touchscreen.current;
            if (screen == null) return false;
            for (int i = 0; i < screen.touches.Count; i++)
                if (screen.touches[i].press.isPressed) return true;
            return false;
        }

        private void Release()
        {
            activePointer = NoPointer;
            held = InputButtons.None;
            OnReleased();
        }
    }
}
