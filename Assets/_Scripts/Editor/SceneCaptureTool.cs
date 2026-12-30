using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class SceneCaptureTool
{
    static readonly string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Temp", "captures"));

    static Transform FindDeep(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
        }
        return null;
    }

    static void CaptureOne(string fileName, List<string> activeModals = null, Action<Scene> preCapture = null)
    {
        var scene = EditorSceneManager.GetActiveScene();
        var cam = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Camera>(true)).FirstOrDefault();
        if (cam == null) { Debug.LogError("No camera in " + scene.path); return; }
        var canvas = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).FirstOrDefault();
        var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
        rt.Create();
        cam.targetTexture = rt;
        cam.aspect = 16f / 9f;
        cam.rect = new Rect(0, 0, 1, 1);
        cam.enabled = true;
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5f;
        }
        if (activeModals != null)
        {
            foreach (var m in activeModals)
            {
                var t = FindDeep(scene, m);
                if (t != null) t.gameObject.SetActive(true);
            }
        }
        if (preCapture != null) preCapture(scene);
        Canvas.ForceUpdateCanvases();
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        cam.targetTexture = null;
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);
        File.WriteAllBytes(Path.Combine(outDir, fileName), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    public static string CapturePlayLayers()
    {
        Directory.CreateDirectory(outDir);
        var captured = new List<string>();
        Action<string> add = s => captured.Add(s);

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play_noSpeckle.png", null, sc =>
        {
            foreach (var n in new[] { "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
        });
        add("noSpeckle");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play_withNoodlesOnly.png", null, sc =>
        {
            foreach (var n in new[] { "BeefInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
        });
        add("withNoodlesOnly");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play_underNoodles.png", null, sc =>
        {
            foreach (var n in new[] { "Noodles", "BeefInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
        });
        add("underNoodles");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play_correctBase.png", null, sc =>
        {
            var noodlesT = FindDeep(sc, "Noodles");
            if (noodlesT != null)
            {
                var rt = (RectTransform)noodlesT;
                rt.sizeDelta = new Vector2(476, 444);
                rt.anchoredPosition = new Vector2(665f + 238f - 960f, 540f - (228f + 222f));
            }
            var pepT = FindDeep(sc, "PepperInPot");
            if (pepT != null)
            {
                var rt = (RectTransform)pepT;
                rt.anchoredPosition = new Vector2(700f + 175.5f - 960f, 540f - (335f + 129f));
            }
            var saltT = FindDeep(sc, "SaltInPot");
            if (saltT != null) saltT.gameObject.SetActive(false);
        });
        add("correctBase");

        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        return "captured: " + string.Join(", ", captured);
    }

    public static string CapturePlayStages()
    {
        Directory.CreateDirectory(outDir);
        var captured = new List<string>();
        Action<string> add = s => captured.Add(s);

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("stage1_initial.png", null, sc =>
        {
            foreach (var n in new[] { "Water2", "Noodles", "BeefInPot", "BeefCookedInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
        });
        add("stage1_initial");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("stage2_beef_raw.png", null, sc =>
        {
            foreach (var n in new[] { "Water2", "BeefCookedInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
            foreach (var n in new[] { "Water", "Noodles", "BeefInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(true);
            }
        });
        add("stage2_beef_raw");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("stage3_salted.png", null, sc =>
        {
            foreach (var n in new[] { "BeefCookedInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
            foreach (var n in new[] { "Water2", "Noodles", "BeefInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(true);
            }
        });
        add("stage3_salted");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("stage4_cooked.png", null, sc =>
        {
            foreach (var n in new[] { "Water", "BeefInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
            foreach (var n in new[] { "Water2", "Noodles", "BeefCookedInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(true);
            }
        });
        add("stage4_cooked");

        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("stage5_full.png", null, sc =>
        {
            var water = FindDeep(sc, "Water"); if (water != null) water.gameObject.SetActive(false);
            foreach (var n in new[] { "Water2", "Noodles", "BeefCookedInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(true);
            }
        });
        add("stage5_full");

        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        return "captured: " + string.Join(", ", captured);
    }

    public static string CaptureInventoryBase()
    {
        Directory.CreateDirectory(outDir);
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        CaptureOne("render_Home_Inventory_base.png", new List<string> { "InventoryModal" }, sc =>
        {
            foreach (var n in new[] { "Beef", "Noodles", "Count1", "Count2" })
            {
                var t = FindDeep(sc, n); if (t != null) t.gameObject.SetActive(false);
            }
        });
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        return "captured: InventoryBase";
    }

    public static string CaptureAll()
    {
        Directory.CreateDirectory(outDir);
        var captured = new List<string>();
        Action<string> add = s => captured.Add(s);

        // Dialog
        EditorSceneManager.OpenScene("Assets/Scenes/Dialog.unity", OpenSceneMode.Single);
        CaptureOne("render_Dialog.png"); add("Dialog");

        // Loading (force 50% for comparison)
        EditorSceneManager.OpenScene("Assets/Scenes/Loading.unity", OpenSceneMode.Single);
        CaptureOne("render_Loading.png", null, sc =>
        {
            var liqT = FindDeep(sc, "BowlLiquid"); var liq = liqT.GetComponent<RectTransform>();
            var pos = liq.anchoredPosition; pos.y = -63f; liq.anchoredPosition = pos;
            var txtT = FindDeep(sc, "LoadingText"); var txt = txtT.GetComponent<TextMeshProUGUI>(); txt.text = "50%";
        }); add("Loading");

        // Start
        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity", OpenSceneMode.Single);
        CaptureOne("render_Start.png"); add("Start");

        // Home
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        CaptureOne("render_Home.png"); add("Home");
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        CaptureOne("render_Home_Settings.png", new List<string> { "SettingsModal" }); add("Home_Settings");
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        CaptureOne("render_Home_Menu.png", new List<string> { "MenuModal" }); add("Home_Menu");
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        CaptureOne("render_Home_Shop.png", new List<string> { "ShopModal" }); add("Home_Shop");
        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        CaptureOne("render_Home_Inventory.png", new List<string> { "InventoryModal" }); add("Home_Inventory");

        // Maps
        EditorSceneManager.OpenScene("Assets/Scenes/Maps.unity", OpenSceneMode.Single);
        CaptureOne("render_Maps.png"); add("Maps");

        // Play
        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play.png"); add("Play");
        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play_Win.png", new List<string> { "WinModal" }); add("Play_Win");
        EditorSceneManager.OpenScene("Assets/Scenes/Play.unity", OpenSceneMode.Single);
        CaptureOne("render_Play_Loss.png", new List<string> { "LossModal" }); add("Play_Loss");

        EditorSceneManager.OpenScene("Assets/Scenes/Home.unity", OpenSceneMode.Single);
        return "captured: " + string.Join(", ", captured);
    }
}
