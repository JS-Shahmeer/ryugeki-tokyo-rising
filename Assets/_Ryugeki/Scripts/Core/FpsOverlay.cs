using UnityEngine;

namespace Ryugeki.Core
{
    /// <summary>
    /// Development tool: shows the average frame rate in the top-left corner.
    /// A MonoBehaviour is a component: it only runs while attached to a GameObject in a scene.
    /// It hides itself in release builds.
    /// </summary>
    public sealed class FpsOverlay : MonoBehaviour
    {
        // [SerializeField] makes a private field editable in the Inspector.
        [SerializeField, Min(0.1f)] private float refreshSeconds = 0.5f;

        private int frameCount;
        private float elapsed;
        private string label = "FPS: ...";
        private GUIStyle style;

        // Awake runs once, when the object is created (similar to a constructor).
        private void Awake()
        {
            if (!Debug.isDebugBuild) enabled = false;
        }

        // Update runs once per rendered frame.
        private void Update()
        {
            frameCount++;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed < refreshSeconds) return;

            // Build the text only on refresh, because creating strings allocates memory.
            float fps = frameCount / elapsed;
            label = $"FPS: {fps:0}  ({1000f / fps:0.0} ms)";
            frameCount = 0;
            elapsed = 0f;
        }

        // OnGUI is Unity's simple debug UI. The real HUD will use uGUI in Phase 5.
        private void OnGUI()
        {
            style ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            style.fontSize = Mathf.Max(16, Screen.height / 28);

            // safeArea avoids notches. Its origin is bottom-left, while OnGUI's is top-left.
            Rect safe = Screen.safeArea;
            float top = Screen.height - safe.yMax;
            GUI.Label(new Rect(safe.x + 20f, top + 10f, 600f, style.fontSize * 2f), label, style);
        }
    }
}
