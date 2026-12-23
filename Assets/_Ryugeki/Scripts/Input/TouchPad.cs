using UnityEngine;
using UnityEngine.EventSystems;

namespace Ryugeki.Controls
{
    /// <summary>
    /// Basic eight-way movement pad for testing on a phone. Phase 6 replaces it with the full
    /// touch controls.
    /// </summary>
    public sealed class TouchPad : TouchControl, IInitializePotentialDragHandler, IDragHandler
    {
        [SerializeField] private RectTransform thumb;

        [Tooltip("Size of the dead centre, as a part of the pad's radius.")]
        [SerializeField, Range(0.05f, 0.6f)] private float deadZone = 0.22f;

        private RectTransform area;

        private void Awake() => area = (RectTransform)transform;

        // Without this, Unity ignores the first few pixels of a drag.
        public void OnInitializePotentialDrag(PointerEventData eventData) => eventData.useDragThreshold = false;

        public void OnDrag(PointerEventData eventData)
        {
            if (IsActivePointer(eventData)) OnTouch(eventData);
        }

        protected override void OnTouch(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    area, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;

            float radius = area.rect.width * 0.5f;
            Vector2 value = Vector2.ClampMagnitude((point - area.rect.center) / radius, 1f);
            SetHeld(DirectionInput.FromVector(value, deadZone));
            if (thumb != null) thumb.anchoredPosition = value * (radius * 0.6f);
        }

        protected override void OnReleased()
        {
            if (thumb != null) thumb.anchoredPosition = Vector2.zero;
        }
    }
}
