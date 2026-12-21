using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Builds the shop window prefab from the Cheese Shop UI sprites: Tools > Cheese Moon > Build Shop UI.
// Running it again overwrites the prefab. Drag the prefab into the scene once.
public static class ShopUIBuilder
{
    private const string PrefabPath = "Assets/Prefabs/Shop Canvas.prefab";
    private const string SpriteFolder = "Assets/Sprites/UI/Shop/";
    private const string FontPath = "Assets/TextMesh Pro/Fonts/Fredoka-Bold SDF.asset";

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 Left = new Vector2(0f, 0.5f);
    private static readonly Vector2 Right = new Vector2(1f, 0.5f);
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);
    private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

    // The other colours are in ShopUI.
    private static readonly Color Night = new Color32(0x1B, 0x1D, 0x2E, 0xFF);
    private static readonly Color Cream = new Color32(0xFF, 0xF4, 0xD6, 0xFF);
    private static readonly Color Orange = new Color32(0xE8, 0xA9, 0x3B, 0xFF);
    private static readonly Color ShadowOrange = new Color32(0xB9, 0x7A, 0x1C, 0xFF);
    private static readonly Color GoldText = new Color32(0xFF, 0xD4, 0x5C, 0xFF);

    private const int RowCount = 5;   // most items per tab that fit
    private const int PipCount = 4;   // most upgrade levels that fit

    private static TMP_FontAsset font;

    [MenuItem("Tools/Cheese Moon/Build Shop UI")]
    private static void Build()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Shop UI builder: stop Play Mode first.");
            return;
        }

        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        GameObject root = new GameObject("Shop Canvas", typeof(RectTransform));
        root.layer = 5;   // UI
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;   // above the HUD
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();
        ShopUI ui = root.AddComponent<ShopUI>();

        RectTransform window = Stretch(Create("Window", root.transform), 0f, 0f, 0f, 0f);
        CanvasGroup windowGroup = window.gameObject.AddComponent<CanvasGroup>();
        Color dimColor = new Color(Night.r, Night.g, Night.b, 0.65f);
        Image dim = AddImage(Stretch(Create("Dim", window), 0f, 0f, 0f, 0f), null, dimColor);
        dim.raycastTarget = true;   // blocks clicks behind the shop
        RectTransform panel = Place(Create("Panel", window), Center, Vector2.zero, new Vector2(1560f, 880f));
        AddSliced(panel, Sliced("Panel"), Color.white);

        Link(ui, "window", window.gameObject);
        Link(ui, "windowGroup", windowGroup);
        Link(ui, "panel", panel);

        BuildHeader(ui, panel);
        RectTransform body = Stretch(Create("Body", panel), 44f, 44f, 140f, 56f);
        BuildList(ui, body);
        RectTransform details = Stretch(Create("Details", body), 484f, 0f, 0f, 0f);
        BuildCard(ui, details);
        BuildUpgrades(ui, details);

        window.gameObject.SetActive(false);
        Save(root);
    }

    // ---------- Parts of the window ----------

    private static void BuildHeader(ShopUI ui, RectTransform panel)
    {
        RectTransform header = Anchor(Create("Header", panel), TopLeft, TopRight, new Vector2(44f, -120f), new Vector2(-44f, -36f));
        AddImage(Place(Create("Shop Icon", header), Left, Vector2.zero, new Vector2(64f, 64f)), Icon("Icon_Shop"), Orange);
        AddText(Place(Create("Title", header), Left, new Vector2(84f, 0f), new Vector2(300f, 84f)), "Base Shop", 52f, ShopUI.Brown, TextAlignmentOptions.Left);

        Link(ui, "collectorTab", BuildTab(header, "Collector", 410f));
        Link(ui, "backpackTab", BuildTab(header, "Backpack", 664f));
        Link(ui, "activeTab", Sliced("Button_Small"));
        Link(ui, "idleTab", Sliced("Button_Close"));

        RectTransform close = Place(Create("Close Button", header), Right, Vector2.zero, new Vector2(76f, 76f));
        Button closeButton = AddButton(close, Sliced("Button_Close"), null);
        AddImage(Place(Create("Icon", close), Center, Vector2.zero, new Vector2(34f, 34f)), Icon("Icon_Close"), ShopUI.Brown);

        RectTransform pill = Place(Create("Gold Pill", header), Right, new Vector2(-100f, 0f), new Vector2(220f, 76f));
        AddSliced(pill, Sliced("Pill_Gold"), Color.white);
        AddRow(pill, 10f, TextAnchor.MiddleCenter).padding = new RectOffset(22, 22, 0, 0);
        Fixed(AddImage(Create("Coin", pill), Icon("Icon_Coin"), Color.white), 44f, 44f);
        TMP_Text gold = AddText(Create("Gold", pill), "0", 36f, GoldText, TextAlignmentOptions.Center);

        Link(ui, "goldText", gold);
        Link(ui, "closeButton", closeButton);
    }

    private static Button BuildTab(RectTransform header, string title, float x)
    {
        RectTransform tab = Place(Create(title + " Tab", header), Left, new Vector2(x, 0f), new Vector2(240f, 72f));
        Button button = AddButton(tab, Sliced("Button_Close"), null);
        AddText(Stretch(Create("Label", tab), 10f, 10f, 4f, 8f), title, 30f, ShopUI.Brown, TextAlignmentOptions.Center);
        return button;
    }

    private static void BuildList(ShopUI ui, RectTransform body)
    {
        RectTransform list = Anchor(Create("Item List", body), Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(460f, 0f));
        AddSliced(list, Sliced("Card_Soft"), Color.white);
        TMP_Text title = AddText(Place(Create("Title", list), TopLeft, new Vector2(32f, -28f), new Vector2(396f, 30f)), "YOUR COLLECTOR", 22f, ShopUI.MidBrown, TextAlignmentOptions.Left);
        title.characterSpacing = 8f;

        RectTransform rows = Stretch(Create("Rows", list), 20f, 20f, 76f, 20f);
        VerticalLayoutGroup layout = rows.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 12f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        Link(ui, "listTitle", title);
        Link(ui, "equippedRow", Sliced("Row_Owned"));
        Link(ui, "nextRow", Sliced("Row_Next"));
        Link(ui, "lockedRow", Sliced("Row_Locked"));
        Link(ui, "checkIcon", Icon("Icon_Check"));
        Link(ui, "lockIcon", Icon("Icon_Lock"));

        Resize(ui, "rows", RowCount);
        for (int i = 0; i < RowCount; i++) BuildRow(ui, rows, i);
    }

    private static void BuildRow(ShopUI ui, RectTransform rows, int index)
    {
        RectTransform row = Create("Row " + (index + 1), rows);
        row.sizeDelta = new Vector2(420f, 100f);
        Button button = AddButton(row, Sliced("Row_Owned"), null);

        RectTransform badge = Place(Create("Badge", row), Left, new Vector2(18f, 0f), new Vector2(64f, 64f));
        Image badgeImage = AddSliced(badge, Sliced("Badge_White"), ShopUI.Green);
        TMP_Text number = AddText(Stretch(Create("Number", badge), 0f, 0f, 0f, 0f), (index + 1).ToString(), 32f, Cream, TextAlignmentOptions.Center);
        Image badgeIcon = AddImage(Place(Create("Icon", badge), Center, Vector2.zero, new Vector2(34f, 34f)), Icon("Icon_Check"), Color.white);

        TMP_Text nameText = AddText(Place(Create("Name", row), Left, new Vector2(98f, 14f), new Vector2(260f, 40f)), "Collector", 30f, ShopUI.Brown, TextAlignmentOptions.Left);
        TMP_Text statusText = AddText(Place(Create("Status", row), Left, new Vector2(98f, -20f), new Vector2(260f, 30f)), "Equipped", 22f, ShopUI.Green, TextAlignmentOptions.Left);
        Image marker = AddImage(Place(Create("Selected", row), Right, new Vector2(-22f, 0f), new Vector2(36f, 36f)), Icon("Icon_Arrow"), ShopUI.Brown);

        string path = $"rows.Array.data[{index}].";
        Link(ui, path + "button", button);
        Link(ui, path + "badge", badgeImage);
        Link(ui, path + "number", number);
        Link(ui, path + "icon", badgeIcon);
        Link(ui, path + "title", nameText);
        Link(ui, path + "status", statusText);
        Link(ui, path + "marker", marker.gameObject);
    }

    private static void BuildCard(ShopUI ui, RectTransform details)
    {
        RectTransform card = Anchor(Create("Item Card", details), TopLeft, TopRight, new Vector2(0f, -412f), Vector2.zero);
        AddSliced(card, Sliced("Card_White"), Color.white);

        TMP_Text nameText = AddText(Place(Create("Name", card), TopLeft, new Vector2(40f, -34f), new Vector2(560f, 60f)), "Collector", 46f, ShopUI.Brown, TextAlignmentOptions.Left);
        TMP_Text description = AddText(Place(Create("Description", card), TopLeft, new Vector2(40f, -98f), new Vector2(560f, 72f)), "", 24f, ShopUI.MidBrown, TextAlignmentOptions.TopLeft);
        description.textWrappingMode = TextWrappingModes.Normal;
        Image icon = AddImage(Place(Create("Icon", card), TopRight, new Vector2(-40f, -34f), new Vector2(150f, 150f)), null, Color.white);
        icon.enabled = false;

        Link(ui, "nameText", nameText);
        Link(ui, "descriptionText", description);
        Link(ui, "icon", icon);

        // Each tab shows its own stats.
        RectTransform collectorStats = Stretch(Create("Collector Stats", card), 0f, 0f, 0f, 0f);
        Link(ui, "collectorStats", collectorStats.gameObject);
        BuildStat(ui, "radiusBar", collectorStats, "Dig size", 0);
        BuildStat(ui, "rateBar", collectorStats, "Speed", 1);
        BuildStat(ui, "reachBar", collectorStats, "Reach", 2);
        RectTransform backpackStats = Stretch(Create("Backpack Stats", card), 0f, 0f, 0f, 0f);
        Link(ui, "backpackStats", backpackStats.gameObject);
        BuildStat(ui, "capacityBar", backpackStats, "Capacity", 0);

        RectTransform buy = Place(Create("Buy Button", card), BottomRight, new Vector2(-40f, 36f), new Vector2(320f, 132f));
        Button buyButton = AddButton(buy, Sliced("Button_Big"), Sliced("Button_Big_Pressed"));
        RectTransform content = Stretch(Create("Content", buy), 16f, 16f, 10f, 26f);   // bottom margin: the button's shadow
        VerticalLayoutGroup column = content.gameObject.AddComponent<VerticalLayoutGroup>();
        column.childAlignment = TextAnchor.MiddleCenter;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandWidth = true;
        column.childForceExpandHeight = false;
        TMP_Text label = AddText(Create("Label", content), "Buy", 38f, ShopUI.Brown, TextAlignmentOptions.Center);
        RectTransform price = Create("Price", content);
        AddRow(price, 8f, TextAnchor.MiddleCenter);
        Fixed(AddImage(Create("Coin", price), Icon("Icon_Coin_Light"), Color.white), 34f, 34f);
        TMP_Text amount = AddText(Create("Amount", price), "0", 32f, ShopUI.Brown, TextAlignmentOptions.Center);

        Link(ui, "buyButton", buyButton);
        Link(ui, "buyLabel", label);
        Link(ui, "buyPriceRow", price.gameObject);
        Link(ui, "buyPrice", amount);
    }

    private static void BuildStat(ShopUI ui, string field, RectTransform parent, string label, int index)
    {
        RectTransform stat = Place(Create(label, parent), TopLeft, new Vector2(40f, -188f - index * 62f), new Vector2(580f, 52f));
        AddText(Place(Create("Label", stat), Left, Vector2.zero, new Vector2(140f, 52f)), label, 26f, ShopUI.Brown, TextAlignmentOptions.Left);

        RectTransform track = Place(Create("Track", stat), Left, new Vector2(150f, 0f), new Vector2(240f, 24f));
        AddSliced(track, Sliced("Bar_Track"), Color.white);
        RectTransform gain = Anchor(Create("Gain", track), Vector2.zero, new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero);
        AddSliced(gain, Sliced("Bar_Fill_White"), ShopUI.Green);
        RectTransform fill = Anchor(Create("Fill", track), Vector2.zero, new Vector2(0.4f, 1f), Vector2.zero, Vector2.zero);
        AddSliced(fill, Sliced("Bar_Fill_White"), ShadowOrange);

        TMP_Text value = AddText(Place(Create("Value", stat), Left, new Vector2(404f, 0f), new Vector2(176f, 52f)), "", 24f, ShopUI.Brown, TextAlignmentOptions.Left);

        Link(ui, field + ".fill", fill);
        Link(ui, field + ".gain", gain);
        Link(ui, field + ".value", value);
    }

    private static void BuildUpgrades(ShopUI ui, RectTransform details)
    {
        RectTransform upgrades = Anchor(Create("Upgrades", details), Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 248f));
        Link(ui, "upgrades", upgrades.gameObject);
        BuildUpgradeCard(ui, "radiusCard", upgrades, "Mine Radius", Vector2.zero, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(-12f, 0f));
        BuildUpgradeCard(ui, "rateCard", upgrades, "Mine Rate", new Vector2(0.5f, 0f), Vector2.one, new Vector2(12f, 0f), Vector2.zero);
    }

    private static void BuildUpgradeCard(ShopUI ui, string field, RectTransform parent, string title,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        RectTransform card = Anchor(Create(title, parent), anchorMin, anchorMax, offsetMin, offsetMax);
        AddSliced(card, Sliced("Card_Soft"), Color.white);
        AddText(Place(Create("Title", card), TopLeft, new Vector2(32f, -28f), new Vector2(260f, 40f)), title, 32f, ShopUI.Brown, TextAlignmentOptions.Left);

        RectTransform pips = Place(Create("Pips", card), TopRight, new Vector2(-32f, -36f), new Vector2(200f, 24f));
        AddRow(pips, 8f, TextAnchor.MiddleRight);
        Resize(ui, field + ".pips", PipCount);
        for (int i = 0; i < PipCount; i++)
        {
            Image pip = AddSliced(Create("Pip " + (i + 1), pips), Sliced("Pip_White"), ShopUI.Disabled);
            Fixed(pip, 40f, 22f);
            Link(ui, $"{field}.pips.Array.data[{i}]", pip);
        }

        TMP_Text value = AddText(Place(Create("Value", card), TopLeft, new Vector2(32f, -84f), new Vector2(420f, 40f)), "", 28f, ShopUI.MidBrown, TextAlignmentOptions.Left);

        RectTransform buy = Anchor(Create("Buy Button", card), Vector2.zero, new Vector2(1f, 0f), new Vector2(32f, 28f), new Vector2(-32f, 108f));
        Button button = AddButton(buy, Sliced("Button_Small"), Sliced("Button_Small_Pressed"));
        TMP_Text label = AddText(Stretch(Create("Label", buy), 10f, 10f, 6f, 18f), "Buy", 30f, ShopUI.Brown, TextAlignmentOptions.Center);

        Link(ui, field + ".value", value);
        Link(ui, field + ".button", button);
        Link(ui, field + ".label", label);
    }

    private static void Save(GameObject root)
    {
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool saved);
        Object.DestroyImmediate(root);

        if (!saved)
        {
            Debug.LogError("Shop UI builder: could not save " + PrefabPath);
            return;
        }
        Debug.Log("Shop UI builder: saved " + PrefabPath);
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
    }

    // ---------- Helpers ----------

    private static RectTransform Create(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;   // UI
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        return rect;
    }

    // Pinned to one point of the parent; that point is also the pivot.
    private static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static RectTransform Anchor(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return rect;
    }

    // Fills the parent, minus a margin on each side.
    private static RectTransform Stretch(RectTransform rect, float left, float right, float top, float bottom)
    {
        return Anchor(rect, Vector2.zero, Vector2.one, new Vector2(left, bottom), new Vector2(-right, -top));
    }

    private static Image AddImage(RectTransform rect, Sprite sprite, Color color)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    // 9-sliced, with the README's Pixels Per Unit Multiplier of 2.
    private static Image AddSliced(RectTransform rect, Sprite sprite, Color color)
    {
        Image image = AddImage(rect, sprite, color);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 2f;
        image.preserveAspect = false;
        return image;
    }

    private static TMP_Text AddText(RectTransform rect, string text, float size, Color color, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    // With a pressed sprite it uses Sprite Swap (Button_Disabled when it can't be pressed),
    // otherwise the default colour tint.
    private static Button AddButton(RectTransform rect, Sprite sprite, Sprite pressed)
    {
        Image image = AddSliced(rect, sprite, Color.white);
        image.raycastTarget = true;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        // Never selected by a click, so Enter or Space can't press it again.
        button.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };

        if (pressed != null)
        {
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState { pressedSprite = pressed, disabledSprite = Sliced("Button_Disabled") };
        }
        return button;
    }

    private static HorizontalLayoutGroup AddRow(RectTransform rect, float spacing, TextAnchor alignment)
    {
        HorizontalLayoutGroup row = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.spacing = spacing;
        row.childAlignment = alignment;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;
        return row;
    }

    private static void Fixed(Component target, float width, float height)
    {
        LayoutElement element = target.gameObject.AddComponent<LayoutElement>();
        element.preferredWidth = width;
        element.preferredHeight = height;
    }

    private static Sprite Sliced(string name)
    {
        return LoadSprite(SpriteFolder + "Sliced/" + name + ".png");
    }

    private static Sprite Icon(string name)
    {
        return LoadSprite(SpriteFolder + "Icons/" + name + ".png");
    }

    // The sprites are in Multiple mode, so take the first sprite in the file.
    private static Sprite LoadSprite(string path)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite) return sprite;
        }
        Debug.LogError("Shop UI builder: no sprite in " + path);
        return null;
    }

    private static void Resize(Object target, string field, int size)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).arraySize = size;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // Fills in a private [SerializeField] of a component.
    private static void Link(Object target, string field, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogError("Shop UI builder: " + target.GetType().Name + " has no field " + field);
            return;
        }
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
