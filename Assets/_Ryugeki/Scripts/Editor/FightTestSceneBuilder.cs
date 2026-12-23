using System.IO;
using Ryugeki.CameraRig;
using Ryugeki.Combat;
using Ryugeki.Controls;
using Ryugeki.Core;
using Ryugeki.Data;
using Ryugeki.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Ryugeki.EditorTools
{
    /// <summary>
    /// Builds the FightTest scene from code, so it is always wired up correctly.
    /// It replaces the scene, so don't make changes to FightTest by hand.
    /// Menu: Ryugeki > Build Fight Test Scene.
    /// </summary>
    public static class FightTestSceneBuilder
    {
        private const string ScenePath = "Assets/_Ryugeki/Scenes/FightTest.unity";
        private const string MaterialFolder = "Assets/_Ryugeki/Art/Materials";
        private const string FighterFolder = "Assets/_Ryugeki/Data/Fighters";
        private const string TouchFolder = "Assets/_Ryugeki/UI/Touch";
        private const float StageSize = 12f;

        [MenuItem("Ryugeki/Build Fight Test Scene", priority = 50)]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            // Open the scene first. Doing so unloads assets that nothing uses yet, which would
            // break references to assets loaded earlier.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            FighterData renji = GetOrCreateFighter("Renji", null);
            FighterData ayame = GetOrCreateFighter("Ayame", movement =>
            {
                // Ayame is the faster, more evasive fighter.
                movement.FindPropertyRelative("walkForwardSpeed").intValue = 400;
                movement.FindPropertyRelative("walkBackSpeed").intValue = 330;
                movement.FindPropertyRelative("dashSpeed").intValue = 980;
                movement.FindPropertyRelative("sidestepSpeed").intValue = 800;
            });

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.55f);

            CreateStage();
            FighterController fighter1 = CreateFighter("Fighter_P1", -1.25f, 90f, renji, GetOrCreateMaterial("M_Player1", "#E63B2E"));
            FighterController fighter2 = CreateFighter("Fighter_P2", 1.25f, -90f, ayame, GetOrCreateMaterial("M_Player2", "#3FE0FF"));

            TouchControl[] touchControls = CreateTouchUi();
            AddPlayerInput(fighter1, true, touchControls);
            AddPlayerInput(fighter2, false, new TouchControl[0]);

            var combatTick = new GameObject("CombatTick").AddComponent<CombatTick>();
            SetReference(combatTick, "fighter1", fighter1);
            SetReference(combatTick, "fighter2", fighter2);

            Camera camera = Camera.main;
            camera.transform.SetPositionAndRotation(new Vector3(0f, 1.9f, -6f), Quaternion.Euler(8f, 0f, 0f));
            camera.fieldOfView = 40f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = ParseColor("#0D0D10");
            var fightCamera = camera.gameObject.AddComponent<FightCamera>();
            SetReference(fightCamera, "fighter1", fighter1.transform);
            SetReference(fightCamera, "fighter2", fighter2.transform);

            var devTools = new GameObject("DevTools");
            devTools.AddComponent<FpsOverlay>();
            SetReference(devTools.AddComponent<CombatDebugOverlay>(), "combatTick", combatTick);

            // Exceptions make a command-line run fail instead of looking successful.
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new BuildFailedException($"[Ryugeki] Could not save {ScenePath}");

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"[Ryugeki] Test scene saved to {ScenePath}. Press Play to try it.");
        }

        private static void CreateStage()
        {
            GameObject floor = CreatePrimitive(PrimitiveType.Plane, "Floor", null, GetOrCreateMaterial("M_Floor", "#1A2238"));
            floor.transform.localScale = new Vector3(StageSize / 10f, 1f, StageSize / 10f); // A plane is 10 m wide.

            // One line per metre. Without them, movement is hard to see because the camera follows.
            Material lineMaterial = GetOrCreateMaterial("M_FloorLine", "#3B4668");
            Transform lines = new GameObject("FloorLines").transform;
            int half = Mathf.RoundToInt(StageSize / 2f);
            for (int i = -half; i <= half; i++)
            {
                float thickness = i == 0 ? 0.05f : 0.02f;
                CreateLine(lines, new Vector3(i, 0f, 0f), new Vector3(thickness, 0.01f, StageSize), lineMaterial);
                CreateLine(lines, new Vector3(0f, 0f, i), new Vector3(StageSize, 0.01f, thickness), lineMaterial);
            }
        }

        private static void CreateLine(Transform parent, Vector3 position, Vector3 size, Material material)
        {
            GameObject line = CreatePrimitive(PrimitiveType.Cube, "Line", parent, material);
            line.transform.localPosition = position;
            line.transform.localScale = size;
            line.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        private static FighterController CreateFighter(string name, float x, float yaw, FighterData data, Material material)
        {
            // The root sits at the feet and follows the simulation. "Visual" holds what you see,
            // so Phase 8 can swap the capsule for a real character.
            var root = new GameObject(name);
            root.transform.SetPositionAndRotation(new Vector3(x, 0f, 0f), Quaternion.Euler(0f, yaw, 0f));
            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);

            GameObject body = CreatePrimitive(PrimitiveType.Capsule, "Body", visual, material);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);

            GameObject marker = CreatePrimitive(PrimitiveType.Cube, "FacingMarker", visual, material);
            marker.transform.localPosition = new Vector3(0f, 1.45f, 0.32f);
            marker.transform.localScale = new Vector3(0.15f, 0.15f, 0.25f);

            var controller = root.AddComponent<FighterController>();
            SetReference(controller, "data", data);
            SetReference(controller, "visual", visual);
            return controller;
        }

        private static void AddPlayerInput(FighterController fighter, bool isPlayerOne, TouchControl[] touchControls)
        {
            var source = fighter.gameObject.AddComponent<PlayerInputSource>();
            var serialized = new SerializedObject(source);
            serialized.FindProperty("isPlayerOne").boolValue = isPlayerOne;
            SerializedProperty list = serialized.FindProperty("touchControls");
            list.arraySize = touchControls.Length;
            for (int i = 0; i < touchControls.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = touchControls[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            SetReference(fighter, "inputSource", source);
        }

        private static TouchControl[] CreateTouchUi()
        {
            // The EventSystem sends touches to UI objects.
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            // A Canvas is the root of all uGUI elements. The scaler keeps sizes equal on all phones.
            var canvasObject = new GameObject("TouchCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f; // Landscape game: scale by height.

            var safeArea = new GameObject("SafeArea", typeof(RectTransform), typeof(SafeAreaFitter));
            var safeRect = (RectTransform)safeArea.transform;
            safeRect.SetParent(canvasObject.transform, false);
            safeRect.anchorMin = Vector2.zero;
            safeRect.anchorMax = Vector2.one;
            safeRect.offsetMin = safeRect.offsetMax = Vector2.zero;

            Image pad = CreateImage("MovePad", safeRect, "T_TouchPad", Vector2.zero, new Vector2(270f, 260f), 400f, new Color(1f, 1f, 1f, 0.55f));
            Image thumb = CreateImage("Thumb", pad.transform, "T_TouchThumb", new Vector2(0.5f, 0.5f), Vector2.zero, 140f, new Color(1f, 1f, 1f, 0.5f));
            thumb.raycastTarget = false; // Touches should reach the pad underneath.
            var touchPad = pad.gameObject.AddComponent<TouchPad>();
            SetReference(touchPad, "thumb", thumb.rectTransform);

            Color cyan = ParseColor("#3FE0FF");
            cyan.a = 0.8f;
            Image dash = CreateImage("DashButton", safeRect, "T_DashButton", new Vector2(1f, 0f), new Vector2(-230f, 230f), 220f, cyan);
            var dashButton = dash.gameObject.AddComponent<TouchButton>();

            return new TouchControl[] { touchPad, dashButton };
        }

        private static Image CreateImage(string name, Transform parent, string spriteName, Vector2 anchor,
            Vector2 position, float size, Color color)
        {
            var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            RectTransform rect = image.rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
            image.sprite = LoadSprite($"{TouchFolder}/{spriteName}.png");
            image.color = color;
            return image;
        }

        private static Sprite LoadSprite(string path)
        {
            // Unity imports a PNG as a plain texture. UI images need it marked as a sprite.
            if (AssetImporter.GetAtPath(path) is TextureImporter importer &&
                (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new BuildFailedException($"[Ryugeki] Missing sprite: {path}");
            return sprite;
        }

        private static FighterData GetOrCreateFighter(string name, System.Action<SerializedProperty> tuneMovement)
        {
            string path = $"{FighterFolder}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<FighterData>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(FighterFolder);
            AssetDatabase.Refresh();
            var data = ScriptableObject.CreateInstance<FighterData>();
            var serialized = new SerializedObject(data);
            serialized.FindProperty("displayName").stringValue = name;
            tuneMovement?.Invoke(serialized.FindProperty("movement"));
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(data, path);
            return data;
        }

        private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Material material)
        {
            GameObject primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, false);
            primitive.GetComponent<MeshRenderer>().sharedMaterial = material;

            // Combat uses its own deterministic logic, not Unity's physics colliders.
            Object.DestroyImmediate(primitive.GetComponent<Collider>());
            return primitive;
        }

        private static Material GetOrCreateMaterial(string name, string hex)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new BuildFailedException("[Ryugeki] URP Lit shader not found.");
            var material = new Material(shader);
            material.SetColor("_BaseColor", ParseColor(hex));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        /// <summary>Fills a private [SerializeField] field, like dragging an object into the Inspector.</summary>
        private static void SetReference(Object target, string fieldName, Object value)
        {
            if (value == null) throw new BuildFailedException($"[Ryugeki] Nothing to assign to {target.GetType().Name}.{fieldName}.");
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(fieldName);
            if (property == null) throw new BuildFailedException($"[Ryugeki] {target.GetType().Name} has no field '{fieldName}'.");
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Color ParseColor(string hex) =>
            ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;
    }
}
