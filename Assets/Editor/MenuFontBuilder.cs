using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

[InitializeOnLoad]
public static class MenuFontBuilder
{
    const string TriggerPath = @"C:\Users\Lenovo\WorkBuddy\20261124192954\menu_font.txt";
    const string AssetPath = "Assets/Fonts/MenuFont.asset";

    static MenuFontBuilder()
    {
        EditorApplication.update += Poll;
    }

    static void Poll()
    {
        if (!File.Exists(TriggerPath)) return;
        File.Delete(TriggerPath);
        Build();
    }

    static void Build()
    {
        if (File.Exists(AssetPath))
        {
            Debug.Log("[MenuFont] already exists");
            return;
        }
        Font source = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Assets/Font/Resources/ICE.ttf");
        if (source == null)
        {
            Debug.LogError("[MenuFont] ICE.ttf not found");
            return;
        }
        TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        fa.name = "MenuFont";
        AssetDatabase.CreateAsset(fa, AssetPath);
        if (fa.material != null) AssetDatabase.AddObjectToAsset(fa.material, fa);
        if (fa.atlasTexture != null) AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MenuFont] created at " + AssetPath + " material=" + (fa.material != null) + " atlas=" + (fa.atlasTexture != null));
    }
}
