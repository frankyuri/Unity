#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneSetup : EditorWindow
{
    private static TMP_FontAsset _mainFont;

    [MenuItem("Tools/Setup MainScene")]
    public static void SetupMainScene()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("提示", "不能在播放模式 (Play Mode) 下建立場景，請先停止播放！", "確定");
            return;
        }

        _mainFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Fonts/MicrosoftJhengHei SDF.asset");

        // Create new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ===== GameManagers =====
        var gameManagers = new GameObject("GameManagers");
        gameManagers.AddComponent<UndergroundCatEmpire.GameManager>();

        var resourceMgr = new GameObject("ResourceManager");
        resourceMgr.transform.SetParent(gameManagers.transform);
        resourceMgr.AddComponent<UndergroundCatEmpire.ResourceManager>();

        var catMgr = new GameObject("CatManager");
        catMgr.transform.SetParent(gameManagers.transform);
        catMgr.AddComponent<UndergroundCatEmpire.CatManager>();

        var roomMgr = new GameObject("RoomManager");
        roomMgr.transform.SetParent(gameManagers.transform);
        roomMgr.AddComponent<UndergroundCatEmpire.RoomManager>();

        var gridMgr = new GameObject("GridManager");
        gridMgr.transform.SetParent(gameManagers.transform);
        gridMgr.AddComponent<UndergroundCatEmpire.GridManager>();

        var eventMgr = new GameObject("EventManager");
        eventMgr.transform.SetParent(gameManagers.transform);
        eventMgr.AddComponent<UndergroundCatEmpire.EventManager>();

        var saveMgr = new GameObject("SaveManager");
        saveMgr.transform.SetParent(gameManagers.transform);
        saveMgr.AddComponent<UndergroundCatEmpire.SaveManager>();

        var uiMgr = new GameObject("UIManager");
        uiMgr.transform.SetParent(gameManagers.transform);
        uiMgr.AddComponent<UndergroundCatEmpire.UIManager>();

        // ===== Canvas =====
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();
        canvasGO.AddComponent<UndergroundCatEmpire.UIDebugger>();

        // ===== TopBar =====
        var topBar = CreatePanel("TopBar", canvasGO.transform, new Color(0.12f, 0.12f, 0.18f, 0.95f));
        var topBarRect = topBar.GetComponent<RectTransform>();
        topBarRect.anchorMin = new Vector2(0, 0.9f);
        topBarRect.anchorMax = new Vector2(1, 1);
        topBarRect.offsetMin = Vector2.zero;
        topBarRect.offsetMax = Vector2.zero;

        var topBarLayout = topBar.AddComponent<HorizontalLayoutGroup>();
        topBarLayout.spacing = 20;
        topBarLayout.padding = new RectOffset(20, 20, 10, 10);
        topBarLayout.childAlignment = TextAnchor.MiddleCenter;
        topBarLayout.childForceExpandWidth = true;
        topBarLayout.childForceExpandHeight = true;

        var cansText = CreateTMPText("CansText", topBar.transform, "\u7F50\u7F50\uFF1A0", 28, Color.white);
        cansText.fontStyle = FontStyles.Bold;
        var cansPerSecText = CreateTMPText("CansPerSecondText", topBar.transform, "\u7522\u91CF\uFF1A0/\u79D2", 24, new Color(1f, 0.82f, 0.15f));
        cansPerSecText.fontStyle = FontStyles.Bold;
        var catCountText = CreateTMPText("CatCountText", topBar.transform, "\u8C93\u54AA\uFF1A0/5", 24, new Color(0.45f, 0.85f, 0.45f));
        catCountText.fontStyle = FontStyles.Bold;

        // ===== BaseGridPanel =====
        var baseGridPanel = CreatePanel("BaseGridPanel", canvasGO.transform, new Color(0.10f, 0.10f, 0.14f, 0.6f));
        var gridRect = baseGridPanel.GetComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.05f, 0.3f);
        gridRect.anchorMax = new Vector2(0.95f, 0.88f);
        gridRect.offsetMin = Vector2.zero;
        gridRect.offsetMax = Vector2.zero;

        var gridLayout = baseGridPanel.AddComponent<GridLayoutGroup>();
        gridLayout.cellSize = new Vector2(280, 280);
        gridLayout.spacing = new Vector2(15, 15);
        gridLayout.padding = new RectOffset(20, 20, 20, 20);
        gridLayout.childAlignment = TextAnchor.MiddleCenter;
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = 3;

        // Create 9 grid cells
        string[] cellNames = { "\u7F50\u7F50\u7926\u5751", "\u8C93\u54AA\u5BBF\u820D", "\u7A7A\u5730", "\u7A7A\u5730", "\u8C93\u8C93\u6307\u63EE\u6240", "\u7A7A\u5730", "\u9396\u5B9A", "\u9396\u5B9A", "\u9396\u5B9A" };
        string[] cellLevels = { "Lv.1", "Lv.1", "", "", "Lv.1", "", "", "", "" };
        Color[] cellColors = {
            new Color(0.65f, 0.45f, 0.30f, 1f),     // Mine bronze
            new Color(0.24f, 0.50f, 0.65f, 1f),     // Dormitory teal-blue
            new Color(0.20f, 0.20f, 0.25f, 0.8f),   // Empty charcoal
            new Color(0.20f, 0.20f, 0.25f, 0.8f),   // Empty charcoal
            new Color(0.75f, 0.50f, 0.20f, 1f),     // Command gold
            new Color(0.20f, 0.20f, 0.25f, 0.8f),   // Empty charcoal
            new Color(0.12f, 0.12f, 0.16f, 0.9f),   // Locked obsidian
            new Color(0.12f, 0.12f, 0.16f, 0.9f),   // Locked obsidian
            new Color(0.12f, 0.12f, 0.16f, 0.9f),   // Locked obsidian
        };

        for (int i = 0; i < 9; i++)
        {
            var cell = CreatePanel($"Cell_{i}", baseGridPanel.transform, cellColors[i]);
            var cellLayout = cell.AddComponent<VerticalLayoutGroup>();
            cellLayout.childAlignment = TextAnchor.MiddleCenter;
            cellLayout.childForceExpandWidth = true;
            cellLayout.childForceExpandHeight = false;
            cellLayout.spacing = 5;
            cellLayout.padding = new RectOffset(10, 10, 10, 10);

            var nameText = CreateTMPText("NameText", cell.transform, cellNames[i], 24, Color.white);
            nameText.fontStyle = FontStyles.Bold;
            nameText.alignment = TextAlignmentOptions.Center;
            var levelText = CreateTMPText("LevelText", cell.transform, cellLevels[i], 20, new Color(0.8f, 0.8f, 0.8f));
            levelText.alignment = TextAlignmentOptions.Center;
            var effectText = CreateTMPText("EffectText", cell.transform, "", 18, new Color(1f, 0.82f, 0.15f));
            effectText.alignment = TextAlignmentOptions.Center;

            var btn = cell.AddComponent<Button>();
            btn.targetGraphic = cell.GetComponent<Image>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(1, 1, 1, 0.15f);
            colors.pressedColor = new Color(1, 1, 1, 0.3f);
            var cellUI = cell.AddComponent<UndergroundCatEmpire.RoomCellUI>();
            var soCell = new SerializedObject(cellUI);
            SetSerializedReference(soCell, "roomNameText", nameText);
            SetSerializedReference(soCell, "roomLevelText", levelText);
            SetSerializedReference(soCell, "roomEffectText", effectText);
            SetSerializedReference(soCell, "backgroundImage", cell.GetComponent<Image>());
            SetSerializedReference(soCell, "cellButton", btn);
            soCell.ApplyModifiedPropertiesWithoutUndo();
        }

        // ===== ActionPanel =====
        var actionPanel = CreatePanel("ActionPanel", canvasGO.transform, new Color(0.12f, 0.12f, 0.18f, 0.95f));
        var actionRect = actionPanel.GetComponent<RectTransform>();
        actionRect.anchorMin = new Vector2(0, 0);
        actionRect.anchorMax = new Vector2(1, 0.28f);
        actionRect.offsetMin = Vector2.zero;
        actionRect.offsetMax = Vector2.zero;

        var actionLayout = actionPanel.AddComponent<VerticalLayoutGroup>();
        actionLayout.spacing = 15;
        actionLayout.padding = new RectOffset(40, 40, 30, 30);
        actionLayout.childAlignment = TextAnchor.MiddleCenter;
        actionLayout.childForceExpandWidth = true;
        actionLayout.childForceExpandHeight = false;

        var clickButton = CreateButton("ClickButton", actionPanel.transform, "\u9EDE\u64CA\u53D6\u5F97\u7F50\u7F50 +1", new Color(0.85f, 0.55f, 0.15f, 1f), 30);
        var recruitButton = CreateButton("RecruitButton", actionPanel.transform, "\u62DB\u52DF\u7926\u5DE5\u8C93 (10 \u7F50\u7F50)", new Color(0.22f, 0.62f, 0.38f, 1f), 26);
        var upgradeButton = CreateButton("UpgradeButton", actionPanel.transform, "\u5347\u7D1A\u623F\u9593", new Color(0.25f, 0.45f, 0.75f, 1f), 26);

        // ===== PopupPanel (hidden by default) =====
        var popupPanel = CreatePanel("PopupPanel", canvasGO.transform, new Color(0, 0, 0, 0.7f));
        var popupRect = popupPanel.GetComponent<RectTransform>();
        popupRect.anchorMin = Vector2.zero;
        popupRect.anchorMax = Vector2.one;
        popupRect.offsetMin = Vector2.zero;
        popupRect.offsetMax = Vector2.zero;

        var popupContent = CreatePanel("PopupContent", popupPanel.transform, new Color(0.16f, 0.16f, 0.22f, 1f));
        var contentRect = popupContent.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.1f, 0.3f);
        contentRect.anchorMax = new Vector2(0.9f, 0.7f);
        contentRect.offsetMin = Vector2.zero;
        contentRect.offsetMax = Vector2.zero;

        var popupLayout = popupContent.AddComponent<VerticalLayoutGroup>();
        popupLayout.spacing = 15;
        popupLayout.padding = new RectOffset(30, 30, 30, 30);
        popupLayout.childAlignment = TextAnchor.MiddleCenter;
        popupLayout.childForceExpandWidth = true;
        popupLayout.childForceExpandHeight = false;

        var popupTitle = CreateTMPText("PopupTitle", popupContent.transform, "\u4E8B\u4EF6\u6A19\u984C", 32, Color.white);
        popupTitle.fontStyle = FontStyles.Bold;
        popupTitle.enableAutoSizing = true;
        popupTitle.fontSizeMax = 32;
        popupTitle.fontSizeMin = 20;

        var popupDesc = CreateTMPText("PopupDescription", popupContent.transform, "\u4E8B\u4EF6\u63CF\u8FF0...", 24, new Color(0.8f, 0.8f, 0.8f));
        popupDesc.enableAutoSizing = true;
        popupDesc.fontSizeMax = 24;
        popupDesc.fontSizeMin = 14;

        var opt1Btn = CreateButton("Option1Button", popupContent.transform, "\u9078\u9805\u4E00", new Color(0.22f, 0.62f, 0.38f), 24);
        var opt2Btn = CreateButton("Option2Button", popupContent.transform, "\u9078\u9805\u4E8C", new Color(0.70f, 0.30f, 0.30f), 24);

        var eventPopupUI = popupPanel.AddComponent<UndergroundCatEmpire.EventPopupUI>();
        var evSO = new SerializedObject(eventPopupUI);
        SetSerializedReference(evSO, "titleText", popupTitle);
        SetSerializedReference(evSO, "descriptionText", popupDesc);
        SetSerializedReference(evSO, "option1Button", opt1Btn);
        SetSerializedReference(evSO, "option1Text", opt1Btn.GetComponentInChildren<TextMeshProUGUI>());
        SetSerializedReference(evSO, "option2Button", opt2Btn);
        SetSerializedReference(evSO, "option2Text", opt2Btn.GetComponentInChildren<TextMeshProUGUI>());
        SetSerializedReference(evSO, "popupRoot", popupPanel);
        evSO.ApplyModifiedPropertiesWithoutUndo();

        popupPanel.SetActive(false);

        // ===== RoomDetailPanel (hidden by default) =====
        var roomDetailPanel = CreatePanel("RoomDetailPanel", canvasGO.transform, new Color(0.15f, 0.15f, 0.22f, 1f));
        var detailRect = roomDetailPanel.GetComponent<RectTransform>();
        detailRect.anchorMin = new Vector2(0.1f, 0.30f);
        detailRect.anchorMax = new Vector2(0.9f, 0.70f);
        detailRect.offsetMin = Vector2.zero;
        detailRect.offsetMax = Vector2.zero;

        var detailLayout = roomDetailPanel.AddComponent<VerticalLayoutGroup>();
        detailLayout.spacing = 10;
        detailLayout.padding = new RectOffset(30, 30, 20, 20);
        detailLayout.childAlignment = TextAnchor.MiddleCenter;
        detailLayout.childForceExpandWidth = true;
        detailLayout.childForceExpandHeight = false;

        var detailTitleText = CreateTMPText("DetailTitle", roomDetailPanel.transform, "\u623F\u9593\u540D\u7A31", 30, Color.white);
        detailTitleText.fontStyle = FontStyles.Bold;
        detailTitleText.enableAutoSizing = true;
        detailTitleText.fontSizeMax = 30;
        detailTitleText.fontSizeMin = 18;

        var detailLevelText = CreateTMPText("DetailLevel", roomDetailPanel.transform, "Lv.1 / Lv.5", 24, new Color(0.8f, 0.8f, 0.8f));
        detailLevelText.enableAutoSizing = true;
        detailLevelText.fontSizeMax = 24;
        detailLevelText.fontSizeMin = 14;

        var detailEffectText = CreateTMPText("DetailEffect", roomDetailPanel.transform, "+1 \u7F50\u7F50/\u79D2", 24, new Color(1f, 0.82f, 0.15f));
        detailEffectText.enableAutoSizing = true;
        detailEffectText.fontSizeMax = 24;
        detailEffectText.fontSizeMin = 14;

        var detailCostText = CreateTMPText("DetailCost", roomDetailPanel.transform, "\u5347\u7D1A\uFF1A50 \u7F50\u7F50", 22, new Color(0.85f, 0.65f, 0.35f));
        detailCostText.enableAutoSizing = true;
        detailCostText.fontSizeMax = 22;
        detailCostText.fontSizeMin = 12;
        var detailActionBtn = CreateButton("DetailActionButton", roomDetailPanel.transform, "\u5347\u7D1A", new Color(0.46f, 0.36f, 0.80f), 26);
        var detailCloseBtn = CreateButton("DetailCloseButton", roomDetailPanel.transform, "\u95DC\u9589", new Color(0.35f, 0.35f, 0.40f), 24);

        var rdp = roomDetailPanel.AddComponent<UndergroundCatEmpire.RoomDetailPanel>();
        var rdpSO = new SerializedObject(rdp);
        SetSerializedReference(rdpSO, "titleText", detailTitleText);
        SetSerializedReference(rdpSO, "levelText", detailLevelText);
        SetSerializedReference(rdpSO, "effectText", detailEffectText);
        SetSerializedReference(rdpSO, "costText", detailCostText);
        SetSerializedReference(rdpSO, "actionButton", detailActionBtn);
        SetSerializedReference(rdpSO, "actionButtonText", detailActionBtn.GetComponentInChildren<TextMeshProUGUI>());
        SetSerializedReference(rdpSO, "closeButton", detailCloseBtn);
        SetSerializedReference(rdpSO, "panelRoot", roomDetailPanel);
        rdpSO.ApplyModifiedPropertiesWithoutUndo();

        roomDetailPanel.SetActive(false);

        // ===== EventSystem =====
        var eventSystemGO = new GameObject("EventSystem");
        eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Set camera background
        var camera = Camera.main;
        if (camera != null)
        {
            camera.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
            camera.clearFlags = CameraClearFlags.SolidColor;
        }

        // ===== Wire Manager References =====
        var gm = gameManagers.GetComponent<UndergroundCatEmpire.GameManager>();
        // Note: SerializeField references need to be wired via SerializedObject
        var so = new SerializedObject(gm);
        SetSerializedReference(so, "resourceManager", resourceMgr.GetComponent<UndergroundCatEmpire.ResourceManager>());
        SetSerializedReference(so, "catManager", catMgr.GetComponent<UndergroundCatEmpire.CatManager>());
        SetSerializedReference(so, "roomManager", roomMgr.GetComponent<UndergroundCatEmpire.RoomManager>());
        SetSerializedReference(so, "gridManager", gridMgr.GetComponent<UndergroundCatEmpire.GridManager>());
        SetSerializedReference(so, "eventManager", eventMgr.GetComponent<UndergroundCatEmpire.EventManager>());
        SetSerializedReference(so, "saveManager", saveMgr.GetComponent<UndergroundCatEmpire.SaveManager>());
        SetSerializedReference(so, "uiManager", uiMgr.GetComponent<UndergroundCatEmpire.UIManager>());
        so.ApplyModifiedPropertiesWithoutUndo();

        // ===== Wire UIManager References =====
        var uiMgrSO = new SerializedObject(uiMgr.GetComponent<UndergroundCatEmpire.UIManager>());
        SetSerializedReference(uiMgrSO, "cansText", cansText);
        SetSerializedReference(uiMgrSO, "cansPerSecondText", cansPerSecText);
        SetSerializedReference(uiMgrSO, "catCountText", catCountText);
        SetSerializedReference(uiMgrSO, "baseGridPanel", baseGridPanel.transform);
        SetSerializedReference(uiMgrSO, "actionPanel", actionPanel.transform);
        SetSerializedReference(uiMgrSO, "popupPanel", popupPanel);
        SetSerializedReference(uiMgrSO, "detailPanelRoot", roomDetailPanel);
        SetSerializedReference(uiMgrSO, "clickButton", clickButton);
        SetSerializedReference(uiMgrSO, "recruitButton", recruitButton);
        SetSerializedReference(uiMgrSO, "upgradeButton", upgradeButton);
        uiMgrSO.ApplyModifiedPropertiesWithoutUndo();

        // Ensure Scenes folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        // Save scene
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainScene.unity");

        Debug.Log("=== MainScene \u5EFA\u7ACB\u5B8C\u6210\uFF01===");
        Debug.Log("Canvas \u7D50\u69CB\uFF1ATopBar / BaseGridPanel(3x3) / ActionPanel / PopupPanel / RoomDetailPanel");
        Debug.Log("Manager \u7D50\u69CB\uFF1AGameManager \u5305\u542B\u6240\u6709\u5B50 Manager");
    }

    static void SetSerializedReference(SerializedObject so, string fieldName, Object target)
    {
        var prop = so.FindProperty(fieldName);
        if (prop != null)
            prop.objectReferenceValue = target;
    }

    static GameObject CreatePanel(string name, Transform parent, Color bgColor)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        var img = go.AddComponent<Image>();
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        img.color = bgColor;
        return go;
    }

    static TMP_Text CreateTMPText(string name, Transform parent, string text, int fontSize, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (_mainFont != null)
        {
            tmp.font = _mainFont;
        }
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = false;
        return tmp;
    }

    static Button CreateButton(string name, Transform parent, string label, Color bgColor, int fontSize = 24)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        img.color = bgColor;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.highlightedColor = bgColor * 1.15f;
        colors.pressedColor = bgColor * 0.85f;
        btn.colors = colors;

        var layoutElement = go.AddComponent<LayoutElement>();
        layoutElement.minHeight = 110;

        var textGO = new GameObject("Text", typeof(RectTransform));
        textGO.transform.SetParent(go.transform, false);
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(15, 0); // 15 side padding, 0 top/bottom
        textRect.offsetMax = new Vector2(-15, 0);
        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        if (_mainFont != null)
        {
            tmp.font = _mainFont;
        }
        tmp.fontStyle = FontStyles.Bold;
        tmp.text = label;
        tmp.fontSizeMax = fontSize;
        tmp.fontSizeMin = 12;
        tmp.enableAutoSizing = true; // Auto shrink text to fit button bounds!
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        return btn;
    }
}
#endif
