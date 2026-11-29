using UnityEngine;

/// <summary>
/// 关卡管理器（静态）：持有当前关卡的配置。
/// 只存资产引用（ScriptableObject），不含场景对象引用，
/// 所以跨场景不会产生空引用/资源泄漏问题。
/// </summary>
public static class LevelManager
{
    private static LevelSO currentLevel;
    // 解锁进度存档键：值为"当前已解锁关卡数量"（至少 1，即第一关永远开放）
    private const string UnlockedCountKey = "KitchenChaos_UnlockedLevelCount";

    /// <summary>设置当前关卡（选关界面点击时调用）</summary>
    public static void SetCurrentLevel(LevelSO level)
    {
        currentLevel = level;
    }

    /// <summary>当前关卡。为 null 表示未选关（编辑器直接 Play 游戏场景的沙盒模式）。</summary>
    public static LevelSO GetCurrentLevel()
    {
        return currentLevel;
    }

    /// <summary>从 Resources 读取关卡列表资产（选关/结算界面用）</summary>
    public static LevelListSO GetLevelList()
    {
        return Resources.Load<LevelListSO>("LevelList");
    }

    /// <summary>是否存在当前关卡的下一关</summary>
    public static bool HasNextLevel()
    {
        LevelListSO list = GetLevelList();
        if(list == null || list.levels == null || currentLevel == null) return false;
        int idx = list.levels.IndexOf(currentLevel);
        return idx >= 0 && idx < list.levels.Count - 1;
    }

    /// <summary>获取下一关（没有则返回 null）</summary>
    public static LevelSO GetNextLevel()
    {
        LevelListSO list = GetLevelList();
        if(list == null || list.levels == null || currentLevel == null) return null;
        int idx = list.levels.IndexOf(currentLevel);
        if(idx >= 0 && idx < list.levels.Count - 1) return list.levels[idx + 1];
        return null;
    }

    /// <summary>已解锁关卡数量（第 1 关永远解锁，范围 1~关卡总数）</summary>
    public static int GetUnlockedLevelCount()
    {
        int count = PlayerPrefs.GetInt(UnlockedCountKey, 1);
        LevelListSO list = GetLevelList();
        if(list != null && list.levels != null && list.levels.Count > 0)
        {
            count = Mathf.Clamp(count, 1, list.levels.Count);
        }
        return count;
    }

    /// <summary>按序号判断关卡是否已解锁（index 从 0 开始）</summary>
    public static bool IsLevelUnlocked(int index)
    {
        return index >= 0 && index < GetUnlockedLevelCount();
    }

    /// <summary>通关某关后调用：解锁下一关（写入本地存档，关机不丢）</summary>
    public static void UnlockAfterPass(LevelSO passedLevel)
    {
        LevelListSO list = GetLevelList();
        if(list == null || list.levels == null || passedLevel == null) return;
        int idx = list.levels.IndexOf(passedLevel);
        if(idx < 0) return;
        int target = Mathf.Min(idx + 2, list.levels.Count);
        if(target > GetUnlockedLevelCount())
        {
            PlayerPrefs.SetInt(UnlockedCountKey, target);
            PlayerPrefs.Save();
        }
    }

    /// <summary>重置解锁进度（调试/清档用，回到只有第 1 关解锁）</summary>
    public static void ResetUnlockProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedCountKey);
        PlayerPrefs.Save();
    }
}
