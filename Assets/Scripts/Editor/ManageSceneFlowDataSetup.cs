using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ManageSceneFlowDataSetup
{
    private const string MenuScene = "Assets/Scenes/Menu.unity";
    private const string WarehouseScene = "Assets/Scenes/Warehouse.unity";

    public static void CreateProject()
    {
        EnsureFolders();
        CreateMaterials();
        CreateMenuScene();
        CreateWarehouseScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScene, true),
            new EditorBuildSettingsScene(WarehouseScene, true)
        };

        AssetDatabase.SaveAssets();
    }

    private static void CreateMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Menu";
        CreateCamera(new Color(0.93f, 0.95f, 0.98f));
        new GameObject("Main Manager").AddComponent<MainManager>();

        var canvas = CreateCanvas();
        var title = CreateText(canvas.transform, "Title", "Warehouse Team Color", new Vector2(0f, 175f), TextAnchor.MiddleCenter, 42, new Vector2(620f, 70f));
        title.color = new Color(0.1f, 0.16f, 0.22f);
        var preview = CreatePanel(canvas.transform, "Selected Color Preview", new Vector2(0f, 92f), new Vector2(220f, 48f), new Color(0.1f, 0.45f, 0.85f));

        var menu = new GameObject("Menu UI Handler").AddComponent<MenuUIHandler>();
        CreateColorButton(canvas.transform, "Blue Button", new Vector2(-170f, 25f), new Color(0.1f, 0.45f, 0.85f), menu);
        CreateColorButton(canvas.transform, "Green Button", new Vector2(0f, 25f), new Color(0.1f, 0.65f, 0.32f), menu);
        CreateColorButton(canvas.transform, "Orange Button", new Vector2(170f, 25f), new Color(0.95f, 0.46f, 0.12f), menu);

        var startButton = CreateButton(canvas.transform, "Start Button", "Start", new Vector2(-225f, -80f), new Vector2(160f, 52f));
        var saveButton = CreateButton(canvas.transform, "Save Button", "Save", new Vector2(-75f, -80f), new Vector2(130f, 52f));
        var loadButton = CreateButton(canvas.transform, "Load Button", "Load", new Vector2(75f, -80f), new Vector2(130f, 52f));
        var exitButton = CreateButton(canvas.transform, "Exit Button", "Exit", new Vector2(225f, -80f), new Vector2(130f, 52f));

        var serialized = new SerializedObject(menu);
        serialized.FindProperty("selectedColorPreview").objectReferenceValue = preview;
        serialized.FindProperty("startButton").objectReferenceValue = startButton;
        serialized.FindProperty("saveButton").objectReferenceValue = saveButton;
        serialized.FindProperty("loadButton").objectReferenceValue = loadButton;
        serialized.FindProperty("exitButton").objectReferenceValue = exitButton;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene, MenuScene);
    }

    private static void CreateWarehouseScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Warehouse";
        CreateCamera(new Color(0.90f, 0.92f, 0.90f));
        new GameObject("Main Manager").AddComponent<MainManager>();

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Warehouse Floor";
        floor.transform.position = new Vector3(0f, -0.6f, 0.6f);
        floor.transform.localScale = new Vector3(12f, 6f, 0.1f);
        floor.GetComponent<Renderer>().sharedMaterial = LoadMaterial("FloorGray");
        Object.DestroyImmediate(floor.GetComponent<Collider>());

        var forkliftA = CreateForklift("Forklift A", new Vector3(-2.2f, 0f, 0f));
        var forkliftB = CreateForklift("Forklift B", new Vector3(2.2f, 0f, 0f));

        var canvas = CreateCanvas();
        var statusText = CreateText(canvas.transform, "Status Text", "Warehouse loaded.", new Vector2(0f, -28f), TextAnchor.UpperCenter, 27, new Vector2(620f, 52f));
        var menuButton = CreateButton(canvas.transform, "Menu Button", "Menu", new Vector2(0f, -90f), new Vector2(160f, 52f));

        var controller = new GameObject("Warehouse Controller").AddComponent<WarehouseController>();
        var serialized = new SerializedObject(controller);
        var renderers = serialized.FindProperty("forklifts");
        renderers.arraySize = 2;
        renderers.GetArrayElementAtIndex(0).objectReferenceValue = forkliftA.GetComponent<Renderer>();
        renderers.GetArrayElementAtIndex(1).objectReferenceValue = forkliftB.GetComponent<Renderer>();
        serialized.FindProperty("menuButton").objectReferenceValue = menuButton;
        serialized.FindProperty("statusText").objectReferenceValue = statusText;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene, WarehouseScene);
    }

    private static GameObject CreateForklift(string name, Vector3 position)
    {
        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = name;
        body.transform.position = position;
        body.transform.localScale = new Vector3(1.35f, 0.65f, 0.35f);
        body.GetComponent<Renderer>().sharedMaterial = LoadMaterial("TeamBlue");
        Object.DestroyImmediate(body.GetComponent<Collider>());

        var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = name + " Cabin";
        cabin.transform.SetParent(body.transform);
        cabin.transform.localPosition = new Vector3(-0.25f, 0.75f, 0f);
        cabin.transform.localScale = new Vector3(0.42f, 0.62f, 0.5f);
        cabin.GetComponent<Renderer>().sharedMaterial = LoadMaterial("WindowDark");
        Object.DestroyImmediate(cabin.GetComponent<Collider>());

        return body;
    }

    private static void CreateCamera(Color background)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = background;
    }

    private static Canvas CreateCanvas()
    {
        var canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        return canvas;
    }

    private static Image CreatePanel(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        SetAnchor(rect, TextAnchor.MiddleCenter);
        var image = panel.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static void CreateColorButton(Transform parent, string name, Vector2 position, Color color, MenuUIHandler menu)
    {
        var button = CreateButton(parent, name, "", position, new Vector2(120f, 52f));
        button.GetComponent<Image>().color = color;
        var choice = button.gameObject.AddComponent<ColorChoiceButton>();
        var serialized = new SerializedObject(choice);
        serialized.FindProperty("color").colorValue = color;
        serialized.FindProperty("menu").objectReferenceValue = menu;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 position, TextAnchor anchor, int size, Vector2 dimensions)
    {
        var textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        var rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;
        SetAnchor(rect, anchor);

        var text = textObject.GetComponent<Text>();
        text.text = value;
        text.font = BuiltInFont();
        text.fontSize = size;
        text.alignment = anchor;
        text.color = Color.black;
        return text;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 position, Vector2 size)
    {
        var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        SetAnchor(rect, TextAnchor.MiddleCenter);
        buttonObject.GetComponent<Image>().color = new Color(0.1f, 0.36f, 0.62f);

        var text = CreateText(buttonObject.transform, "Text", label, Vector2.zero, TextAnchor.MiddleCenter, 22, size);
        text.color = Color.white;
        Stretch(text.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
        return buttonObject.GetComponent<Button>();
    }

    private static void CreateMaterials()
    {
        CreateMaterial("TeamBlue", new Color(0.1f, 0.45f, 0.85f));
        CreateMaterial("FloorGray", new Color(0.46f, 0.48f, 0.46f));
        CreateMaterial("WindowDark", new Color(0.08f, 0.10f, 0.13f));
    }

    private static Material CreateMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            return existing;
        }

        var material = new Material(Shader.Find("Standard"));
        material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static Material LoadMaterial(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + name + ".mat");
    }

    private static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }

    private static void EnsureFolders()
    {
        CreateFolder("Assets", "Scenes");
        CreateFolder("Assets", "Materials");
    }

    private static void CreateFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    private static Font BuiltInFont()
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    private static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }

    private static void SetAnchor(RectTransform rect, TextAnchor anchor)
    {
        Vector2 anchorPoint = anchor switch
        {
            TextAnchor.UpperCenter => new Vector2(0.5f, 1f),
            TextAnchor.MiddleCenter => new Vector2(0.5f, 0.5f),
            _ => new Vector2(0.5f, 0.5f)
        };

        rect.anchorMin = anchorPoint;
        rect.anchorMax = anchorPoint;
        rect.pivot = anchorPoint;
    }
}
