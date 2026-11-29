using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 关卡系统一键生成工具：
/// 1. 生成 3 个 LevelSO 关卡配置资产（第1关只用简单菜谱，第2/3关全菜谱+更高目标）
/// 2. 生成 LevelList 关卡列表资产（放 Resources 下，运行时可加载）
/// 3. 生成选关场景 3-LevelSelect.unity（相机+Canvas+EventSystem+LevelSelectUI）
/// 4. 自动把选关场景加入 Build Settings（索引 3，与 Loader.LevelSelectScene 对应）
/// </summary>
public static class LevelSystemSetup
{
    [MenuItem("工具/关卡系统/一键生成关卡资产与选关场景")]
    public static void Setup()
    {
        // ---------- 1. 关卡配置资产 ----------
        string soDir = "Assets/ScripObject/LevelSO";
        string resDir = "Assets/ScripObject/LevelSO/Resources";
        if(!AssetDatabase.IsValidFolder("Assets/ScripObject"))
        {
            Debug.LogError("未找到 Assets/ScripObject 文件夹，项目结构异常。");
            return;
        }
        if(!AssetDatabase.IsValidFolder(soDir)) AssetDatabase.CreateFolder("Assets/ScripObject", "LevelSO");
        if(!AssetDatabase.IsValidFolder(resDir)) AssetDatabase.CreateFolder(soDir, "Resources");

        RecipeSO simpleBurger = AssetDatabase.LoadAssetAtPath<RecipeSO>("Assets/ScripObject/RecipeSO/SimpleBurger.asset");
        RecipeSO simpleCheese = AssetDatabase.LoadAssetAtPath<RecipeSO>("Assets/ScripObject/RecipeSO/SimpleCheeseBurger.asset");

        LevelSO l1 = CreateLevelAsset(soDir + "/Level1.asset", "第1关 新手小厨",
            "只出简单餐：小份汉堡包和小份芝士汉堡包", 90f, 5, 2.5f, 60);
        if(simpleBurger != null) l1.availableRecipes = new List<RecipeSO> { simpleBurger, simpleCheese };
        EditorUtility.SetDirty(l1);

        LevelSO l2 = CreateLevelAsset(soDir + "/Level2.asset", "第2关 进阶主厨",
            "全部菜谱开放，目标金额提高", 120f, 6, 2f, 150);
        LevelSO l3 = CreateLevelAsset(soDir + "/Level3.asset", "第3关 厨房大师挑战",
            "订单来得又快又多，终极考验", 150f, 7, 1.5f, 250);
        AssetDatabase.SaveAssets();

        // ---------- 2. 关卡列表资产（Resources 目录，运行时 Resources.Load 可读） ----------
        string listPath = resDir + "/LevelList.asset";
        LevelListSO list = AssetDatabase.LoadAssetAtPath<LevelListSO>(listPath);
        if(list == null)
        {
            list = ScriptableObject.CreateInstance<LevelListSO>();
            AssetDatabase.CreateAsset(list, listPath);
        }
        list.levels = new List<LevelSO> { l1, l2, l3 };
        EditorUtility.SetDirty(list);
        AssetDatabase.SaveAssets();

        // ---------- 3. 选关场景（已存在则跳过，绝不重复生成） ----------
        const string scenePath = "Assets/Scenes/3-LevelSelect.scene";
        if(System.IO.File.Exists(scenePath))
        {
            Debug.Log("[关卡系统] 选关场景已存在（Assets/Scenes/3-LevelSelect.scene），跳过生成。");
        }
        else
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.12f, 0.14f, 0.18f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();

            GameObject uiGo = new GameObject("LevelSelectUI", typeof(LevelSelectUI));
            uiGo.AddComponent<AudioListener>();

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        // ---------- 4. 加入 Build Settings（放索引 3，与 Loader.LevelSelectScene 对应；已存在则跳过） ----------
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool exists = false;
        foreach(EditorBuildSettingsScene s in scenes)
        {
            if(s.path == scenePath) { exists = true; break; }
        }
        if(!exists)
        {
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[关卡系统] 一键生成完成！关卡资产×3 + 关卡列表 + 选关场景 + Build Settings 索引3。");
        Debug.Log("[关卡系统] 当前构建场景顺序：" + string.Join(" | ", GetBuildSceneNames()));
    }

    private static LevelSO CreateLevelAsset(string path, string name, string desc,
        float timeLimit, int orderMaxCount, float orderRate, int targetMoney)
    {
        LevelSO lv = AssetDatabase.LoadAssetAtPath<LevelSO>(path);
        if(lv == null)
        {
            lv = ScriptableObject.CreateInstance<LevelSO>();
            AssetDatabase.CreateAsset(lv, path);
        }
        lv.levelName = name;
        lv.description = desc;
        lv.timeLimit = timeLimit;
        lv.orderMaxCount = orderMaxCount;
        lv.orderRate = orderRate;
        lv.targetMoney = targetMoney;
        lv.availableRecipes = new List<RecipeSO>();
        EditorUtility.SetDirty(lv);
        return lv;
    }

    private static string[] GetBuildSceneNames()
    {
        string[] names = new string[EditorBuildSettings.scenes.Length];
        for(int i = 0; i < names.Length; i++) names[i] = i + ":" + System.IO.Path.GetFileNameWithoutExtension(EditorBuildSettings.scenes[i].path);
        return names;
    }
}
