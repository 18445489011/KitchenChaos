using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>关卡列表资产：选关界面与结算界面读取此资产展示所有关卡。</summary>
[CreateAssetMenu(menuName = "关卡系统/LevelListSO 关卡列表")]
public class LevelListSO : ScriptableObject
{
    public List<LevelSO> levels;
}
