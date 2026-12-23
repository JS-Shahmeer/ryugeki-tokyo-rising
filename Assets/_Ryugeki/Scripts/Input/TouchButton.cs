using UnityEngine;
using UnityEngine.EventSystems;

namespace Ryugeki.Controls
{
    /// <summary>An on-screen button that holds one input while it is pressed.</summary>
    public sealed class TouchButton : TouchControl
    {
        [SerializeField] private InputButtons button = InputButtons.Dash;

        protected override void OnTouch(PointerEventData eventData)
        {
            SetHeld(button);
            transform.localScale = Vector3.one * 0.95f;
        }

        protected override void OnReleased() => transform.localScale = Vector3.one;
    }
}
