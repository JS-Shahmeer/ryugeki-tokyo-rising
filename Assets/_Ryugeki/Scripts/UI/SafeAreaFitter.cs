using UnityEngine;

namespace Ryugeki.UI
{
    /// <summary>Keeps its UI children away from notches and rounded corners.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private Rect appliedArea;
        private Vector2Int appliedScreen;

        // Checked every frame, because rotating the phone moves the notch to the other side.
        private void Update()
        {
            Rect area = Screen.safeArea;
            var screen = new Vector2Int(Screen.width, Screen.height);
            if (screen.x <= 0 || screen.y <= 0 || (area == appliedArea && screen == appliedScreen)) return;

            appliedArea = area;
            appliedScreen = screen;
            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(area.xMin / screen.x, area.yMin / screen.y);
            rect.anchorMax = new Vector2(area.xMax / screen.x, area.yMax / screen.y);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
