using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public static class FontAssetBuilder
{
    public static string BuildBalooFont()
    {
        string ttfPath = "Assets/Fonts/Baloo2-ExtraBold.ttf";
        string assetPath = "Assets/Fonts/Baloo2-ExtraBold SDF.asset";
        var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (font == null) return "font missing: " + ttfPath;
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null)
            AssetDatabase.DeleteAsset(assetPath);

        var fa = TMP_FontAsset.CreateFontAsset(font, 96, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
        if (fa == null) return "CreateFontAsset failed";
        fa.name = "Baloo2-ExtraBold SDF";
        AssetDatabase.CreateAsset(fa, assetPath);

        if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0] != null)
        {
            fa.atlasTextures[0].name = "Baloo2-ExtraBold SDF Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        }
        if (fa.material != null)
        {
            fa.material.name = "Baloo2-ExtraBold SDF Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }

        string all = "";
        for (int c = 32; c < 127; c++) all += (char)c;
        all += "ỰƠĐởệợữưăâêôơđáàảãạắằẳẵặấầẩẫậéèẻẽẹếềểễệíìỉĩịóòỏõọốồổỗộớờởỡợúùủũụứừửữựýỳỷỹỵ";
        string missing;
        fa.TryAddCharacters(all, out missing);

        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return "font asset built at " + assetPath + "; missing=" + (missing ?? "");
    }
}
