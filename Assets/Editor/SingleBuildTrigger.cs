using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SingleBuildTrigger
{
    const string TriggerPath = @"C:\Users\Lenovo\WorkBuddy\20261124192954\unity_single_build.txt";

    static SingleBuildTrigger()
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
        string[] scenes = {
            "Assets/Scenes/0-GameMenu.scene",
            "Assets/Scenes/1-Loadscene.scene",
            "Assets/Scenes/2-GameSence.unity",
            "Assets/Scenes/3-LevelSelect.scene"
        };
        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = scenes;
        options.locationPathName = @"C:\Users\Lenovo\Desktop\KitchenChaosNetGame\NetGame.exe";
        options.target = BuildTarget.StandaloneWindows64;
        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("[SingleBuild] result=" + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
    }
}
