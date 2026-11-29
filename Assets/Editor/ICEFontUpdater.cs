using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.TextCore.LowLevel; // GlyphRenderMode 在这里
using System.IO;
using System.Security.Cryptography;
using System.Text;

// ICE 字体字库自动维护：
// 检测到 character.txt 内容变化 → 自动重建 ICE SDF 资产（1024x1024 图集 + 动态补字模式）
// 并修复源字体引用（旧资产 m_SourceFontFile 为空导致新字符显示方块）。
// 覆盖路径不变 → GUID 不变 → 场景引用不受影响。
// 也可手动触发：菜单 工具/ICE字体/立即重建字库
public static class ICEFontUpdater
{
    const string FontAssetPath = "Assets/Fonts/ICE SDF.asset";
    const string SourceFontPath = "Assets/_Assets/Font/ICE.ttf";
    const string CharacterFilePath = "Assets/_Assets/Font/character.txt";
    const string PrefKey = "ICEFont_LastBakedHash";

    [InitializeOnLoadMethod]
    static void AutoUpdate()
    {
        EditorApplication.delayCall += () =>
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            string text;
            try
            {
                text = File.ReadAllText(CharacterFilePath);
            }
            catch
            {
                return; // character.txt 不存在就跳过
            }
            string last = EditorPrefs.GetString(PrefKey, "");
            string now = ComputeHash(text);
            if(last == now) return; // 没变化不重建
            Bake(text, now);
        };
    }

    [MenuItem("工具/ICE字体/立即重建字库")]
    static void MenuBake()
    {
        Bake(File.ReadAllText(CharacterFilePath), ComputeHash(File.ReadAllText(CharacterFilePath)));
    }

    static string ComputeHash(string text)
    {
        using(MD5 md5 = MD5.Create())
        {
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(text));
            StringBuilder sb = new StringBuilder();
            foreach(byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    static void Bake(string characters, string hash)
    {
        Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(SourceFontPath);
        if(sourceFont == null)
        {
            Debug.LogError("[ICE字体] 找不到源字体：" + SourceFontPath);
            return;
        }

        // 整体重建：36pt 采样、1024x1024 SDFAA 图集、动态补字模式、支持多图集扩容
        // （旧资产只有 512x256 且已塞满 172 字，加新字必然溢出，所以整体换新）
        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(
            sourceFont, 36, 5, GlyphRenderMode.SDFAA, 1024, 1024,
            AtlasPopulationMode.Dynamic, true);
        asset.name = "ICE SDF";

        // 预烘焙 character.txt 全部字符（静态固化进图集，进游戏不用现场补字）
        if(!asset.TryAddCharacters(characters, out string missing))
        {
            Debug.LogWarning("[ICE字体] 有字符烘焙失败(" + missing.Length + "个)：" + missing);
        }

        // 覆盖保存到旧路径：GUID 保持不变，场景里的引用全部自动生效
        AssetDatabase.CreateAsset(asset, FontAssetPath);
        if(asset.atlasTextures != null && asset.atlasTextures.Length > 0)
        {
            foreach(Texture2D tex in asset.atlasTextures)
            {
                AssetDatabase.AddObjectToAsset(tex, asset);
            }
        }
        if(asset.material != null)
        {
            AssetDatabase.AddObjectToAsset(asset.material, asset);
        }
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if(hash != null)
        {
            EditorPrefs.SetString(PrefKey, hash);
        }
        Debug.Log("[ICE字体] 重建完成：图集 1024x1024，预烘焙 " + characters.Length + " 字符，动态补字已开启，源字体引用已修复。");
    }
}
