using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

/// <summary>
/// 金钱 HUD：游戏中实时显示当前金额（运行时自动挂到场景 Canvas 上，无需场景配置）。
/// </summary>
public class MoneyUI : MonoBehaviour
{
    private TextMeshProUGUI moneyText;
    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if(canvas == null) return;
        moneyText = IceUIFactory.CreateText(canvas.transform, "金钱：¥0", 34,
            new Color(1f, 0.85f, 0.3f, 1f),
            new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(300f, 50f));
        if(OrderManager.Instance != null)
        {
            OrderManager.Instance.OnMoneyChanged += OnMoneyChanged;
            moneyText.text = "金钱：¥" + OrderManager.Instance.GetMoney();
        }
    }
    private void OnDestroy()
    {
        // 场景切换时解绑事件，防止对已销毁对象的悬空引用
        if(OrderManager.Instance != null)
        {
            OrderManager.Instance.OnMoneyChanged -= OnMoneyChanged;
        }
    }
    private void OnMoneyChanged(object sender, EventArgs e)
    {
        if(moneyText == null) return;
        int m = OrderManager.Instance.GetMoney();
        LevelSO lv = LevelManager.GetCurrentLevel();
        // 达标提示：不提前结束游戏，但让玩家知道已经稳了，可以继续冲高评价
        if(lv != null && lv.targetMoney > 0 && m >= lv.targetMoney)
        {
            moneyText.text = "金钱：¥" + m + " ｜ 目标达成，继续冲S级！";
            moneyText.color = new Color(0.4f, 1f, 0.5f, 1f);
        }
        else
        {
            moneyText.text = "金钱：¥" + m;
        }
    }
}
