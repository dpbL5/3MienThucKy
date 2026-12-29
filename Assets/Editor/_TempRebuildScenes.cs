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

public static class TempRebuildScenes
{
    const string ROOT = "Assets/do_an_tot_nghiep/";
    const string FONT_LIB = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    const string FONT_BALOO = "Assets/Fonts/Baloo2-ExtraBold SDF.asset";

    static TMP_FontAsset fontLib, fontBaloo;

    static void EnsureFonts()
    {
        if (fontLib == null) fontLib = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_LIB);
        if (fontBaloo == null) fontBaloo = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_BALOO);
        if (fontBaloo == null) Debug.LogError("Missing Baloo font asset: " + FONT_BALOO);
    }

    static Sprite LoadSprite(string rel)
    {
        string path = ROOT + rel;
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

    static Canvas CreateCanvas()
    {
        var go = new GameObject("[UI]", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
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
        string path = ROOT + textureRel;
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
        return b;
    }

    static Button AddHitButton(Transform parent, string name, float left, float top, float w, float h)
    {
        var img = AddImage(parent, name, null, left, top, w, h, true, new Color(0f, 0f, 0f, 0.001f));
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.None;
        return b;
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
        t.enableWordWrapping = false;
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

    static void AddTmpWithOutline(Transform parent, string name, string text, TMP_FontAsset font, float fontSize, Color fill, Color outline, float thickness, float left, float top, float w, float h, bool autoSize, float minSize, float maxSize, float scaleX = 1f, Color? shadow = null)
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
        AddTmp(parent, name, text, font, fontSize, fill, left, top, w, h, autoSize, minSize, maxSize, scaleX);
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
        go.AddComponent<UniversalAdditionalCameraData>();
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

        AddImage(root, "SoundTrack", "setting/sound_volume_slider.png", 727, 370, 589, 57);
        AddImage(root, "SoundFill", "setting/sound_volume_slider2.png", 732, 372, 580, 52);
        AddImage(root, "MusicTrack", "setting/music_volume_slider.png", 725, 509, 589, 57);
        AddImage(root, "MusicFill", "setting/music_volume_slider2.png", 730, 511, 580, 52);
        AddImage(root, "VibrationTrack", "setting/vibration_slider.png", 723, 648, 589, 57);
        AddImage(root, "VibrationFill", "setting/vibration_slider2.png", 728, 650, 580, 52);
        AddImage(root, "VibrationHandle", "setting/slider_handle.png", 979, 639, 49, 73);

        AddImage(root, "LanguagePanel", "setting/language_panel.png", 681, 749, 467, 129);
        AddImage(root, "LanguageText", "setting/Tieng Viet.png", 768, 788, 291, 60);
        AddImage(root, "LeftArrow", "setting/left_arrow_button.png", 605, 771, 54, 89);
        AddImage(root, "RightArrow", "setting/right_arrow_button.png", 1167, 771, 54, 89);

        var close = AddButton(root, "CloseButton", "setting/close_button.png", 1404, 218, 146, 142);
        WireModal(close, ui, root.gameObject);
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

        // price bars
        AddImage(root, "Price1", "shop_ui/shop_item_price.png", 766, 616, 253, 96);
        AddImage(root, "Price2", "shop_ui/shop_item_price.png", 1062, 616, 253, 96);
        AddImage(root, "Price3", "shop_ui/shop_item_price.png", 1366, 616, 253, 96);

        // bottom counters
        AddImage(root, "CoinCounter", "shop_ui/coin_counter.png", 868, 755, 294, 105);
        AddImage(root, "CoinIcon", "shop_ui/coin_icon.png", 814, 752, 110, 111);
        AddImage(root, "CoinPlus", "shop_ui/Layer 1025 copy.png", 1080, 781, 55, 53);
        AddImage(root, "CashCounter", "shop_ui/cash_counter.png", 1251, 756, 294, 105);
        AddImage(root, "CashIcon", "shop_ui/cash_icon.png", 1190, 751, 148, 106);
        AddImage(root, "CashPlus", "shop_ui/Layer 1065.png", 1464, 780, 55, 53);

        var close = AddButton(root, "CloseButton", "shop_ui/shop_close_button.png", 1662, 182, 146, 142);
        WireModal(close, ui, root.gameObject);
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
        AddImage(root, "BottomCashCounter", "menu_ui/cash_counter.png", 991, 969, 242, 85);
        AddImage(root, "BottomCashIcon", "menu_ui/cash_icon.png", 941, 965, 121, 87);
        AddImage(root, "BottomCashPlus", "menu_ui/Layer 1025 copy.png", 1165, 989, 45, 43);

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
            AddImage(root, c.Name + "_Upgrade", "menu_ui/menu_item_upgrade_button.png", c.ux, c.uy, 215, 79);

            if (i == 0)
            {
                AddImage(root, "ExtraStar1_White", "ui_common/star_white.png", 888f, 516f, 52f, 48f);
                AddImage(root, "ExtraStar1", "menu_ui/star_rating.png", 892f, 522f, 41f, 38f);
                AddImage(root, "ExtraStar2_White", "ui_common/star_white.png", 927f, 511f, 65f, 61f);
                AddImage(root, "ExtraStar2", "menu_ui/star_rating.png", 932f, 515f, 56f, 52f);
            }
        }

        // header + title
        AddImage(root, "MenuHeader", "menu_ui/Layer 910.png", 438, 47, 996, 237);
        AddTmp(root, "MenuTitle", "THỰC ĐƠN", fontBaloo, 120f,
            new Color(0.988f, 0.749f, 0.137f, 1f), 739.5f, 126.5f, 400f, 100f, false, 120f, 120f, 0.676f);

        var close = AddButton(root, "CloseButton", "menu_ui/menu_close_button.png", 1491, 179, 146, 142);
        WireModal(close, ui, root.gameObject);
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
        foreach (float sx in slotXs)
        {
            AddImage(root, "Slot_" + sx, "inventory_ui/item_slot.png", sx, 828, 316, 236);
        }
        var beefImg = AddImage(root, "Beef", "inventory_ui/raw_beef_slices.png", 111, 886, 202, 120);
        beefImg.color = new Color(1f, 1f, 1f, 0.82f);
        var noodleImg = AddImage(root, "Noodles", "inventory_ui/rice_noodles.png", 464, 880, 238, 140);
        noodleImg.color = new Color(1f, 1f, 1f, 0.88f);

        AddTmpWithOutline(root, "Count1", "X1", fontBaloo, 89f, new Color(0.514f, 0.208f, 0.208f, 1f), Color.white, 5f,
            231f, 925f, 140f, 108f, false, 89f, 89f, 0.922f);
        AddTmpWithOutline(root, "Count2", "X1", fontBaloo, 89f, new Color(0.514f, 0.208f, 0.208f, 1f), Color.white, 5f,
            590f, 928f, 140f, 108f, false, 89f, 89f, 0.922f);

        AddImage(root, "KhoDoText", "inventory_ui/kho_do.png", 296, 645, 288, 79);
        var iconBtn = AddButton(root, "InventoryIcon", "inventory_ui/inventory_icon.png", 66, 529, 204, 219);
        WireModal(iconBtn, ui, root.gameObject);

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

        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();

        // click zones over restaurants to open Menu modal
        var zones = CreateStretchRoot(canvas.transform, "BuildingClickZones");
        var zone1 = AddHitButton(zones, "MenuZone_Building01", 340, 250, 500, 440);
        var zone2 = AddHitButton(zones, "MenuZone_Building02", 1260, 220, 450, 370);
        var zone3 = AddHitButton(zones, "MenuZone_Building03", 890, 610, 410, 370);

        var hud = CreateStretchRoot(canvas.transform, "HomeHUD");

        // top bar
        AddImage(hud, "PlayerAvatar", "home/player_avatar.png", 33, 20, 166, 188);
        AddImage(hud, "ProfilePanel", "home/profile_panel.png", 181, 41, 345, 158);
        AddImage(hud, "CoinCounter", "home/coin_counter.png", 687, 35, 307, 109);
        AddImage(hud, "CoinIcon", "home/coin_icon.png", 631, 32, 115, 116);
        AddImage(hud, "CoinAdd", "home/add_button.png", 908, 62, 57, 55);
        AddImage(hud, "CashCounter", "home/cash_counter.png", 1127, 37, 307, 109);
        AddImage(hud, "CashIcon", "home/cash_icon.png", 1064, 32, 154, 111);
        AddImage(hud, "CashAdd", "home/add_button.png", 1349, 62, 57, 55);
        var gearBtn = AddButton(hud, "SettingsButton", "home/Layer 751.png", 1602, 40, 136, 130);

        // bottom buttons
        AddImage(hud, "MapButtonBase", "home/map_button.png", 66, 849, 171, 184);
        var mapBtn = AddButton(hud, "MapButton", "home/map_icon.png", 51, 832, 181, 178);
        AddImage(hud, "InventoryButtonBase", "home/inventory_button.png", 1445, 880, 171, 184);
        var invBtn = AddButton(hud, "InventoryButton", "home/inventory_icon.png", 1456, 895, 149, 131);
        AddImage(hud, "ShopButtonBase", "home/inventory_button.png", 1700, 880, 171, 184);
        var shopBtn = AddButton(hud, "ShopButton", "home/shopping_cart_icon.png", 1705, 851, 163, 167);

        // modals
        var settingsModal = BuildSettingsModal(canvas.transform, ui);
        var menuModal = BuildMenuModal(canvas.transform, ui);
        var shopModal = BuildShopModal(canvas.transform, ui);
        var inventoryModal = BuildInventoryModal(canvas.transform, ui);

        WireScene(mapBtn, ui, "Maps");
        WireModal(gearBtn, ui, settingsModal);
        WireModal(invBtn, ui, inventoryModal);
        WireModal(shopBtn, ui, shopModal);
        WireModal(zone1, ui, menuModal);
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
        AddSprite(null, "map_0", "map/map.png", 0, 0, 0f, 0);
        AddSprite(null, "level_01_building_0", "map/level_01_building.png", 180, 333, -1f, 0);
        AddSprite(null, "level_02_building_0", "map/level_02_building.png", 847, 574, -1f, 0);
        AddSprite(null, "level_03_building_0", "map/level_03_building.png", 1520, 131, -1f, 0);
        AddSprite(null, "level1_0", "map/level1.png", 269, 655, -2f, 0);
        AddSprite(null, "level2_0", "map/level2.png", 979, 819, -2f, 0);
        AddSprite(null, "level3_0", "map/level3.png", 1597, 484, -2f, 0);

        CreateEventSystem();
        var ui = CreateUIManager();
        var canvas = CreateCanvas();

        var zones = CreateStretchRoot(canvas.transform, "LevelClickZones");
        var lv1 = AddHitButton(zones, "Level01Button", 180, 320, 407, 395);
        var lv2 = AddHitButton(zones, "Level02Button", 847, 560, 468, 325);
        var lv3 = AddHitButton(zones, "Level03Button", 1481, 131, 435, 470);

        var hud = CreateStretchRoot(canvas.transform, "MapHUD");
        AddImage(hud, "PlayerAvatar", "home/player_avatar.png", 41, 18, 166, 188);
        AddImage(hud, "ProfilePanel", "home/profile_panel.png", 189, 39, 345, 158);
        AddImage(hud, "CoinCounter", "home/coin_counter.png", 695, 33, 307, 109);
        AddImage(hud, "CoinIcon", "home/coin_icon.png", 639, 30, 115, 116);
        AddImage(hud, "CoinAdd", "home/add_button.png", 916, 60, 57, 55);
        AddImage(hud, "CashCounter", "home/cash_counter.png", 1135, 35, 307, 109);
        AddImage(hud, "CashIcon", "home/cash_icon.png", 1072, 30, 154, 111);
        AddImage(hud, "CashAdd", "home/add_button.png", 1357, 60, 57, 55);
        var gearBtn = AddButton(hud, "SettingsButton", "home/Layer 751.png", 1610, 38, 136, 130);

        AddImage(hud, "HomeButtonBase", "map/home_button.png", 112, 856, 171, 184);
        var homeBtn = AddButton(hud, "GoHomeButton", "map/home_icon.png", 106, 845, 183, 161);
        AddImage(hud, "InventoryButtonBase", "home/inventory_button.png", 1456, 878, 171, 184);
        var invBtn = AddButton(hud, "InventoryButton", "home/inventory_icon.png", 1464, 893, 149, 131);
        AddImage(hud, "ShopButtonBase", "home/inventory_button.png", 1708, 878, 171, 184);
        var shopBtn = AddButton(hud, "ShopButton", "home/shopping_cart_icon.png", 1713, 849, 163, 167);

        var settingsModal = BuildSettingsModal(canvas.transform, ui);
        var shopModal = BuildShopModal(canvas.transform, ui);
        var inventoryModal = BuildInventoryModal(canvas.transform, ui);

        WireScene(homeBtn, ui, "Home");
        WireScene(lv1, ui, "Start");
        WireScene(lv2, ui, "Start");
        WireScene(lv3, ui, "Start");
        WireModal(gearBtn, ui, settingsModal);
        WireModal(invBtn, ui, inventoryModal);
        WireModal(shopBtn, ui, shopModal);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        return "Maps rebuilt";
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

        var root = CreateStretchRoot(canvas.transform, "DialogUI");
        AddImage(root, "DialogueBox", "ui_play/dialogue_box.png", 56, 657, 1810, 421);
        AddImage(root, "ArrowIcon", "ui_play/arrow_icon.png", 288, 707, 88, 57);
        var skipBtn = AddButton(root, "SkipButton", "ui_play/skip_button.png", 1628, 64, 157, 153);
        WireScene(skipBtn, ui, "Play");
        AddTmp(root, "DialogueText", "", fontLib, 48f, new Color(0.35f, 0.20f, 0.13f, 1f), 330f, 800f, 1320f, 220f, false, 48f, 48f);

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

        var root = CreateStretchRoot(canvas.transform, "LoadingUI");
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
        lrt.anchorMin = new Vector2(0f, 1f);
        lrt.anchorMax = new Vector2(0f, 1f);
        lrt.pivot = new Vector2(0f, 1f);
        lrt.sizeDelta = new Vector2(468f, 360f);
        lrt.anchoredPosition = new Vector2(0f, -219f);
        lrt.localScale = Vector3.one;
        var liqImg = liqGo.AddComponent<Image>();
        liqImg.sprite = LoadSprite("loading/liquid.png");
        liqImg.raycastTarget = false;
        liqImg.preserveAspect = false;
        liqImg.color = Color.white;

        var loadingText = AddTmp(root, "LoadingText", "0%", fontBaloo, 82f, Color.white, 879.5f, 766.5f, 201f, 81f, false, 82f, 82f, 0.874f);

        var ctrlGo = new GameObject("LoadingController");
        var ctrl = ctrlGo.AddComponent<LoadingController>();
        var so = new SerializedObject(ctrl);
        so.FindProperty("loadingSpeed").floatValue = 0.33f;
        so.FindProperty("loadingBowl").objectReferenceValue = null;
        so.FindProperty("loadingLiquid").objectReferenceValue = lrt;
        so.FindProperty("liquidStartY").floatValue = -219f;
        so.FindProperty("liquidEndY").floatValue = 93f;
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

        var root = CreateStretchRoot(canvas.transform, "StartUI");
        AddFullImage(root, "Background", "ui_start/bg_blur.png", false);
        AddImage(root, "LevelPopup", "ui_start/level_popup.png", 376, 238, 1229, 718);
        AddImage(root, "LevelHeader", "ui_start/level_panel.png", 528, 97, 857, 216);
        AddImage(root, "LevelTitle", "ui_start/LEVEL1.png", 820, 184, 288, 71);
        AddImage(root, "ChefCharacter", "ui_start/female_chef_character.png", 627, 308, 237, 565);
        AddImage(root, "FoodCard", "ui_start/food_card.png", 934, 319, 500, 491);
        AddImage(root, "FoodImage", "ui_start/food_image.png", 978, 330, 407, 340);
        AddImage(root, "Stars", "ui_start/star_rating.png", 1081, 582, 209, 85);
        AddImage(root, "DishName", "ui_start/Phở bò.png", 1083, 688, 218, 57);
        var playBtn = AddButton(root, "PlayButton", "ui_start/play_button.png", 1024, 771, 300, 110);
        var backBtn = AddButton(root, "BackButton", "ui_start/back_button.png", 280, 285, 157, 153);
        WireScene(playBtn, ui, "Dialog");
        WireScene(backBtn, ui, "Maps");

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

        var root = CreateStretchRoot(canvas.transform, "PlayUI");
        AddImage(root, "Background", "ui_play2/bg.png", -2, -20, 1922, 1080);
        AddRaw(root, "BackgroundBottom", "ui_play2/bg.png", 0, 1060, 1920, 20, new Rect(0f, 0f, 1f, 20f / 1080f));

        // left seasoning column
        AddImage(root, "SeasoningPanel", "ui_play2/seasoning_panel.png", 207, 254, 245, 618);
        AddImage(root, "SeasoningButton", "ui_play2/seasoning_button.png", 216, 188, 227, 244);
        AddImage(root, "SeasoningIcon", "ui_play2/seasoning_icon.png", 233, 189, 189, 196);
        AddImage(root, "PepperShaker", "ui_play2/pepper_shaker.png", 268, 441, 121, 176);
        AddImage(root, "SaltShaker", "ui_play2/salt_shaker.png", 270, 638, 115, 182);

        // stove + pot + contents
        AddImage(root, "Stove", "ui_play2/stove.png", 558, 177, 669, 757);
        AddImage(root, "CookingPot", "ui_play2/cooking_pot.png", 467, 141, 871, 626);
        AddImage(root, "Water2", "ui_play2/water2.png", 630, 181, 545, 546);
        AddImage(root, "Noodles", "ui_play2/noodles.png", 665, 228, 476, 444);
        AddImage(root, "BeefInPot", "ui_play2/raw_beef_slices2.png", 865, 322, 239, 209);
        AddImage(root, "HerbsInPot", "ui_play2/fresh_herbs.png", 718, 292, 211, 154);
        AddImage(root, "ChoppedHerbs", "ui_play2/chopped_herbs.png", 698, 434, 234, 130);
        AddImage(root, "ChiliInPot", "ui_play2/red_chili.png", 984, 464, 131, 162);
        AddImage(root, "PepperInPot", "ui_play2/pepper.png", 700, 335, 351, 258);
        AddImage(root, "SaltInPot", "ui_play2/salt.png", 719, 367, 286, 211);
        var powerOnBtn = AddButton(root, "StovePowerButton", "ui_play2/stove_power_button_on.png", 1056, 715, 100, 103);

        // right ingredient panel
        AddImage(root, "IngredientPanel", "ui_play2/ingredient_panel.png", 1374, 144, 455, 805);
        AddImage(root, "IngCard1", "ui_play2/food_card.png", 1479, 191, 252, 217);
        AddImage(root, "IngCard2", "ui_play2/food_card.png", 1481, 416, 252, 217);
        AddImage(root, "IngCard3", "ui_play2/food_card.png", 1481, 646, 252, 217);
        AddImage(root, "IngBeef", "ui_play2/raw_beef_slices.png", 1501, 256, 202, 120);
        AddImage(root, "IngNoodles", "ui_play2/rice_noodles.png", 1495, 456, 221, 130);
        AddImage(root, "IngLime", "ui_play2/lime_wedges.png", 1507, 435, 177, 131);
        AddImage(root, "IngChili", "ui_play2/red_chili2.png", 1523, 442, 129, 166);
        AddImage(root, "IngHerbs", "ui_play2/herbs.png", 1500, 673, 212, 159);
        AddImage(root, "IngredientHeader", "ui_play2/ingredient_header.png", 1261, 58, 647, 199);
        AddImage(root, "IngredientTitle", "ui_play2/NGUYEN LIEU.png", 1453, 166, 286, 37);
        AddImage(root, "PanelArrow", "ui_play2/panel_arrow.png", 1564, 912, 88, 55);

        // top bar
        var backBtn = AddButton(root, "BackButton", "ui_start/back_button.png", 53, 24, 157, 153);
        AddImage(root, "TutorialButton", "ui_play2/tutorial_button.png", 225, 20, 261, 154);
        AddImage(root, "TimeBarTrack", "ui_play2/time_bar.png", 627, 45, 589, 57);
        AddImage(root, "TimeBarFill", "ui_play2/time_bar2.png", 632, 47, 580, 52);

        // bottom timeline
        AddImage(root, "TimelinePanel", "ui_play2/timeline_panel.png", 201, 873, 1174, 207);
        AddImage(root, "TimelineBase", "ui_play2/ingredient_timeline.png", 305, 974, 971, 73);
        AddImage(root, "TimelineFill", "ui_play2/ingredient_timeline2.png", 311, 979, 961, 63);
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

        // modals
        var winModal = BuildWinModal(canvas.transform, ui);
        var lossModal = BuildLossModal(canvas.transform, ui);

        WireScene(backBtn, ui, "Start");
        WireModal(powerOnBtn, ui, winModal);
        WireModal(powerOffBtn, ui, lossModal);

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
