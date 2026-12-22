using Ryugeki.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ryugeki.EditorTools
{
    /// <summary>
    /// Adds a "Ryugeki" menu to the Unity Editor that performs the Phase 1 setup.
    /// Scripts in an Editor folder never ship inside the game.
    /// Every step is safe to run again. Step 3 rebuilds FightTest from scratch.
    /// </summary>
    public static class Phase1Setup
    {
        private const string MenuRoot = "Ryugeki/Phase 1/";
        private const string ScenePath = "Assets/_Ryugeki/Scenes/FightTest.unity";
        private const string MaterialFolder = "Assets/_Ryugeki/Art/Materials";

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

        [MenuItem(MenuRoot + "3. Build Test Scene", priority = 3)]
        public static void BuildTestScene()
        {
            // Offer to save open work before replacing the scene.
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Material floorMaterial = GetOrCreateMaterial("M_Floor", "#1A2238");
            Material playerOneMaterial = GetOrCreateMaterial("M_Player1", "#E63B2E");
            Material playerTwoMaterial = GetOrCreateMaterial("M_Player2", "#3FE0FF");
            if (floorMaterial == null || playerOneMaterial == null || playerTwoMaterial == null) return;

            // DefaultGameObjects gives us a camera and a directional light.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Flat ambient light, so nothing depends on baked lighting yet.
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.55f);

            // A plane is 10 x 10 units, and 1 unit is 1 metre. This makes a 12 x 12 m stage.
            GameObject floor = CreatePrimitive(PrimitiveType.Plane, "Floor", null, floorMaterial);
            floor.transform.localScale = new Vector3(1.2f, 1f, 1.2f);

            // Player 1 on the left looks right (+X). Player 2 on the right looks left (-X).
            CreateFighter("Fighter_P1", -1.25f, 90f, playerOneMaterial);
            CreateFighter("Fighter_P2", 1.25f, -90f, playerTwoMaterial);

            Camera camera = Camera.main;
            camera.transform.SetPositionAndRotation(new Vector3(0f, 1.9f, -6f), Quaternion.Euler(8f, 0f, 0f));
            camera.fieldOfView = 40f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = ParseColor("#0D0D10");

            new GameObject("DevTools").AddComponent<FpsOverlay>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError($"[Ryugeki] Could not save {ScenePath}");
                return;
            }

            // Only scenes in this list are included in a build.
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log($"[Ryugeki] Test scene saved to {ScenePath}. Press Play to try it.");
        }

        // Unity draws white sparkles on lit objects when the platform is Android, the Editor uses
        // DirectX 11 and the PC has an Intel Iris Xe or UHD 770 GPU. It only affects the Editor,
        // and DirectX 12 avoids it. This changes nothing in the Android build.
        [MenuItem(MenuRoot + "4. Use DirectX 12 in Editor", priority = 4)]
        public static void UseDirectX12InEditor()
        {
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[]
            {
                GraphicsDeviceType.Direct3D12,
                GraphicsDeviceType.Direct3D11 // Fallback for PCs without DirectX 12.
            });
            AssetDatabase.SaveAssets();
            Debug.Log("[Ryugeki] DirectX 12 is set. Close and reopen Unity to apply it.");
        }

        private static void CreateFighter(string name, float x, float yaw, Material material)
        {
            // The empty root sits at the feet. The visuals are children, so Phase 8 can swap
            // the capsule for a real character without touching the root.
            var root = new GameObject(name);
            root.transform.SetPositionAndRotation(new Vector3(x, 0f, 0f), Quaternion.Euler(0f, yaw, 0f));

            GameObject body = CreatePrimitive(PrimitiveType.Capsule, "Body", root.transform, material);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);

            // A small block on the front shows which way the fighter is facing.
            GameObject nose = CreatePrimitive(PrimitiveType.Cube, "FacingMarker", root.transform, material);
            nose.transform.localPosition = new Vector3(0f, 1.45f, 0.32f);
            nose.transform.localScale = new Vector3(0.15f, 0.15f, 0.25f);
        }

        private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Material material)
        {
            GameObject primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, false);
            primitive.GetComponent<MeshRenderer>().sharedMaterial = material;

            // Combat will use its own deterministic hitboxes, not Unity's physics colliders.
            Object.DestroyImmediate(primitive.GetComponent<Collider>());
            return primitive;
        }

        private static Material GetOrCreateMaterial(string name, string hex)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogError("[Ryugeki] URP Lit shader not found. Is URP installed?");
                return null;
            }

            var material = new Material(shader);
            material.SetColor("_BaseColor", ParseColor(hex));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Color ParseColor(string hex) =>
            ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;
    }
}
