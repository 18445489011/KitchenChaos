using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 单个关卡的配置资产：一关 = 一份配置，做新关卡零代码，在 Unity 里填表格即可。
/// </summary>
[CreateAssetMenu(menuName = "关卡系统/LevelSO 关卡配置")]
public class LevelSO : ScriptableObject
{
    [Header("基本信息")]
    public string levelName;
    [TextArea] public string description;

    [Header("玩法参数")]
    [Tooltip("本关时限（秒）")]
    public float timeLimit = 90f;
    [Tooltip("同时最多在屏订单数")]
    public int orderMaxCount = 5;
    [Tooltip("订单生成间隔（秒）")]
    public float orderRate = 2f;

    [Header("通关条件")]
    [Tooltip("通关所需金额（达成即提前通关；时间耗尽未达标则失败）")]
    public int targetMoney = 60;

    [Header("本关可用菜谱（留空 = 使用默认全部菜谱）")]
    public List<RecipeSO> availableRecipes;
}
