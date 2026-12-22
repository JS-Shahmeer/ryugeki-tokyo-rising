using UnityEngine;

namespace Ryugeki.Core
{
    /// <summary>
    /// App-wide settings applied once at startup, before the first scene loads.
    /// Think of it as the top of index.js in a Node app.
    /// It is a static class, so it does not need to be attached to anything in a scene.
    /// </summary>
    public static class AppBootstrap
    {
        public const int TargetFps = 60;

        // Unity finds this attribute and calls the method automatically when the game starts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            // Phones default to 30 FPS unless we ask for more.
            // vSync must be off in the Editor and on PC, or targetFrameRate is ignored there.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFps;

            // Stop the screen from dimming in the middle of a match.
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
