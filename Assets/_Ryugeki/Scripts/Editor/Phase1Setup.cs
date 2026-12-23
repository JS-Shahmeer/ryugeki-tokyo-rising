using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace Ryugeki.EditorTools
{
    /// <summary>
    /// Adds a "Ryugeki" menu to the Unity Editor that performs the Phase 1 setup.
    /// Scripts in an Editor folder never ship inside the game.
    /// Every step is safe to run again. The test scene is built by FightTestSceneBuilder.
    /// </summary>
    public static class Phase1Setup
    {
        private const string MenuRoot = "Ryugeki/Phase 1/";

        // Placeholder. It can change freely until the first Play Store upload, then never again.
        private const string ApplicationId = "com.ryugekigame.tokyorising";

        private static AddAndRemoveRequest packageRequest;

        [MenuItem(MenuRoot + "1. Install Packages", priority = 1)]
        public static void InstallPackages()
        {
            if (packageRequest != null && !packageRequest.IsCompleted)
            {
                Debug.Log("[Ryugeki] Packages are already installing.");
                return;
            }

            // No version given, so Unity picks the one recommended for this Editor.
            packageRequest = Client.AddAndRemove(new[]
            {
                "com.unity.cinemachine",
                "com.unity.mobile.android-logcat"
            });
            EditorApplication.update += WaitForPackages;
            Debug.Log("[Ryugeki] Installing Cinemachine and Android Logcat...");
        }

        private static void WaitForPackages()
        {
            if (!packageRequest.IsCompleted) return;
            EditorApplication.update -= WaitForPackages;

            if (packageRequest.Status == StatusCode.Success)
                Debug.Log("[Ryugeki] Packages installed.");
            else
                Debug.LogError($"[Ryugeki] Package install failed: {packageRequest.Error?.message}");
        }

        [MenuItem(MenuRoot + "2. Configure Android", priority = 2)]
        public static void ConfigureAndroid()
        {
            // No colon in the name: Windows does not allow it in file names.
            PlayerSettings.productName = "RYUGEKI Tokyo Rising";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationId);

            // IL2CPP turns C# into native code. The Play Store requires 64-bit (ARM64).
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.optimizedFramePacing = true;

            // Landscape only, either way up.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            AssetDatabase.SaveAssets();

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
                !EditorUserBuildSettings.SwitchActiveBuildTarget(NamedBuildTarget.Android, BuildTarget.Android))
            {
                Debug.LogError("[Ryugeki] Could not switch to Android. Is Android Build Support installed?");
                return;
            }

            Debug.Log("[Ryugeki] Android is configured: IL2CPP, ARM64, landscape only.");
        }
    }
}
