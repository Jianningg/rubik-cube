using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

// 將可編輯的 UI、攝影機、腳本引用直接儲存進場景。只有明確執行選單才重建。
public static partial class ProjectBuilder
{
    static readonly string[] Scenes = { "Main", "Help",   "Info",  "Level",
                                        "Game", "Result", "Learn", "GoogleTest" };
    static readonly Color Ink = new Color32(24, 37, 74, 255), Blue = new Color32(50, 98, 255, 255),
                          Muted = new Color32(65, 85, 123, 255), Mint = new Color32(103, 250, 211, 255),
                          Sun = new Color32(255, 219, 95, 255), Paper = Color.white;
    static Font font;
    static Sprite key, panel;
    static Material background;
    static RectTransform page;
    static Camera cam;
    static CameraOrbit orbit;
    static CubeRotator cube;
    static PortraitLayout layout;

    static Sprite SpriteAt(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = new Vector4(15, 24, 15, 15);
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    [MenuItem("Cube Lab/Rebuild scenes (overwrites scenes)")]
    public static void Generate()
    {
        if (!Application.isBatchMode &&
            !EditorUtility.DisplayDialog("重新建立場景", "將覆寫八個場景的手動修改。", "重建", "取消"))
            return;
        font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/NotoSansCJKtc-Regular.otf");
        key = SpriteAt("Assets/Art/Kenney/button_rectangle_depth_flat.png");
        panel = SpriteAt("Assets/Art/Kenney/button_rectangle_flat.png");
        const string path = "Assets/Art/Backgrounds/Paper.mat";
        background = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!background)
        {
            background =
                new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Art/Backgrounds/Paper.shader"));
            AssetDatabase.CreateAsset(background, path);
        }
        var builds = new EditorBuildSettingsScene[7];
        for (int i = 0; i < Scenes.Length; i++)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Setup();
            switch (Scenes[i])
            {
            case "Main":
                MainPage();
                break;
            case "Help":
                Help();
                break;
            case "Info":
                Info();
                break;
            case "Level":
                Level();
                break;
            case "Game":
                Game();
                break;
            case "Result":
                Result();
                break;
            case "Learn":
                Learn();
                break;
            case "GoogleTest":
                Cloud();
                break;
            }
            string file = "Assets/Scenes/" + Scenes[i] + ".unity";
            if (!EditorSceneManager.SaveScene(scene, file))
                throw new Exception(file);
            if (i < 7)
                builds[i] = new EditorBuildSettingsScene(file, true);
        }
        EditorBuildSettings.scenes = builds;
        EditorSceneManager.OpenScene(builds[0].path);
        AssetDatabase.SaveAssets();
    }

    static void Setup()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        orbit = new GameObject("CameraRig").AddComponent<CameraOrbit>();
        cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.transform.SetParent(orbit.transform, false);
        cam.transform.position = new Vector3(4, 4, -7);
        cam.transform.LookAt(Vector3.zero);
        cam.orthographic = true;
        cam.orthographicSize = 6;
        cam.farClipPlane = 60;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(231, 241, 255, 255);
        var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        bg.name = "Paper";
        UnityEngine.Object.DestroyImmediate(bg.GetComponent<Collider>());
        bg.transform.SetParent(cam.transform, false);
        bg.transform.localPosition = Vector3.forward * 35;
        bg.transform.localScale = Vector3.one * 100;
        bg.GetComponent<Renderer>().sharedMaterial = background;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.82f, 0.84f, 0.9f);
        var light = new GameObject("Key Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.SetParent(orbit.transform, false);
        light.transform.localRotation = Quaternion.Euler(52, 22, 0);
        light.intensity = 0.85f;

        var canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                                    typeof(GraphicRaycaster), typeof(UIAutoAnim))
                         .GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 1;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        page = Box("Page", canvas.transform, 0, 960, 1080, 1920);
        page.gameObject.AddComponent<PanelFade>();
        layout = canvas.gameObject.AddComponent<PortraitLayout>();
        layout.page = page;
        layout.cam = cam;
    }

    // x 由畫面中心起算，y 從上緣起算，垂直錨點隨安全區高度縮放。
    static RectTransform Box(string name, Transform parent, float x, float y, float w, float h)
    {
        var t = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        t.SetParent(parent, false);
        t.anchorMin = t.anchorMax = new Vector2(0.5f, 1 - y / 1920f);
        t.anchoredPosition = new Vector2(x, 0);
        t.sizeDelta = new Vector2(w, h);
        return t;
    }

    static RectTransform Full(string name, Transform parent)
    {
        var t = Box(name, parent, 0, 960, 0, 0);
        t.anchorMin = Vector2.zero;
        t.anchorMax = Vector2.one;
        return t;
    }

    static Text Label(string value, float y, int size, Color color, float x = 0, float width = 990,
                      bool bold = false, Transform parent = null, float height = 0)
    {
        var t = Box("Text", parent ? parent : page, x, y, width, height > 0 ? height : size * 1.8f);
        var text = t.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.supportRichText = false;
        text.raycastTarget = false;
        text.text = value;
        return text;
    }

    static Image Card(string name, float x, float y, float w, float h, Color c, Transform parent = null)
    {
        var image = Box(name, parent ? parent : page, x, y, w, h).gameObject.AddComponent<Image>();
        image.sprite = panel;
        image.type = Image.Type.Sliced;
        image.color = c;
        image.raycastTarget = false;
        return image;
    }

    static Button Key(string name, string label, float x, float y, float width, float height, Color c,
                      int size = 44, Transform parent = null)
    {
        var image = Card(name, x, y, width, height, c, parent);
        image.sprite = key;
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var text = Label(label, 960, size, c == Blue || c == Ink ? Paper : Ink, 0, width - 18, true,
                         image.transform);
        text.rectTransform.anchoredPosition = Vector2.up * 5;
        return button;
    }

    static Button Go(string name, string label, string scene, float x, float y, float width, Color color,
                     int size = 43)
    {
        var button = Key(name, label, x, y, width, 136, color, size);
        button.gameObject.AddComponent<SceneButton>().targetScene = scene;
        return button;
    }

    static void CubeAt(float y, float size, bool preview = false, bool scramble = false)
    {
        layout.cubeY = y;
        layout.cubeSize = size;
        cube = new GameObject("Cube").AddComponent<CubeRotator>();
        if (preview)
        {
            var home = orbit.gameObject.AddComponent<HomeCube>();
            home.cube = cube;
            home.scramble = scramble;
        }
    }

    static void Header(string caption, string title)
    {
        Label(caption, 148, 32, Blue, 0, 980, true);
        Label(title, 295, 83, Ink, 0, 980, true);
    }

    [MenuItem("Cube Lab/Build Android")]
    public static void BuildAndroid() => Build(false);
    [MenuItem("Cube Lab/Build GoogleTest")]
    public static void BuildGoogleTest() => Build(true);
    static void Build(bool test)
    {
        Directory.CreateDirectory("Builds");
        var files = new string[test ? 1 : 7];
        for (int i = 0; i < files.Length; i++)
            files[i] = "Assets/Scenes/" + (test ? "GoogleTest" : Scenes[i]) + ".unity";
        // 測試包使用獨立識別碼，安裝時不會蓋掉正式版。
        var android = UnityEditor.Build.NamedBuildTarget.Android;
        string original = PlayerSettings.GetApplicationIdentifier(android);
        try
        {
            if (test)
                PlayerSettings.SetApplicationIdentifier(android, original + ".formtest");
            var report =
                BuildPipeline.BuildPlayer(files, test ? "Builds/GoogleTest.apk" : "Builds/RubikCube.apk",
                                          BuildTarget.Android, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Android 建置失敗");
        }
        finally
        {
            if (test)
                PlayerSettings.SetApplicationIdentifier(android, original);
        }
    }
}
