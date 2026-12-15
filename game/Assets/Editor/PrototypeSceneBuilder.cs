namespace Birch.Game.Editor
{
    using UnityEditor;
    using UnityEditor.SceneManagement;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.UI;

    /// <summary>
    /// Rebuilds the graybox prototype scene: floor with walls, player,
    /// scattered collectibles, and the counter/result HUD. Runs headless via
    /// -executeMethod Birch.Game.Editor.PrototypeSceneBuilder.Build, or from
    /// the Birch menu inside the editor.
    /// </summary>
    public static class PrototypeSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/PrototypeScene.unity";
        const string PrefabPath = "Assets/Prefabs/Collectible.prefab";
        const int ItemCount = 8;
        const float FloorScale = 3f;
        const float WallHeight = 2f;
        const float WallThickness = 0.5f;
        const float ItemSize = 0.6f;
        const float PitchDegrees = 55f;
        const float CameraDistance = 34f;
        const float MinCameraDistance = 10f;
        const float MaxCameraDistance = 60f;
        const float ZoomSpeed = 3f;

        [MenuItem("Birch/Build Prototype Scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            BuildFloor();
            Transform player = BuildPlayer();
            RunController run = BuildRunController();
            BuildCollectibles();
            BuildHud(run);
            BuildGameManager(run);
            BuildCamera(player);

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("Prototype scene saved to " + ScenePath);
        }

        static void BuildFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(FloorScale, 1f, FloorScale);

            float half = 10f * FloorScale / 2f;
            CreateWall("WallNorth", new Vector3(0f, WallHeight / 2f, half), new Vector3(half * 2f, WallHeight, WallThickness));
            CreateWall("WallSouth", new Vector3(0f, WallHeight / 2f, -half), new Vector3(half * 2f, WallHeight, WallThickness));
            CreateWall("WallEast", new Vector3(half, WallHeight / 2f, 0f), new Vector3(WallThickness, WallHeight, half * 2f));
            CreateWall("WallWest", new Vector3(-half, WallHeight / 2f, 0f), new Vector3(WallThickness, WallHeight, half * 2f));
        }

        static void CreateWall(string name, Vector3 position, Vector3 size)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = size;
        }

        static Transform BuildPlayer()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, 0f);

            var body = player.AddComponent<Rigidbody>();
            body.freezeRotation = true;

            var controller = player.AddComponent<PlayerController>();
            SetReference(controller, "actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions"));
            SetFloat(controller, "moveSpeed", 6f);

            return player.transform;
        }

        static void BuildCamera(Transform target)
        {
            var cameraGo = GameObject.Find("Main Camera");
            if (cameraGo == null)
            {
                cameraGo = new GameObject("Main Camera");
                cameraGo.AddComponent<Camera>();
            }

            var controller = cameraGo.AddComponent<CameraController>();
            SetReference(controller, "actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions"));
            SetReference(controller, "target", target);
            SetFloat(controller, "pitchDegrees", PitchDegrees);
            SetFloat(controller, "distance", CameraDistance);
            SetFloat(controller, "minDistance", MinCameraDistance);
            SetFloat(controller, "maxDistance", MaxCameraDistance);
            SetFloat(controller, "zoomSpeed", ZoomSpeed);
        }

        static RunController BuildRunController()
        {
            var go = new GameObject("RunController");
            return go.AddComponent<RunController>();
        }

        static void BuildCollectibles()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }

            var template = GameObject.CreatePrimitive(PrimitiveType.Cube);
            template.name = "Collectible";
            template.transform.localScale = Vector3.one * ItemSize;
            template.AddComponent<Collectible>();
            PrefabUtility.SaveAsPrefabAsset(template, PrefabPath);
            Object.DestroyImmediate(template);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            for (int i = 0; i < ItemCount; i++)
            {
                float angle = i * 2f * Mathf.PI / ItemCount;
                float radius = 8f + (i % 2) * 3f;
                var position = new Vector3(Mathf.Cos(angle) * radius, ItemSize / 2f, Mathf.Sin(angle) * radius);
                var item = Object.Instantiate(prefab, position, Quaternion.identity);
                item.name = "Collectible " + i;
            }
        }

        static void BuildHud(RunController run)
        {
            var canvasGo = new GameObject("HUD");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Text counter = CreateText(canvasGo.transform, "CounterText", 32);
            counter.text = "0/0";
            RectTransform counterRect = counter.rectTransform;
            counterRect.anchorMin = counterRect.anchorMax = counterRect.pivot = Vector2.up;
            counterRect.anchoredPosition = new Vector2(24f, -24f);

            Text timer = CreateText(canvasGo.transform, "TimerText", 32);
            timer.text = "1:00";
            timer.alignment = TextAnchor.UpperCenter;
            RectTransform timerRect = timer.rectTransform;
            timerRect.anchorMin = timerRect.anchorMax = timerRect.pivot = new Vector2(0.5f, 1f);
            timerRect.anchoredPosition = new Vector2(0f, -24f);

            Text result = CreateText(canvasGo.transform, "ResultText", 48);
            RectTransform resultRect = result.rectTransform;
            resultRect.anchorMin = resultRect.anchorMax = resultRect.pivot = new Vector2(0.5f, 0.5f);
            resultRect.anchoredPosition = Vector2.zero;

            SetReference(run, "counterText", counter);
            SetReference(run, "resultText", result);
            SetReference(run, "timerText", timer);
        }

        static void BuildGameManager(RunController run)
        {
            var go = new GameObject("GameManager");
            var manager = go.AddComponent<GameManager>();
            SetReference(manager, "actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions"));

            var hud = GameObject.Find("HUD").transform;
            BuildOverlay(hud, "MenuPanel", "PickUp\n\nPress Enter to start", Vector2.zero, true);
            BuildOverlay(hud, "PausePanel", "Paused\n\nPress Esc to resume", Vector2.zero, false);
            BuildOverlay(hud, "EndPanel", "Press Enter to restart", new Vector2(0f, -140f), false);

            SetReference(manager, "menuPanel", GameObject.Find("MenuPanel"));
            SetReference(manager, "pausePanel", GameObject.Find("PausePanel"));
            SetReference(manager, "endPanel", GameObject.Find("EndPanel"));

            var placerGo = new GameObject("ItemPlacer");
            placerGo.AddComponent<ItemPlacer>();
            SetReference(manager, "placer", placerGo.GetComponent<ItemPlacer>());
        }

        static void BuildOverlay(Transform parent, string name, string text, Vector2 anchoredPosition, bool activeInitially)
        {
            var label = CreateText(parent, name, 40);
            label.text = text;
            label.alignment = TextAnchor.MiddleCenter;
            label.gameObject.SetActive(activeInitially);
            RectTransform rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(1200f, 300f);
        }

        static Text CreateText(Transform parent, string name, int fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            return text;
        }

        static void SetReference(Object target, string property, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(property).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetFloat(Object target, string property, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(property).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}