using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// 一键修复工具：
/// 1) 重建 CutcingRecipeList 资产（原资产的 m_Script 引用丢失，运行时读不到 → 切菜全部失效）
/// 2) 把配方重新赋给 CuttingCounter 预制体和场景里所有切菜台
/// 3) 清掉场景/预制体里"脚本丢失"的空组件
/// 菜单：Tools/一键修复：切菜配方 + 丢失脚本
/// </summary>
public static class KitchenFixTool
{
    private const string AssetPath = "Assets/ScripObject/CuttingRecipeList.asset";
    private const string PrefabPath = "Assets/Prefabs/Counters/CuttingCounter.prefab";
    private const string KoDir = "Assets/ScripObject/KitchenObjectSO/";

    [MenuItem("Tools/一键修复：切菜配方 + 丢失脚本")]
    public static void FixAll()
    {
        CuttingRecipeListSO list = RebuildRecipeAsset();
        if (list == null)
        {
            Debug.LogError("[修复] 配方资产重建失败，后面步骤已跳过。");
            return;
        }
        FixPrefab(list);
        FixScene(list);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[修复] 全部完成，切回 Scene 视图按 Ctrl+S 保存场景，然后重新运行游戏测试。");
    }

    // ---------------- 1. 重建配方资产 ----------------
    private static CuttingRecipeListSO RebuildRecipeAsset()
    {
        if (AssetDatabase.LoadAssetAtPath<Object>(AssetPath) != null)
        {
            AssetDatabase.DeleteAsset(AssetPath);
        }

        var so = ScriptableObject.CreateInstance<CuttingRecipeListSO>();
        so.list = new List<CuttingRecipe>();

        AddRecipe(so, "Tomato", "TomatoSlices", 5);
        AddRecipe(so, "Cabbage", "CabbageSlices", 4);
        AddRecipe(so, "CheeseBlock", "CheeseBlockSlices", 3);

        AssetDatabase.CreateAsset(so, AssetPath);
        AssetDatabase.SaveAssets();

        if (so.list.Count < 3)
        {
            Debug.LogWarning($"[修复] 只补齐了 {so.list.Count} 条配方，请检查 KitchenObjectSO 文件夹里的食材资产名。");
        }
        Debug.Log($"[修复] 已重建 CuttingRecipeList，共 {so.list.Count} 条配方。", so);
        return so;
    }

    private static void AddRecipe(CuttingRecipeListSO so, string inputName, string outputName, int count)
    {
        var input = LoadSO(inputName);
        var output = LoadSO(outputName);
        if (input == null || output == null)
        {
            Debug.LogWarning($"[修复] 找不到食材资产：{inputName} / {outputName}");
            return;
        }
        so.list.Add(new CuttingRecipe
        {
            input = input,
            output = output,
            cuttingCountMax = count
        });
    }

    private static KitchenObjectSO LoadSO(string name)
    {
        string path = KoDir + name + ".asset";
        var so = AssetDatabase.LoadAssetAtPath<KitchenObjectSO>(path);
        if (so != null) return so;

        // 兜底：按名字全局搜一次
        foreach (string guid in AssetDatabase.FindAssets(name + " t:ScriptableObject"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(p) != name) continue;
            so = AssetDatabase.LoadAssetAtPath<KitchenObjectSO>(p);
            if (so != null) return so;
        }
        return null;
    }

    // ---------------- 2. 修预制体 ----------------
    private static void FixPrefab(CuttingRecipeListSO list)
    {
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        if (root == null)
        {
            Debug.LogWarning("[修复] 打不开 CuttingCounter 预制体：" + PrefabPath);
            return;
        }

        int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
        if (removed > 0) Debug.Log($"[修复] 预制体里清掉了 {removed} 个丢失脚本组件。");

        foreach (var cc in root.GetComponentsInChildren<CuttingCounter>(true))
        {
            var sObj = new SerializedObject(cc);
            sObj.FindProperty("cuttingRecipeList").objectReferenceValue = list;
            if (sObj.FindProperty("progressBarUI").objectReferenceValue == null)
                Debug.LogWarning($"[修复] 预制体 {cc.name} 的 Progress Bar UI 是空的，进度条不会显示。", cc);
            if (sObj.FindProperty("cuttingCounterVisual").objectReferenceValue == null)
                Debug.LogWarning($"[修复] 预制体 {cc.name} 的 Cutting Counter Visual 是空的，切菜动画不会播。", cc);
            sObj.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("[修复] CuttingCounter 预制体的配方已重新赋值。");
    }

    // ---------------- 3. 修场景里的实例 ----------------
    private static void FixScene(CuttingRecipeListSO list)
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogWarning("[修复] 当前没有打开的场景。");
            return;
        }

        int count = 0;
        int removed = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);

            foreach (var cc in root.GetComponentsInChildren<CuttingCounter>(true))
            {
                var sObj = new SerializedObject(cc);
                sObj.FindProperty("cuttingRecipeList").objectReferenceValue = list;
                sObj.ApplyModifiedPropertiesWithoutUndo();
                count++;
                Debug.Log($"[修复] 已给场景中的 {cc.name} 赋上配方。", cc);
            }
        }

        if (removed > 0) Debug.Log($"[修复] 场景里清掉了 {removed} 个丢失脚本组件。");
        if (count == 0) Debug.LogWarning("[修复] 当前场景里没找到 CuttingCounter —— 你打开的是游戏场景（2-GameSence）吗？");

        // 故意不自动保存：如果编辑器里的场景已经损坏（对象被清空），自动保存会把磁盘上的好文件覆盖掉。
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"[修复] 场景 {scene.name} 处理完毕，共 {count} 个切菜台。确认 Hierarchy 里对象都在之后，再按 Ctrl+S 保存。");
    }
}
