using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Scene
    {
        GameMenuScene,
        LoadingScene,
        GameScene,
        LevelSelectScene,
    }
    private static Scene targetScene;
    public static void LoadScene(Scene target)
    {
        Time.timeScale = 1;
        ResetStaticData();
        targetScene = target;
        SceneManager.LoadScene((int)Scene.LoadingScene);
    }
    // 每次换场景前把静态事件清空：否则上一局的对象被销毁了，事件里还留着它们的引用，
    // 下一局一按 F / Esc 就会对已销毁的对象调用方法，抛异常并把整条交互链路中断。
    private static void ResetStaticData()
    {
        CuttingCounter.ResetStaticData();
        KitchenObjectHolder.ResetStaticData();
        TrashCounter.ResetStaticData();
    }
    public static void LoadBack()
    {
        int index = (int)targetScene;
        // 越界保护：目标场景不在 Build Settings 里时回菜单，避免异常
        if(index < 0 || index >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("[Loader] 目标场景索引 " + index + " 不在 Build Settings 中！请检查构建场景列表。");
            index = (int)Scene.GameMenuScene;
        }
        SceneManager.LoadScene(index);
    }
}
