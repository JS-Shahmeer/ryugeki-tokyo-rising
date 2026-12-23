using UnityEngine;
using UnityEngine.EventSystems;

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
            InputButtons result = held | pressedSinceRead;
            pressedSinceRead = InputButtons.None;
            return result;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointer != NoPointer) return;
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

        private void Release()
        {
            activePointer = NoPointer;
            held = InputButtons.None;
            OnReleased();
        }
    }
}
