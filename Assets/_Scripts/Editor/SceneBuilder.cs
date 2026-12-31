using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SceneBuilder
{
    const string ROOT = "Assets/graphics/";
    const string FONT_LIB = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    const string FONT_BALOO = "Assets/Fonts/Baloo2-ExtraBold SDF.asset";
    const string STEAM_MAT = "Assets/_Scripts/UI/CookingSteam.mat";

    static Material EnsureSteamMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(STEAM_MAT);
        if (mat == null)
        {
            mat = new Material(Shader.Find("UI/CookingSteam"));
            AssetDatabase.CreateAsset(mat, STEAM_MAT);
        }
        return mat;
    }


    static readonly Dictionary<string, string> FolderMap = new Dictionary<string, string>
    {
        { "home/", "Home/home/" },
        { "inventory_ui/", "Home/inventory_ui/" },
        { "menu_ui/", "Home/menu_ui/" },
        { "setting/", "Home/setting/" },
        { "shop_ui/", "Home/shop_ui/" },
        { "loss/", "Gameplay/loss/" },
        { "ui_play/", "Gameplay/ui_play/" },
        { "ui_play2/", "Gameplay/ui_play2/" },
        { "ui_start/", "Gameplay/ui_start/" },
        { "win/", "Gameplay/win/" },
        { "map/", "Map/" },
        { "loading/", "Loading/" },
        { "ui_common/", "Common/" },
    };

    static string ResolvePath(string rel)
    {
        foreach (var kv in FolderMap)
        {
            if (rel.StartsWith(kv.Key))
            {
                return ROOT + kv.Value + rel.Substring(kv.Key.Length);
            }
        }
        return ROOT + rel;
    }

    static TMP_FontAsset fontLib, fontBaloo;

    static void EnsureFonts()
    {
        if (fontLib == null) fontLib = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_LIB);
        if (fontBaloo == null) fontBaloo = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_BALOO);
        if (fontBaloo == null) Debug.LogError("Missing Baloo font asset: " + FONT_BALOO);
    }

    static Sprite LoadSprite(string rel)
    {
        string path = ResolvePath(rel);
        Sprite result = null;
        foreach (var a in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (a is Sprite s)
            {
                if (result == null || s.name.EndsWith("_0")) result = s;
                if (s.name.EndsWith("_0")) return s;
            }
        }
        if (result == null) Debug.LogError("Missing sprite: " + path);
        return result;
    }

    static Sprite LoadNamedSprite(string rel, string spriteName)
    {
        string path = ResolvePath(rel);
        foreach (var a in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (a is Sprite s && s.name == spriteName)
            {
                return s;
            }
        }
        Debug.LogError("Missing sprite: " + path + " (" + spriteName + ")");
        return null;
    }

    static Canvas CreateCanvas()
    {
        var go = new GameObject("[UI]", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>();
        var cam = Camera.main;
        if (cam != null)
        {
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = cam;
            c.planeDistance = 5f;
        }
        else
        {
            c.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        c.pixelPerfect = false;
        c.sortingOrder = 0;
        var cs = go.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        cs.referencePixelsPerUnit = 100f;
        return c;
    }

    static void AddCurrencyDisplay(Transform parent, TMP_Text coinText, TMP_Text cashText)
    {
        var display = parent.gameObject.AddComponent<CurrencyDisplay>();
        var so = new SerializedObject(display);
        so.FindProperty("coinText").objectReferenceValue = coinText;
        so.FindProperty("cashText").objectReferenceValue = cashText;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static RectTransform CreateSafeZone(Transform canvas)
    {
        var go = new GameObject("SafeZone16x9", typeof(RectTransform));
        go.transform.SetParent(canvas, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(1920f, 1080f);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        go.AddComponent<SafeZone16x9>();
        go.AddComponent<RectMask2D>();
        return rt;
    }

    static RectTransform CreateStretchRoot(Transform parent, string name, bool active = true)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        go.SetActive(active);
        return rt;
    }

    static RectTransform CreateRect(Transform parent, string name, float left, float top, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(left + w * 0.5f - 960f, 540f - (top + h * 0.5f));
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    static Image AddImage(Transform parent, string name, string rel, float left, float top, float w, float h, bool raycast = false, Color? color = null)
    {
        var rt = CreateRect(parent, name, left, top, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        if (rel != null) img.sprite = LoadSprite(rel);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.raycastTarget = raycast;
        img.color = color ?? Color.white;
        return img;
    }

    static Image AddFullImage(Transform parent, string name, string rel, bool raycast = false, Color? color = null)
    {
        var rt = CreateStretchRoot(parent, name, true);
        // stretch child of full-stretch root: make it fill the parent
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var img = rt.gameObject.AddComponent<Image>();
        if (rel != null) img.sprite = LoadSprite(rel);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.raycastTarget = raycast;
        img.color = color ?? Color.white;
        return img;
    }

    static RawImage AddRaw(Transform parent, string name, string textureRel, float left, float top, float w, float h, Rect uv)
    {
        var rt = CreateRect(parent, name, left, top, w, h);
        var ri = rt.gameObject.AddComponent<RawImage>();
        string path = ResolvePath(textureRel);
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
                if (o is Texture2D t) { tex = o as Texture2D; break; }
        }
        ri.texture = tex;
        ri.uvRect = uv;
        ri.raycastTarget = false;
        return ri;
    }

    static Image AddOverlay(Transform parent, float alpha = 0.55f, bool raycast = true)
    {
        return AddFullImage(parent, "Overlay", null, raycast, new Color(0f, 0f, 0f, alpha));
    }

    static void AddStarWithOutline(Transform parent, string name, string iconRel, string whiteRel, float left, float top, float w, float h, float outline)
    {
        int dirs = 16;
        for (int i = 0; i < dirs; i++)
        {
            float ang = i * Mathf.PI * 2f / dirs;
            AddImage(parent, name + "_ol" + i, whiteRel, left + Mathf.Cos(ang) * outline, top + Mathf.Sin(ang) * outline, w, h);
        }
        AddImage(parent, name, iconRel, left, top, w, h);
    }

    static Button AddButton(Transform parent, string name, string rel, float left, float top, float w, float h)
    {
        var img = AddImage(parent, name, rel, left, top, w, h, true);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.None;
        img.gameObject.AddComponent<ButtonFX>();
        return b;
    }

    static void AddModalAnimator(GameObject root)
    {
        root.AddComponent<CanvasGroup>();
        root.AddComponent<ModalAnimator>();
    }

    static Button AddHitButton(Transform parent, string name, float left, float top, float w, float h, Transform fxTarget = null)
    {
        var img = AddImage(parent, name, null, left, top, w, h, true, new Color(0f, 0f, 0f, 0.001f));
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.None;
        var fx = img.gameObject.AddComponent<ButtonFX>();
        if (fxTarget != null)
        {
            var fxSo = new SerializedObject(fx);
            fxSo.FindProperty("scaleTarget").objectReferenceValue = fxTarget;
            fxSo.ApplyModifiedPropertiesWithoutUndo();
        }
        return b;
    }

    static void SetButtonFXIdle(Button b, float amplitude, float speed, float phase)
    {
        var so = new SerializedObject(b.GetComponent<ButtonFX>());
        so.FindProperty("idleAmplitude").floatValue = amplitude;
        so.FindProperty("idleSpeed").floatValue = speed;
        so.FindProperty("idlePhase").floatValue = phase;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Button MakeButton(Image img)
    {
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.None;
        return b;
    }

    static void WireScene(Button b, UIManager ui, string sceneName)
    {
        UnityEventTools.AddStringPersistentListener(b.onClick, ui.OnSwitchSceneClicked, sceneName);
    }

    static void WireModal(Button b, UIManager ui, GameObject modal)
    {
        UnityEventTools.AddObjectPersistentListener<GameObject>(b.onClick, ui.OnModalSwitchClicked, modal);
    }

    static TextMeshProUGUI AddTmp(Transform parent, string name, string text, TMP_FontAsset font, float fontSize, Color color, float left, float top, float w, float h, bool autoSize, float minSize, float maxSize, float scaleX = 1f)
    {
        var rt = CreateRect(parent, name, left, top, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.text = text;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        t.margin = Vector4.zero;
        t.enableAutoSizing = autoSize;
        if (autoSize)
        {
            t.fontSize = Mathf.Clamp(fontSize, minSize, maxSize);
            t.fontSizeMin = minSize;
            t.fontSizeMax = maxSize;
        }
        else
        {
            t.fontSize = fontSize;
            t.fontSizeMin = fontSize;
            t.fontSizeMax = fontSize;
        }
        t.fontStyle = FontStyles.Normal;
        if (Mathf.Abs(scaleX - 1f) > 0.001f)
        {
            rt.localScale = new Vector3(scaleX, 1f, 1f);
        }
        return t;
    }

    static TextMeshProUGUI AddTmpWithOutline(Transform parent, string name, string text, TMP_FontAsset font, float fontSize, Color fill, Color outline, float thickness, float left, float top, float w, float h, bool autoSize, float minSize, float maxSize, float scaleX = 1f, Color? shadow = null)
    {
        if (shadow.HasValue)
        {
            AddTmp(parent, name + "_shadow", text, font, fontSize, shadow.Value, left + thickness * 0.7f, top + thickness * 1.1f, w, h, autoSize, minSize, maxSize, scaleX);
        }
        float[] dxs = { -1f, 0f, 1f, -1f, 1f, -1f, 0f, 1f };
        float[] dys = { -1f, -1f, -1f, 0f, 0f, 1f, 1f, 1f };
        for (int i = 0; i < 8; i++)
        {
            AddTmp(parent, name + "_ol" + i, text, font, fontSize, outline, left + dxs[i] * thickness, top + dys[i] * thickness, w, h, autoSize, minSize, maxSize, scaleX);
        }
        return AddTmp(parent, name, text, font, fontSize, fill, left, top, w, h, autoSize, minSize, maxSize, scaleX);
    }

    static Camera CreateCamera()
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.4f;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 100f;
        var camData = go.AddComponent<UniversalAdditionalCameraData>();
        camData.renderPostProcessing = false;
        go.AddComponent<AudioListener>();
        go.AddComponent<AspectRatioEnforcer>();
        return cam;
    }

    static void CreateEventSystem()
    {
        new GameObject("[EventSystem]", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    static UIManager CreateUIManager()
    {
        var go = new GameObject("[UIManager]");
        return go.AddComponent<UIManager>();
    }

    static SpriteRenderer AddSprite(Transform parent, string name, string rel, float pxLeft, float pxTop, float z, int order = 0, bool flipX = false)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(rel);
        sr.sortingOrder = order;
        sr.color = Color.white;
        sr.flipX = flipX;
        float wpx = sr.sprite != null ? sr.sprite.rect.width : 1920f;
        float hpx = sr.sprite != null ? sr.sprite.rect.height : 1080f;
        float cx = pxLeft + wpx * 0.5f;
        float cy = pxTop + hpx * 0.5f;
        go.transform.position = new Vector3((cx - 960f) / 100f, (540f - cy) / 100f, z);
        go.transform.localScale = Vector3.one;
        return sr;
    }

    static Scene OpenFresh(string path)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        foreach (var root in scene.GetRootGameObjects()) UnityEngine.Object.DestroyImmediate(root);
        return scene;
    }

    static Scene CreateFresh(string path)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
        {
            AssetDatabase.DeleteAsset(path);
        }
        return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
    }

    // ===================== SETTINGS MODAL =====================
    static Slider AddSlider(Transform parent, string name, string trackRel, string fillRel, string handleRel, float left, float top, float w, float h)
    {
        var rt = CreateRect(parent, name, left, top, w, h);
        var slider = rt.gameObject.AddComponent<Slider>();
        slider.transition = Selectable.Transition.None;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;

        var bg = CreateStretchRoot(rt, "Background");
        var bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.sprite = LoadSprite(trackRel);
        bgImg.type = Image.Type.Simple;
        bgImg.raycastTarget = true;

        var fillArea = CreateStretchRoot(rt, "Fill Area");
        fillArea.offsetMin = new Vector2(5f, 2f);
        fillArea.offsetMax = new Vector2(-4f, -3f);
        var fill = CreateStretchRoot(fillArea, "Fill");
        var fillImg = fill.gameObject.AddComponent<Image>();
        fillImg.sprite = LoadSprite(fillRel);
        fillImg.type = Image.Type.Simple;
        fillImg.raycastTarget = false;

        var handleArea = CreateStretchRoot(rt, "Handle Slide Area");
        handleArea.offsetMin = new Vector2(5f, -8f);
        handleArea.offsetMax = new Vector2(-4f, 8f);
        var handle = CreateStretchRoot(handleArea, "Handle");
        handle.sizeDelta = new Vector2(49f, 0f);
        var handleImg = handle.gameObject.AddComponent<Image>();
        handleImg.sprite = LoadSprite(handleRel);
        handleImg.type = Image.Type.Simple;
        handleImg.raycastTarget = true;

        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImg;
        slider.value = 1f;
        return slider;
    }

    static GameObject BuildSettingsModal(Transform canvas, UIManager ui, float overlayAlpha = 0.917f)
    {
        var root = CreateStretchRoot(canvas, "SettingsModal");
        AddOverlay(root, overlayAlpha, true);
        AddImage(root, "Popup", "setting/settings_popup.png", 276, 248, 1284, 707);
        AddImage(root, "Header", "setting/settings_header.png", 415, 88, 996, 237);
        AddImage(root, "Title", "setting/CAI DAT.png", 738, 156, 359, 123);

        AddImage(root, "SoundIcon", "setting/sound_icon.png", 554, 366, 121, 103);
        AddImage(root, "MusicIcon", "setting/music_icon.png", 562, 489, 90, 86);
        AddImage(root, "VibrationIcon", "setting/vibration_icon.png", 532, 592, 138, 105);

        var soundSlider = AddSlider(root, "SoundSlider", "setting/sound_volume_slider.png", "setting/sound_volume_slider2.png", "setting/slider_handle.png", 727, 370, 589, 57);
        var musicSlider = AddSlider(root, "MusicSlider", "setting/music_volume_slider.png", "setting/music_volume_slider2.png", "setting/slider_handle.png", 725, 509, 589, 57);
        var vibrationSlider = AddSlider(root, "VibrationSlider", "setting/vibration_slider.png", "setting/vibration_slider2.png", "setting/slider_handle.png", 723, 648, 589, 57);

        AddImage(root, "LanguagePanel", "setting/language_panel.png", 681, 749, 467, 129);
        AddImage(root, "LanguageText", "setting/Tieng Viet.png", 768, 788, 291, 60);
        AddImage(root, "LeftArrow", "setting/left_arrow_button.png", 605, 771, 54, 89);
        AddImage(root, "RightArrow", "setting/right_arrow_button.png", 1167, 771, 54, 89);

        var close = AddButton(root, "CloseButton", "setting/close_button.png", 1404, 218, 146, 142);
        WireModal(close, ui, root.gameObject);

        var controller = root.gameObject.AddComponent<SettingsModalController>();
        var so = new SerializedObject(controller);
        so.FindProperty("soundSlider").objectReferenceValue = soundSlider;
        so.FindProperty("musicSlider").objectReferenceValue = musicSlider;
        so.FindProperty("vibrationSlider").objectReferenceValue = vibrationSlider;
        so.ApplyModifiedPropertiesWithoutUndo();

        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    // ===================== SHOP MODAL =====================
    static GameObject BuildShopModal(Transform canvas, UIManager ui, float overlayAlpha = 0.835f)
    {
        var root = CreateStretchRoot(canvas, "ShopModal");
        AddOverlay(root, overlayAlpha, true);
        AddImage(root, "ShopPanel", "shop_ui/shop_panel.png", 519, 214, 1311, 731);
        AddImage(root, "Shopkeeper", "shop_ui/shopkeeper_character.png", 96, 375, 640, 705);

        AddImage(root, "ShopHeader", "shop_ui/shop_header.png", 683, 46, 996, 237);
        AddImage(root, "ShopTitle", "shop_ui/shop_title.png", 991, 105, 402, 107);

        // slots
        AddImage(root, "Slot1", "shop_ui/shop_item_slot.png", 745, 321, 286, 291);
        AddImage(root, "Slot2", "shop_ui/shop_item_slot.png", 1043, 321, 286, 291);
        AddImage(root, "Slot3", "shop_ui/shop_item_slot.png", 1344, 321, 286, 291);

        // labels
        AddImage(root, "LabelPho", "shop_ui/pho.png", 845, 352, 84, 60);
        AddImage(root, "LabelChanh", "shop_ui/chanh.png", 1130, 360, 122, 37);
        AddImage(root, "LabelThitBo", "shop_ui/thit_bo.png", 1413, 363, 145, 51);

        // ingredients
        AddImage(root, "ItemPho", "shop_ui/rice_noodles.png", 768, 427, 238, 140);
        AddImage(root, "ItemChanh", "shop_ui/herbs.png", 1082, 404, 219, 164);
        AddImage(root, "ItemThitBo", "shop_ui/raw_beef_slices.png", 1381, 438, 202, 120);

        // price bars (buy buttons)
        var price1 = AddButton(root, "Price1", "shop_ui/shop_item_price.png", 766, 616, 253, 96);
        var price2 = AddButton(root, "Price2", "shop_ui/shop_item_price.png", 1062, 616, 253, 96);
        var price3 = AddButton(root, "Price3", "shop_ui/shop_item_price.png", 1366, 616, 253, 96);

        // bottom counters
        AddImage(root, "CoinCounter", "shop_ui/coin_counter.png", 868, 755, 294, 105);
        AddImage(root, "CoinIcon", "shop_ui/coin_icon.png", 814, 752, 110, 111);
        var coinPlusBtn = AddButton(root, "CoinPlus", "shop_ui/Layer 1025 copy.png", 1080, 781, 55, 53);
        var coinValue = AddTmp(root, "CoinValue", "1.250", fontBaloo, 50f, new Color(1f, 0.92f, 0.65f, 1f), 927f, 772.5f, 150f, 70f, false, 50f, 50f, 0.8f);
        AddImage(root, "CashCounter", "shop_ui/cash_counter.png", 1251, 756, 294, 105);
        AddImage(root, "CashIcon", "shop_ui/cash_icon.png", 1190, 751, 148, 106);
        var cashPlusBtn = AddButton(root, "CashPlus", "shop_ui/Layer 1065.png", 1464, 780, 55, 53);
        var cashValue = AddTmp(root, "CashValue", "150", fontBaloo, 50f, new Color(1f, 0.92f, 0.65f, 1f), 1341f, 773.5f, 120f, 70f, false, 50f, 50f, 0.8f);

        AddCurrencyDisplay(root, coinValue, cashValue);
        var shop = root.gameObject.AddComponent<ShopController>();
        var shopSo = new SerializedObject(shop);
        var itemButtons = shopSo.FindProperty("itemButtons");
        itemButtons.arraySize = 3;
        itemButtons.GetArrayElementAtIndex(0).objectReferenceValue = price1;
        itemButtons.GetArrayElementAtIndex(1).objectReferenceValue = price2;
        itemButtons.GetArrayElementAtIndex(2).objectReferenceValue = price3;
        shopSo.FindProperty("coinAddButton").objectReferenceValue = coinPlusBtn;
        shopSo.FindProperty("cashAddButton").objectReferenceValue = cashPlusBtn;
        shopSo.FindProperty("itemPrice").intValue = 150;
        shopSo.FindProperty("coinPack").intValue = 500;
        shopSo.FindProperty("cashPack").intValue = 50;
        shopSo.ApplyModifiedPropertiesWithoutUndo();

        var close = AddButton(root, "CloseButton", "shop_ui/shop_close_button.png", 1662, 182, 146, 142);
        WireModal(close, ui, root.gameObject);
        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    // ===================== MENU MODAL =====================
    static GameObject BuildMenuModal(Transform canvas, UIManager ui, float overlayAlpha = 0.917f)
    {
        var root = CreateStretchRoot(canvas, "MenuModal");
        AddOverlay(root, overlayAlpha, true);
        AddImage(root, "MenuPanel", "menu_ui/menu_panel.png", 211, 195, 1473, 821);

        // bottom coin/cash strip
        AddImage(root, "CoinPriceBackground", "menu_ui/coin_price_background.png", 507, 927, 847, 153);
        AddImage(root, "BottomCoinCounter", "menu_ui/coin_counter.png", 677, 968, 242, 85);
        AddImage(root, "BottomCoinIcon", "menu_ui/coin_icon.png", 633, 966, 91, 90);
        AddImage(root, "BottomCoinPlus", "menu_ui/Layer 1025 copy.png", 851, 989, 45, 43);
        var bottomCoinValue = AddTmp(root, "BottomCoinValue", "1.250", fontBaloo, 40f, new Color(1f, 0.92f, 0.65f, 1f), 727.5f, 982.5f, 118f, 56f, false, 40f, 40f, 0.8f);
        AddImage(root, "BottomCashCounter", "menu_ui/cash_counter.png", 991, 969, 242, 85);
        AddImage(root, "BottomCashIcon", "menu_ui/cash_icon.png", 941, 965, 121, 87);
        AddImage(root, "BottomCashPlus", "menu_ui/Layer 1025 copy.png", 1165, 989, 45, 43);
        var bottomCashValue = AddTmp(root, "BottomCashValue", "150", fontBaloo, 40f, new Color(1f, 0.92f, 0.65f, 1f), 1065.5f, 983.5f, 96f, 56f, false, 40f, 40f, 0.8f);
        AddCurrencyDisplay(root, bottomCoinValue, bottomCashValue);

        // 4 cards
        var cards = new[]
        {
            new { Name="CardTL", cx=432f, cy=288f, sx=454f, sy=321f, food="menu_ui/food_icon.png", fx=467f, fy=354f, fw=183f, fh=144f, px=694f, py=379f, ux=682f, uy=465f },
            new { Name="CardTR", cx=964f, cy=288f, sx=982f, sy=317f, food="menu_ui/food_icon2.png", fx=1001f, fy=361f, fw=177f, fh=133f, px=1226f, py=379f, ux=1214f, uy=465f },
            new { Name="CardBL", cx=429f, cy=615f, sx=447f, sy=644f, food="menu_ui/food_icon3.png", fx=474f, fy=680f, fw=174f, fh=140f, px=691f, py=706f, ux=679f, uy=792f },
            new { Name="CardBR", cx=964f, cy=615f, sx=987f, sy=644f, food="menu_ui/food_icon3.png", fx=1010f, fy=676f, fw=174f, fh=140f, px=1226f, py=706f, ux=1214f, uy=792f }
        };

        // star groups per card (origin of white bbox)
        var starGroups = new[]
        {
            new { ox=485f, oy=505f },
            new { ox=1012f, oy=497f },
            new { ox=480f, oy=824f },
            new { ox=1020f, oy=824f }
        };

        for (int i = 0; i < cards.Length; i++)
        {
            var c = cards[i];
            AddImage(root, c.Name + "_Bg", "menu_ui/menu_item_card.png", c.cx, c.cy, 500, 303);
            AddImage(root, c.Name + "_Slot", "menu_ui/menu_item_slot.png", c.sx, c.sy, 212, 217);
            AddImage(root, c.Name + "_Food", c.food, c.fx, c.fy, c.fw, c.fh);

            var g = starGroups[i];
            AddImage(root, c.Name + "_StarWhiteL", "ui_common/star_white.png", g.ox + 0f, g.oy + 7.5f, 51f, 47f);
            AddImage(root, c.Name + "_StarWhiteM", "ui_common/star_white.png", g.ox + 39.5f, g.oy + 0f, 65f, 61f);
            AddImage(root, c.Name + "_StarWhiteR", "ui_common/star_white.png", g.ox + 93f, g.oy + 6.5f, 51f, 47f);
            AddImage(root, c.Name + "_StarL", "menu_ui/star_rating.png", g.ox + 4f, g.oy + 11f, 43f, 40f);
            AddImage(root, c.Name + "_StarM", "menu_ui/star_rating.png", g.ox + 44f, g.oy + 4f, 56f, 53f);
            AddImage(root, c.Name + "_StarR", "menu_ui/star_rating.png", g.ox + 97f, g.oy + 10f, 43f, 40f);

            if (i == 0) AddImage(root, "NameTL", "menu_ui/Pho_bo.png", 711, 315, 143, 51);
            else if (i == 1) AddImage(root, "NameTR", "menu_ui/Banh_beo.png", 1218, 316, 195, 51);
            else if (i == 2) AddImage(root, "NameBL", "menu_ui/hu_tiu.png", 722, 649, 119, 44);
            else AddTmp(root, "NameBR", "Pho bo", fontBaloo, 56f, new Color(0.529f, 0.231f, 0.212f, 1f), 1238f, 644f, 152f, 60f, false, 56f, 56f, 0.813f);

            AddImage(root, c.Name + "_PriceBg", "menu_ui/menu_item_price.png", c.px, c.py, 191, 73);
            AddImage(root, c.Name + "_Coin", "menu_ui/coin_icon.png", c.px + 28f, c.py + 13f, 50f, 49f);
            AddTmp(root, c.Name + "_PriceText", "150", fontBaloo, 52f, new Color(0.553f, 0.298f, 0.239f, 1f), c.px + 77f, c.py + 6f, 91f, 63f, false, 52f, 52f, 0.78f);
            AddButton(root, c.Name + "_Upgrade", "menu_ui/menu_item_upgrade_button.png", c.ux, c.uy, 215, 79);
        }

        // header + title
        AddImage(root, "MenuHeader", "menu_ui/Layer 910.png", 438, 47, 996, 237);
        AddTmp(root, "MenuTitle", "THỰC ĐƠN", fontBaloo, 120f,
            new Color(0.988f, 0.749f, 0.137f, 1f), 739.5f, 126.5f, 400f, 100f, false, 120f, 120f, 0.676f);

        var close = AddButton(root, "CloseButton", "menu_ui/menu_close_button.png", 1491, 179, 146, 142);
        WireModal(close, ui, root.gameObject);
        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    // ===================== INVENTORY MODAL =====================
    static GameObject BuildInventoryModal(Transform canvas, UIManager ui, float overlayAlpha = 0.878f)
    {
        var root = CreateStretchRoot(canvas, "InventoryModal");
        var overlay = AddOverlay(root, overlayAlpha, true);
        var overlayBtn = MakeButton(overlay);
        WireModal(overlayBtn, ui, root.gameObject);

        AddImage(root, "Panel", "inventory_ui/inventory_panel.png", 0, 609, 1920, 471, true);
        float[] slotXs = { 61f, 433f, 797f, 1165f, 1536f };
        var itemButtons = new Button[3];
        for (var i = 0; i < slotXs.Length; i++)
        {
            var sx = slotXs[i];
            if (i < itemButtons.Length)
            {
                itemButtons[i] = AddButton(root, "Slot_" + sx, "inventory_ui/item_slot.png", sx, 828, 316, 236);
            }
            else
            {
                AddImage(root, "Slot_" + sx, "inventory_ui/item_slot.png", sx, 828, 316, 236);
            }
        }

        var itemIcons = new[]
        {
            AddImage(root, "ItemBeef", "inventory_ui/raw_beef_slices.png", 111, 886, 202, 120),
            AddImage(root, "ItemNoodles", "inventory_ui/rice_noodles.png", 464, 880, 238, 140),
            AddImage(root, "ItemHerbs", "shop_ui/herbs.png", 842, 862, 225, 168),
        };
        float[] countXs = { 231f, 590f, 957f };
        var itemCountGroups = new GameObject[itemIcons.Length];
        for (var i = 0; i < itemIcons.Length; i++)
        {
            var group = CreateStretchRoot(root, "CountGroup" + (i + 1));
            AddTmpWithOutline(group, "Count" + (i + 1), "X1", fontBaloo, 89f, new Color(0.514f, 0.208f, 0.208f, 1f), Color.white, 5f,
                countXs[i], 925f, 140f, 108f, false, 89f, 89f, 0.922f);
            itemCountGroups[i] = group.gameObject;
        }
        for (var i = 0; i < itemIcons.Length; i++)
        {
            itemIcons[i].gameObject.SetActive(false);
            itemCountGroups[i].SetActive(false);
        }

        AddImage(root, "KhoDoText", "inventory_ui/kho_do.png", 296, 645, 288, 79);
        var iconBtn = AddButton(root, "InventoryIcon", "inventory_ui/inventory_icon.png", 66, 529, 204, 219);
        WireModal(iconBtn, ui, root.gameObject);

        var inventory = root.gameObject.AddComponent<InventoryController>();
        var invSo = new SerializedObject(inventory);
        var iconsProp = invSo.FindProperty("itemIcons");
        iconsProp.arraySize = itemIcons.Length;
        for (var i = 0; i < itemIcons.Length; i++)
        {
            iconsProp.GetArrayElementAtIndex(i).objectReferenceValue = itemIcons[i];
        }
        var groupsProp = invSo.FindProperty("itemCountGroups");
        groupsProp.arraySize = itemCountGroups.Length;
        for (var i = 0; i < itemCountGroups.Length; i++)
        {
            groupsProp.GetArrayElementAtIndex(i).objectReferenceValue = itemCountGroups[i];
        }
        var buttonsProp = invSo.FindProperty("itemButtons");
        buttonsProp.arraySize = itemButtons.Length;
        for (var i = 0; i < itemButtons.Length; i++)
        {
            buttonsProp.GetArrayElementAtIndex(i).objectReferenceValue = itemButtons[i];
        }
        invSo.ApplyModifiedPropertiesWithoutUndo();

        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    // ===================== HOME =====================
    public static string BuildHome()
    {
        EnsureFonts();
        string path = "Assets/Scenes/Home.unity";
        var scene = OpenFresh(path);

        CreateCamera();
        AddSprite(null, "bg_0", "home/bg.png", 0, 0, 0f, 0);
        AddSprite(null, "restaurant_building_01_0", "home/restaurant_building_01.png", 273, 127, -1f, 0);
        AddSprite(null, "restaurant_building_02_0", "home/restaurant_building_02.png", 1243, 65, -1f, 0);
        AddSprite(null, "restaurant_building_03_0", "home/restaurant_building_03.png", 811, 530, -1f, 0);
        var menuSign0 = AddSprite(null, "menu_0", "home/menu.png", 777.5f, 260.5f, -2f, 0);
        var menuSign2 = AddSprite(null, "menu_2", "home/menu.png", 1268.5f, 664.5f, -2f, 0);
        var menuSign3 = AddSprite(null, "menu_3", "home/menu.png", 1588.5f, 217.5f, -2f, 0);

        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();
        var safe = CreateSafeZone(canvas.transform);

        // click zones over menu signs to open Menu modal
        var zones = CreateStretchRoot(safe, "MenuClickZones");
        var zone0 = AddHitButton(zones, "MenuButton_0", 757, 237, 260, 300, menuSign0.transform);
        var zone2 = AddHitButton(zones, "MenuButton_2", 1248, 641, 260, 300, menuSign2.transform);
        var zone3 = AddHitButton(zones, "MenuButton_3", 1568, 194, 260, 300, menuSign3.transform);
        SetButtonFXIdle(zone0, 0.05f, 2.2f, 0f);
        SetButtonFXIdle(zone2, 0.05f, 2.2f, 2.094f);
        SetButtonFXIdle(zone3, 0.05f, 2.2f, 4.189f);

        var hud = CreateStretchRoot(safe, "HomeHUD");
        hud.gameObject.AddComponent<HudIntroAnimator>();

        // top bar
        AddImage(hud, "PlayerAvatar", "home/player_avatar.png", 33, 20, 166, 188);
        AddImage(hud, "ProfilePanel", "home/profile_panel.png", 181, 41, 345, 158);
        AddImage(hud, "CoinCounter", "home/coin_counter.png", 687, 35, 307, 109);
        AddImage(hud, "CoinIcon", "home/coin_icon.png", 631, 32, 115, 116);
        var coinAddBtn = AddButton(hud, "CoinAdd", "home/add_button.png", 908, 62, 57, 55);
        var coinValue = AddTmp(hud, "CoinValue", "1.250", fontBaloo, 54f, new Color(1f, 0.92f, 0.65f, 1f), 752f, 55f, 150f, 70f, false, 54f, 54f, 0.8f);
        AddImage(hud, "CashCounter", "home/cash_counter.png", 1127, 37, 307, 109);
        AddImage(hud, "CashIcon", "home/cash_icon.png", 1064, 32, 154, 111);
        var cashAddBtn = AddButton(hud, "CashAdd", "home/add_button.png", 1349, 62, 57, 55);
        var cashValue = AddTmp(hud, "CashValue", "150", fontBaloo, 54f, new Color(1f, 0.92f, 0.65f, 1f), 1224f, 57f, 120f, 70f, false, 54f, 54f, 0.8f);
        AddCurrencyDisplay(hud, coinValue, cashValue);
        var gearBtn = AddButton(hud, "SettingsButton", "home/Layer 751.png", 1602, 40, 136, 130);

        // bottom buttons
        AddImage(hud, "MapButtonBase", "home/map_button.png", 66, 849, 171, 184);
        var mapBtn = AddButton(hud, "MapButton", "home/map_icon.png", 51, 832, 181, 178);
        AddImage(hud, "InventoryButtonBase", "home/inventory_button.png", 1445, 880, 171, 184);
        var invBtn = AddButton(hud, "InventoryButton", "home/inventory_icon.png", 1456, 895, 149, 131);
        AddImage(hud, "ShopButtonBase", "home/inventory_button.png", 1700, 880, 171, 184);
        var shopBtn = AddButton(hud, "ShopButton", "home/shopping_cart_icon.png", 1705, 851, 163, 167);

        // modals
        var settingsModal = BuildSettingsModal(safe, ui);
        var menuModal = BuildMenuModal(safe, ui);
        var shopModal = BuildShopModal(safe, ui);
        var inventoryModal = BuildInventoryModal(safe, ui);

        WireScene(mapBtn, ui, "Maps");
        WireModal(gearBtn, ui, settingsModal);
        WireModal(invBtn, ui, inventoryModal);
        WireModal(shopBtn, ui, shopModal);
        WireModal(coinAddBtn, ui, shopModal);
        WireModal(cashAddBtn, ui, shopModal);
        WireModal(zone0, ui, menuModal);
        WireModal(zone2, ui, menuModal);
        WireModal(zone3, ui, menuModal);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Home rebuilt";
    }

    // ===================== MAPS =====================
    public static string BuildMaps()
    {
        EnsureFonts();
        string path = "Assets/Scenes/Maps.unity";
        var scene = OpenFresh(path);

        CreateCamera();
        var dim = new Color(0.45f, 0.45f, 0.45f, 1f);
        AddSprite(null, "map_0", "map/map.png", 0, 0, 0f, 0);
        var level1Building = AddSprite(null, "level_01_building_0", "map/level_01_building.png", 180, 333, -1f, 0);
        AddSprite(null, "level_02_building_0", "map/level_02_building.png", 847, 574, -1f, 0).color = dim;
        AddSprite(null, "level_03_building_0", "map/level_03_building.png", 1520, 131, -1f, 0).color = dim;
        AddSprite(null, "level1_0", "map/level1.png", 269, 655, -2f, 0).gameObject.AddComponent<IdlePulse>();
        AddSprite(null, "level2_0", "map/level2.png", 979, 819, -2f, 0).color = dim;
        AddSprite(null, "level3_0", "map/level3.png", 1597, 484, -2f, 0).color = dim;
        BuildLevelStars(1, 293.5f, 716f, Color.white);
        BuildLevelStars(2, 991f, 880f, dim);
        BuildLevelStars(3, 1647.5f, 570f, dim);

        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();
        var safe = CreateSafeZone(canvas.transform);

        var zones = CreateStretchRoot(safe, "LevelClickZones");
        var lv1 = AddHitButton(zones, "Level01Button", 180, 333, 407, 385, level1Building.transform);
        var lv2 = AddHitButton(zones, "Level02Button", 847, 560, 468, 325);
        var lv3 = AddHitButton(zones, "Level03Button", 1481, 131, 435, 470);
        lv2.gameObject.SetActive(false);
        lv3.gameObject.SetActive(false);

        var hud = CreateStretchRoot(safe, "MapHUD");
        hud.gameObject.AddComponent<HudIntroAnimator>();
        AddImage(hud, "PlayerAvatar", "home/player_avatar.png", 33, 20, 166, 188);
        AddImage(hud, "ProfilePanel", "home/profile_panel.png", 181, 41, 345, 158);
        AddImage(hud, "CoinCounter", "home/coin_counter.png", 687, 35, 307, 109);
        AddImage(hud, "CoinIcon", "home/coin_icon.png", 631, 32, 115, 116);
        var coinAddBtn = AddButton(hud, "CoinAdd", "home/add_button.png", 908, 62, 57, 55);
        var coinValue = AddTmp(hud, "CoinValue", "1.250", fontBaloo, 54f, new Color(1f, 0.92f, 0.65f, 1f), 752f, 55f, 150f, 70f, false, 54f, 54f, 0.8f);
        AddImage(hud, "CashCounter", "home/cash_counter.png", 1127, 37, 307, 109);
        AddImage(hud, "CashIcon", "home/cash_icon.png", 1064, 32, 154, 111);
        var cashAddBtn = AddButton(hud, "CashAdd", "home/add_button.png", 1349, 62, 57, 55);
        var cashValue = AddTmp(hud, "CashValue", "150", fontBaloo, 54f, new Color(1f, 0.92f, 0.65f, 1f), 1224f, 57f, 120f, 70f, false, 54f, 54f, 0.8f);
        AddCurrencyDisplay(hud, coinValue, cashValue);
        var gearBtn = AddButton(hud, "SettingsButton", "home/Layer 751.png", 1602, 40, 136, 130);

        AddImage(hud, "HomeButtonBase", "map/home_button.png", 66, 849, 171, 184);
        var homeBtn = AddButton(hud, "GoHomeButton", "map/home_icon.png", 60, 838, 183, 161);
        AddImage(hud, "InventoryButtonBase", "home/inventory_button.png", 1445, 880, 171, 184);
        var invBtn = AddButton(hud, "InventoryButton", "home/inventory_icon.png", 1456, 895, 149, 131);
        AddImage(hud, "ShopButtonBase", "home/inventory_button.png", 1700, 880, 171, 184);
        var shopBtn = AddButton(hud, "ShopButton", "home/shopping_cart_icon.png", 1705, 851, 163, 167);

        var settingsModal = BuildSettingsModal(safe, ui);
        var shopModal = BuildShopModal(safe, ui);
        var inventoryModal = BuildInventoryModal(safe, ui);

        WireScene(lv1, ui, "Start");
        WireScene(homeBtn, ui, "Home");
        WireModal(gearBtn, ui, settingsModal);
        WireModal(invBtn, ui, inventoryModal);
        WireModal(shopBtn, ui, shopModal);
        WireModal(coinAddBtn, ui, shopModal);
        WireModal(cashAddBtn, ui, shopModal);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Maps rebuilt";
    }

    static SpriteRenderer AddScaledSprite(Transform parent, string name, string rel, float centerX, float centerY, float width, float height, float z, Color color)
    {
        var sr = AddSprite(parent, name, rel, 0f, 0f, z, 0);
        if (sr.sprite != null)
        {
            var native = sr.sprite.rect;
            sr.transform.position = new Vector3((centerX - 960f) / 100f, (540f - centerY) / 100f, z);
            sr.transform.localScale = new Vector3(width / native.width, height / native.height, 1f);
        }
        sr.color = color;
        return sr;
    }

    static void BuildLevelStars(int level, float left, float top, Color tint)
    {
        const float w = 56f;
        const float h = 51f;
        const float gap = 6f;
        const float bgW = 64f;
        const float bgH = 59f;
        var root = new GameObject("Level" + level + "Stars");
        var stars = new SpriteRenderer[3];
        for (var i = 0; i < stars.Length; i++)
        {
            var centerX = left + i * (w + gap) + w * 0.5f;
            var centerY = top + h * 0.5f;
            AddScaledSprite(root.transform, "Level" + level + "StarBg" + (i + 1), "win/star_icon_white.png", centerX, centerY, bgW, bgH, -3f, tint);
            stars[i] = AddScaledSprite(root.transform, "Level" + level + "Star" + (i + 1), "win/star_empty.png", centerX, centerY, w, h, -3.1f, tint);
        }
        var display = root.AddComponent<MapStars>();
        var so = new SerializedObject(display);
        so.FindProperty("levelIndex").intValue = level;
        so.FindProperty("filledSprite").objectReferenceValue = LoadSprite("win/star_icon.png");
        so.FindProperty("emptySprite").objectReferenceValue = LoadSprite("win/star_empty.png");
        var arr = so.FindProperty("stars");
        arr.arraySize = stars.Length;
        for (var i = 0; i < stars.Length; i++)
        {
            arr.GetArrayElementAtIndex(i).objectReferenceValue = stars[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ===================== DIALOG (ui_play) =====================
    public static string BuildDialog()
    {
        EnsureFonts();
        string path = "Assets/Scenes/Dialog.unity";
        var scene = OpenFresh(path);

        CreateCamera();
        AddSprite(null, "bg_0", "ui_play/bg.png", 0, 0, 10f, 0);
        AddSprite(null, "glow_left_0", "ui_play/glow_left.png", 72, 219, 2f, 0);
        AddSprite(null, "glow_right_0", "ui_play/glow_right.png", 1427, 246, 2f, 0);
        AddSprite(null, "female_character_left_0", "ui_play/female_character_left.png", 72, 219, 1f, 0);
        AddSprite(null, "female_character_right_0", "ui_play/female_character_right_2.png", 1427, 246, 1f, 0);

        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();
        var safe = CreateSafeZone(canvas.transform);

        var root = CreateStretchRoot(safe, "DialogUI");
        var dialogueBox = AddImage(root, "DialogueBox", "ui_play/dialogue_box.png", 56, 657, 1810, 421);
        AddImage(root, "ArrowIcon", "ui_play/arrow_icon.png", 288, 707, 88, 57);
        var skipBtn = AddButton(root, "SkipButton", "ui_play/skip_button.png", 1628, 64, 157, 153);
        WireScene(skipBtn, ui, "Play");
        var dialogueText = AddTmp(root, "DialogueText", "", fontBaloo, 48f, new Color(0.35f, 0.20f, 0.13f, 1f), 330f, 800f, 1320f, 220f, false, 48f, 48f);
        var dialogue = dialogueBox.gameObject.AddComponent<DialogueController>();
        var dlgSo = new SerializedObject(dialogue);
        dlgSo.FindProperty("dialogueText").objectReferenceValue = dialogueText;
        dlgSo.FindProperty("nextSceneName").stringValue = "Play";
        var linesProp = dlgSo.FindProperty("lines");
        linesProp.arraySize = 3;
        linesProp.GetArrayElementAtIndex(0).stringValue = "Chị Hai: Xin chào! Hôm nay quán mình làm món gì vậy?";
        linesProp.GetArrayElementAtIndex(1).stringValue = "Đầu bếp: Hôm nay ta sẽ nấu món Phở Bò truyền thống nhé!";
        linesProp.GetArrayElementAtIndex(2).stringValue = "Chị Hai: Nghe thơm quá! Bắt đầu chuẩn bị nguyên liệu thôi nào!";
        dlgSo.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Dialog rebuilt";
    }

    // ===================== LOADING =====================
    public static string BuildLoading()
    {
        EnsureFonts();
        string path = "Assets/Scenes/Loading.unity";
        var scene = OpenFresh(path);

        var cam = CreateCamera();
        cam.orthographicSize = 5.4f;
        CreateEventSystem();
        var canvas = CreateCanvas();
        var safe = CreateSafeZone(canvas.transform);

        var root = CreateStretchRoot(safe, "LoadingUI");
        AddFullImage(root, "Background", "loading/bg_loading.png", false);
        AddImage(root, "Logo", "loading/logo.png", 633, 224, 646, 403);
        AddImage(root, "BowlBackground", "loading/thanh_loading.png", 726, 667, 468, 219);

        // masked bowl interior + wavy liquid
        var maskRT = CreateRect(root, "BowlMask", 726, 667, 468, 219);
        var maskImg = maskRT.gameObject.AddComponent<Image>();
        maskImg.sprite = LoadSprite("loading/bowl_mask.png");
        maskImg.raycastTarget = false;
        maskImg.preserveAspect = false;
        var maskComp = maskRT.gameObject.AddComponent<Mask>();
        maskComp.showMaskGraphic = false;

        var liqGo = new GameObject("BowlLiquid", typeof(RectTransform));
        liqGo.transform.SetParent(maskRT, false);
        var lrt = (RectTransform)liqGo.transform;
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.pivot = new Vector2(0.5f, 0.5f);
        lrt.sizeDelta = Vector2.zero;
        lrt.anchoredPosition = Vector2.zero;
        lrt.localScale = Vector3.one;
        var liqImg = liqGo.AddComponent<Image>();
        liqImg.sprite = LoadSprite("loading/liquid.png");
        liqImg.raycastTarget = false;
        liqImg.preserveAspect = false;
        liqImg.color = Color.white;
        liqImg.type = Image.Type.Filled;
        liqImg.fillMethod = Image.FillMethod.Vertical;
        liqImg.fillOrigin = (int)Image.OriginVertical.Bottom;
        liqImg.fillAmount = 0f;

        var loadingText = AddTmp(root, "LoadingText", "0%", fontBaloo, 82f, Color.white, 879.5f, 766.5f, 201f, 81f, false, 82f, 82f, 0.874f);

        var ctrlGo = new GameObject("LoadingController");
        var ctrl = ctrlGo.AddComponent<LoadingController>();
        var so = new SerializedObject(ctrl);
        so.FindProperty("loadingSpeed").floatValue = 0.33f;
        so.FindProperty("loadingLiquid").objectReferenceValue = liqImg;
        so.FindProperty("loadingText").objectReferenceValue = loadingText;
        so.FindProperty("homeSceneName").stringValue = "Home";
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(ctrl);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Loading rebuilt";
    }

    // ===================== START (ui_start) =====================
    public static string BuildStart()
    {
        EnsureFonts();
        string path = "Assets/Scenes/Start.unity";
        var scene = CreateFresh(path);

        CreateCamera();
        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();
        var safe = CreateSafeZone(canvas.transform);

        var root = CreateStretchRoot(safe, "StartUI");
        AddFullImage(root, "Background", "ui_start/bg_blur.png", false);
        AddImage(root, "LevelPopup", "ui_start/level_popup.png", 376, 238, 1229, 718);
        AddImage(root, "LevelHeader", "ui_start/level_panel.png", 528, 97, 857, 216);
        var levelTitle = AddImage(root, "LevelTitle", null, 820, 184, 288, 71);
        levelTitle.sprite = LoadNamedSprite("ui_start/LEVEL1.png", "LEVEL1_full");
        AddImage(root, "ChefCharacter", "ui_start/female_chef_character.png", 627, 308, 237, 565);
        AddImage(root, "FoodCard", "ui_start/food_card.png", 934, 319, 500, 491);
        AddImage(root, "FoodImage", "ui_start/food_image.png", 978, 330, 407, 340);
        AddImage(root, "Stars", "ui_start/star_rating.png", 1081, 582, 209, 85);
        AddImage(root, "DishName", "ui_start/Phở bò.png", 1083, 688, 218, 57);
        var playBtn = AddButton(root, "PlayButton", "ui_start/play_button.png", 1024, 771, 300, 110);
        var backBtn = AddButton(root, "BackButton", "ui_start/back_button.png", 280, 285, 157, 153);
        WireScene(playBtn, ui, "Dialog");
        WireScene(backBtn, ui, "Maps");
        root.gameObject.AddComponent<StartScreenAnimator>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Start created";
    }

    // ===================== PLAY (ui_play2) + WIN/LOSS =====================
    static GameObject BuildWinModal(Transform canvas, UIManager ui)
    {
        var root = CreateStretchRoot(canvas, "WinModal");
        AddOverlay(root, 0.89f, true);
        var light = AddImage(root, "Light", "win/light.png", 960f - 965f, 540f - 965f, 1930f, 1930f);
        light.color = new Color(1f, 1f, 1f, 0.60f);
        AddImage(root, "ResultPopup", "win/dish_result_popup.png", 427, 270, 1028, 672);
        AddImage(root, "ResultHeader", "win/dish_result_panel.png", 446, 90, 996, 237);
        AddImage(root, "ResultTitle", "win/Phở bò.png", 761, 159, 380, 108);
        AddImage(root, "Dish", "win/pho_bo_dish.png", 588, 277, 735, 613);

        // 3 stars with white sticker outline
        AddStarWithOutline(root, "StarLeft", "win/star_icon.png", "win/star_icon_white.png", 781f, 774f, 106f, 97f, 9f);
        AddStarWithOutline(root, "StarMid", "win/star_icon.png", "win/star_icon_white.png", 883f, 757f, 138f, 126f, 9f);
        AddStarWithOutline(root, "StarRight", "win/star_icon.png", "win/star_icon_white.png", 1011f, 771f, 106f, 97f, 9f);

        // sparkles
        AddImage(root, "GlowLeft", "win/glow_effect.png", 295, 200, 111, 140);
        AddImage(root, "GlowRightTop", "win/glow_effect.png", 1560, 169, 159, 200);
        AddImage(root, "GlowRightBottom", "win/glow_effect.png", 1517, 423, 80, 100);

        var retry = AddButton(root, "RetryButton", "loss/retry_button.png", 294, 290, 157, 153);
        var back = AddButton(root, "BackButton", "loss/back_button.png", 1437, 291, 157, 153);
        WireScene(retry, ui, "Play");
        WireScene(back, ui, "Start");

        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static GameObject BuildLossModal(Transform canvas, UIManager ui)
    {
        var root = CreateStretchRoot(canvas, "LossModal");
        AddOverlay(root, 0.905f, true);
        AddImage(root, "ResultPopup", "loss/dish_result_popup.png", 372, 154, 1178, 814);
        AddImage(root, "ResultHeader", "loss/dish_result_panel.png", 462, 44, 926, 221);
        AddImage(root, "ResultTitle", "loss/Phở bò.png", 747, 114, 380, 108);
        AddImage(root, "Dish", "loss/pho_bo_dish.png", 589, 251, 845, 569);
        AddImage(root, "Stars", "loss/star_rating.png", 786, 686, 356, 142);

        var retry = AddButton(root, "RetryButton", "loss/retry_button.png", 313, 238, 157, 153);
        var back = AddButton(root, "BackButton", "loss/back_button.png", 1465, 240, 157, 153);
        WireScene(retry, ui, "Play");
        WireScene(back, ui, "Maps");

        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static ScrollRect AddIngredientScroll(Transform root)
    {
        var scrollRt = CreateRect(root, "IngredientScroll", 1475f, 190f, 260f, 680f);
        var scroll = scrollRt.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;

        var viewportGo = new GameObject("Viewport", typeof(RectTransform));
        viewportGo.transform.SetParent(scrollRt, false);
        var viewportRt = (RectTransform)viewportGo.transform;
        viewportRt.anchorMin = Vector2.zero;
        viewportRt.anchorMax = Vector2.one;
        viewportRt.offsetMin = Vector2.zero;
        viewportRt.offsetMax = Vector2.zero;
        viewportRt.pivot = new Vector2(0.5f, 0.5f);
        var viewportImg = viewportGo.AddComponent<Image>();
        viewportImg.color = new Color(0f, 0f, 0f, 0.001f);
        viewportImg.raycastTarget = true;
        viewportGo.AddComponent<RectMask2D>();

        var contentGo = new GameObject("Content", typeof(RectTransform));
        contentGo.transform.SetParent(viewportRt, false);
        var contentRt = (RectTransform)contentGo.transform;
        contentRt.anchorMin = new Vector2(0f, 1f);
        contentRt.anchorMax = new Vector2(1f, 1f);
        contentRt.pivot = new Vector2(0.5f, 1f);
        contentRt.anchoredPosition = Vector2.zero;

        const float cellW = 252f;
        const float cellH = 217f;
        const float gap = 10f;
        const float topPad = 1f;
        var names = new[] { "IngBeef", "IngNoodles", "IngLime", "IngChili", "IngHerbs", "IngFreshHerbs" };
        var sprites = new[]
        {
            "ui_play2/raw_beef_slices.png",
            "ui_play2/rice_noodles.png",
            "ui_play2/lime_wedges.png",
            "ui_play2/red_chili2.png",
            "ui_play2/herbs.png",
            "ui_play2/fresh_herbs.png",
        };
        contentRt.sizeDelta = new Vector2(0f, topPad + names.Length * cellH + (names.Length - 1) * gap + 8f);

        scroll.viewport = viewportRt;
        scroll.content = contentRt;
        scroll.verticalNormalizedPosition = 1f;

        for (var i = 0; i < names.Length; i++)
        {
            var cellGo = new GameObject("Cell" + (i + 1), typeof(RectTransform));
            cellGo.transform.SetParent(contentRt, false);
            var cellRt = (RectTransform)cellGo.transform;
            cellRt.anchorMin = new Vector2(0.5f, 1f);
            cellRt.anchorMax = new Vector2(0.5f, 1f);
            cellRt.pivot = new Vector2(0.5f, 1f);
            cellRt.anchoredPosition = new Vector2(0f, -(topPad + i * (cellH + gap)));
            cellRt.sizeDelta = new Vector2(cellW, cellH);
            var cellBg = cellGo.AddComponent<Image>();
            cellBg.sprite = LoadSprite("ui_play2/food_card.png");
            cellBg.type = Image.Type.Simple;
            cellBg.raycastTarget = true;
            var cellButton = cellGo.AddComponent<Button>();
            cellButton.targetGraphic = cellBg;
            cellButton.transition = Selectable.Transition.None;
            cellGo.AddComponent<ButtonFX>();

            var iconGo = new GameObject(names[i], typeof(RectTransform));
            iconGo.transform.SetParent(cellGo.transform, false);
            var iconRt = (RectTransform)iconGo.transform;
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.pivot = new Vector2(0.5f, 0.5f);
            iconRt.anchoredPosition = new Vector2(-5f, -4.5f);
            var sprite = LoadSprite(sprites[i]);
            var sw = sprite != null ? sprite.rect.width : 128f;
            var sh = sprite != null ? sprite.rect.height : 128f;
            var fit = Mathf.Min(1f, Mathf.Min(210f / sw, 164f / sh));
            iconRt.sizeDelta = new Vector2(sw * fit, sh * fit);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sprite;
            iconImg.type = Image.Type.Simple;
            iconImg.raycastTarget = false;
        }

        return scroll;
    }

    static TextMeshProUGUI AddGuideText(Transform parent, string name, string text, float left, float top, float w, float h, float fontSize)
    {
        var rt = CreateRect(parent, name, left, top, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = fontBaloo;
        t.text = text;
        t.color = new Color(0.36f, 0.19f, 0.11f, 1f);
        t.alignment = TextAlignmentOptions.TopLeft;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.overflowMode = TextOverflowModes.Overflow;
        t.margin = Vector4.zero;
        t.enableAutoSizing = false;
        t.fontSize = fontSize;
        t.fontSizeMin = fontSize;
        t.fontSizeMax = fontSize;
        t.fontStyle = FontStyles.Normal;
        return t;
    }

    static GameObject AddTutorialStep(Transform root, int index, float hlLeft, float hlTop, float hlW, float hlH, float arrowLeft, float arrowTop, float arrowW, float arrowH, float arrowAngle, float capLeft, float capTop, float capW, float capH, string caption, float fontSize)
    {
        var step = CreateStretchRoot(root, "Step" + index);
        var hl = AddImage(step, "Highlight", null, hlLeft, hlTop, hlW, hlH);
        hl.color = new Color(1f, 0.92f, 0.5f, 0.16f);
        hl.raycastTarget = false;
        var arrow = AddImage(step, "Arrow", "home/mui_ten.png", arrowLeft, arrowTop, arrowW, arrowH);
        arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, arrowAngle);
        AddImage(step, "CaptionBg", "ui_play2/timeline_panel.png", capLeft, capTop, capW, capH);
        var txt = AddGuideText(step, "Caption", caption, capLeft + 26f, capTop + 16f, capW - 52f, capH - 32f, fontSize);
        txt.alignment = TextAlignmentOptions.Center;
        return step.gameObject;
    }

    static GameObject BuildTutorialModal(Transform canvas)
    {
        var root = CreateStretchRoot(canvas, "TutorialModal");
        var overlay = AddFullImage(root, "Overlay", null, true, new Color(0f, 0f, 0f, 0.55f));
        var overlayButton = overlay.gameObject.AddComponent<Button>();
        overlayButton.targetGraphic = overlay;
        overlayButton.transition = Selectable.Transition.None;

        AddTutorialStep(root, 1, 1467f, 182f, 276f, 696f, 1368f, 512f, 84f, 74f, 180f, 890f, 600f, 450f, 140f, "1. Chọn nguyên liệu\nBấm vào ô nguyên liệu ở thanh bên phải để thêm vào nồi.", 24f);
        AddTutorialStep(root, 2, 300f, 900f, 1000f, 135f, 918f, 812f, 84f, 74f, 90f, 640f, 662f, 620f, 140f, "2. Canh đúng thời điểm\nBấm nguyên liệu đúng thứ tự khi vạch vàng tới gần mốc thời gian (có dung sai).", 23f);
        AddTutorialStep(root, 3, 520f, 170f, 860f, 620f, 1350f, 430f, 84f, 74f, 0f, 1080f, 536f, 500f, 140f, "3. Thêm vào nồi\nNguyên liệu đúng sẽ xuất hiện trong nồi theo từng bước.", 24f);
        AddTutorialStep(root, 4, 620f, 38f, 600f, 72f, 888f, 120f, 84f, 74f, -90f, 1000f, 130f, 500f, 140f, "4. Thanh phạt trên cùng\nMỗi lỗi sai mất 1/3 thanh. Sai lần thứ 3 sẽ thua.", 24f);
        AddTutorialStep(root, 5, 1046f, 705f, 120f, 123f, 960f, 738f, 80f, 70f, 180f, 640f, 588f, 480f, 140f, "5. Hoàn thành\nĐủ 7 nguyên liệu, bấm nút nguồn khi tới mốc cuối để thắng.", 23f);
        AddTutorialStep(root, 6, 215f, 10f, 281f, 174f, 505f, 58f, 84f, 74f, 0f, 640f, 40f, 520f, 140f, "Cần xem lại?\nBấm HƯỚNG DẪN bất cứ lúc nào.", 24f);

        var footerBg = AddImage(root, "FooterBg", null, 735f, 988f, 450f, 56f);
        footerBg.color = new Color(0.1f, 0.05f, 0.02f, 0.75f);
        footerBg.raycastTarget = false;
        AddTmp(root, "FooterText", "1/6 - Ấn để tiếp tục", fontBaloo, 26f, Color.white, 735f, 988f, 450f, 56f, false, 26f, 26f, 0.95f);

        AddModalAnimator(root.gameObject);
        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    public static string BuildPlay()
    {
        EnsureFonts();
        string path = "Assets/Scenes/Play.unity";
        var scene = CreateFresh(path);

        CreateCamera();
        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();
        var safe = CreateSafeZone(canvas.transform);

        var root = CreateStretchRoot(safe, "PlayUI");
        safe.gameObject.AddComponent<PlaySceneAnimator>();
        var gameController = safe.gameObject.AddComponent<PlayGameController>();
        var gameSo = new SerializedObject(gameController);
        gameSo.FindProperty("levelIndex").intValue = 1;
        gameSo.FindProperty("starFilledSprite").objectReferenceValue = LoadSprite("win/star_icon.png");
        gameSo.FindProperty("starEmptySprite").objectReferenceValue = LoadSprite("win/star_empty.png");
        gameSo.ApplyModifiedPropertiesWithoutUndo();
        AddImage(root, "Background", "ui_play2/bg.png", -2, -20, 1922, 1080);
        AddRaw(root, "BackgroundBottom", "ui_play2/bg.png", 0, 1060, 1920, 20, new Rect(0f, 0f, 1f, 20f / 1080f));

        // left seasoning column
        AddImage(root, "SeasoningPanel", "ui_play2/seasoning_panel.png", 207, 254, 245, 618);
        AddImage(root, "SeasoningButton", "ui_play2/seasoning_button.png", 216, 188, 227, 244);
        AddImage(root, "SeasoningIcon", "ui_play2/seasoning_icon.png", 233, 189, 189, 196);
        var pepperShaker = AddImage(root, "PepperShaker", "ui_play2/pepper_shaker.png", 268, 441, 121, 176, true);
        var saltShaker = AddImage(root, "SaltShaker", "ui_play2/salt_shaker.png", 270, 638, 115, 182, true);
        foreach (var shaker in new[] { pepperShaker, saltShaker })
        {
            var shakerButton = shaker.gameObject.AddComponent<Button>();
            shakerButton.targetGraphic = shaker;
            shakerButton.transition = Selectable.Transition.None;
            shaker.gameObject.AddComponent<ButtonFX>();
        }

        // stove + pot + contents
        AddImage(root, "Stove", "ui_play2/stove.png", 558, 177, 669, 757);
        AddImage(root, "CookingPot", "ui_play2/cooking_pot.png", 467, 141, 871, 626);
        AddImage(root, "Water", "ui_play2/water.png", 630, 181, 545, 546);
        AddImage(root, "Water2", "ui_play2/water2.png", 630, 181, 545, 546);
        AddImage(root, "Noodles", "ui_play2/noodles.png", 665, 228, 476, 444);
        AddImage(root, "BeefInPot", "ui_play2/raw_beef_slices2.png", 865, 322, 239, 209);
        AddImage(root, "BeefCookedInPot", "ui_play2/beef_slices.png", 865, 322, 239, 209);
        AddImage(root, "HerbsInPot", "ui_play2/fresh_herbs.png", 718, 292, 211, 154);
        AddImage(root, "ChoppedHerbs", "ui_play2/chopped_herbs.png", 698, 434, 234, 130);
        AddImage(root, "ChiliInPot", "ui_play2/red_chili.png", 984, 464, 131, 162);
        AddImage(root, "PepperInPot", "ui_play2/pepper.png", 700, 335, 351, 258);
        AddImage(root, "SaltInPot", "ui_play2/salt.png", 719, 367, 286, 211);

        var steamRoot = CreateStretchRoot(root, "CookingSteam");
        var steamMaterial = EnsureSteamMaterial();
        for (var i = 0; i < CookingSteam.PuffCount; i++)
        {
            var puff = AddImage(steamRoot, "Steam" + (i + 1), "ui_play2/White steam/Smoke oil.png", 0f, 0f, 612f, 586f);
            puff.color = new Color(1f, 1f, 1f, 0f);
            puff.material = steamMaterial;
        }
        var steam = steamRoot.gameObject.AddComponent<CookingSteam>();
        var steamSo = new SerializedObject(steam);
        steamSo.FindProperty("spineOrigin").vector2Value = new Vector2(902f, 600f);
        steamSo.FindProperty("spineScale").floatValue = 0.42f;
        steamSo.FindProperty("peakAlpha").floatValue = 1f;
        steamSo.ApplyModifiedPropertiesWithoutUndo();
        steam.ApplyAt(0.8f);

        var powerOnBtn = AddButton(root, "StovePowerButton", "ui_play2/stove_power_button_on.png", 1056, 715, 100, 103);

        // right ingredient panel
        AddImage(root, "IngredientPanel", "ui_play2/ingredient_panel.png", 1374, 144, 455, 805);
        var ingredientScroll = AddIngredientScroll(root);
        AddImage(root, "IngredientHeader", "ui_play2/ingredient_header.png", 1261, 58, 647, 199);
        AddTmp(root, "IngredientTitle", "NGUYÊN LIỆU", fontBaloo, 48f, new Color(0.996f, 0.757f, 0.137f, 1f), 1453f, 166f, 286f, 37f, false, 48f, 48f);
        var panelArrow = AddImage(root, "PanelArrow", "ui_play2/panel_arrow.png", 1564, 912, 88, 55);
        panelArrow.raycastTarget = true;
        var arrowButton = panelArrow.gameObject.AddComponent<Button>();
        arrowButton.targetGraphic = panelArrow;
        arrowButton.transition = Selectable.Transition.None;
        panelArrow.gameObject.AddComponent<ButtonFX>();
        var arrowScroll = panelArrow.gameObject.AddComponent<ScrollArrowControl>();
        var arrowSo = new SerializedObject(arrowScroll);
        arrowSo.FindProperty("scrollRect").objectReferenceValue = ingredientScroll;
        arrowSo.ApplyModifiedPropertiesWithoutUndo();

        // top bar
        var backBtn = AddButton(root, "BackButton", "ui_start/back_button.png", 53, 24, 157, 153);
        var tutorialButton = AddButton(root, "TutorialButton", "ui_play2/tutorial_button.png", 225, 20, 261, 154);
        AddImage(root, "TimeBarTrack", "ui_play2/time_bar.png", 627, 45, 589, 57);
        var timeBarFill = AddImage(root, "TimeBarFill", "ui_play2/time_bar2.png", 632, 47, 580, 52);
        timeBarFill.type = Image.Type.Filled;
        timeBarFill.fillMethod = Image.FillMethod.Horizontal;
        timeBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        timeBarFill.fillAmount = 1f;

        // bottom timeline
        AddImage(root, "TimelinePanel", "ui_play2/timeline_panel.png", 201, 873, 1174, 207);
        AddImage(root, "TimelineBase", "ui_play2/ingredient_timeline.png", 305, 974, 971, 73);
        var timelineFill = AddImage(root, "TimelineFill", "ui_play2/ingredient_timeline2.png", 311, 979, 961, 63);
        timelineFill.type = Image.Type.Filled;
        timelineFill.fillMethod = Image.FillMethod.Horizontal;
        timelineFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        timelineFill.fillAmount = 0f;
        var timelineCursor = AddImage(root, "TimelineCursor", null, 307, 977.5f, 8, 66);
        timelineCursor.color = new Color(1f, 0.95f, 0.62f, 1f);
        timelineCursor.raycastTarget = false;
        float[] markerXs = { 342f, 560f, 665f, 850f, 890f, 1000f, 1183f, 1252f };
        for (int i = 0; i < markerXs.Length; i++)
        {
            AddImage(root, "TimelineMarker" + i, "ui_play2/timeline_marker.png", markerXs[i], 967, 22, 60);
        }
        AddImage(root, "TlNoodles", "ui_play2/rice_noodles_icon.png", 304, 908, 90, 53);
        AddImage(root, "TlBeef", "ui_play2/raw_beef_slices_icon.png", 531, 912, 76, 45);
        AddImage(root, "TlSalt", "ui_play2/salt_shaker_icon.png", 662, 902, 35, 62);
        AddImage(root, "TlHerbs", "ui_play2/herbs_icon.png", 797, 903, 98, 61);
        AddImage(root, "TlChili", "ui_play2/red_chili2_icon.png", 883, 898, 65, 65);
        AddImage(root, "TlFreshHerbs", "ui_play2/fresh_herbs_icon.png", 967, 901, 86, 63);
        AddImage(root, "TlPepper", "ui_play2/pepper_shaker_icon.png", 1178, 908, 35, 56);
        var powerOffBtn = AddButton(root, "TimelinePowerButton", "ui_play2/stove_power_button_off_icon.png", 1239, 911, 45, 47);

        foreach (var n in new[] { "Water2", "BeefCookedInPot", "Noodles", "BeefInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
        {
            var t = root.Find(n);
            if (t != null) t.gameObject.SetActive(false);
        }

        // modals
        var winModal = BuildWinModal(safe, ui);
        var lossModal = BuildLossModal(safe, ui);

        WireScene(backBtn, ui, "Start");

        var tutorialModal = BuildTutorialModal(safe);
        var tutorialController = safe.gameObject.AddComponent<PlayTutorialController>();
        var tutorialSo = new SerializedObject(tutorialController);
        tutorialSo.FindProperty("tutorialModal").objectReferenceValue = tutorialModal;
        tutorialSo.FindProperty("tutorialButton").objectReferenceValue = tutorialButton;
        tutorialSo.FindProperty("overlayButton").objectReferenceValue = tutorialModal.transform.Find("Overlay").GetComponent<Button>();
        tutorialSo.FindProperty("footerText").objectReferenceValue = tutorialModal.transform.Find("FooterText").GetComponent<TextMeshProUGUI>();
        tutorialSo.FindProperty("gameController").objectReferenceValue = gameController;
        tutorialSo.FindProperty("showOnStart").boolValue = true;
        tutorialSo.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Play created";
    }

    public static string BuildAll()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        EnsureFonts();
        var log = new List<string>();
        log.Add(BuildHome());
        log.Add(BuildMaps());
        log.Add(BuildDialog());
        log.Add(BuildLoading());
        log.Add(BuildStart());
        log.Add(BuildPlay());

        var paths = new[] { "Assets/Scenes/Loading.unity", "Assets/Scenes/Home.unity", "Assets/Scenes/Maps.unity", "Assets/Scenes/Dialog.unity", "Assets/Scenes/Start.unity", "Assets/Scenes/Play.unity" };
        var scenes = new List<EditorBuildSettingsScene>();
        foreach (var p in paths)
        {
            var guid = AssetDatabase.AssetPathToGUID(p);
            scenes.Add(new EditorBuildSettingsScene(p, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        return string.Join("; ", log);
    }
}
