using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
public class GameOverUI : MonoBehaviour
{
    [SerializeField]private GameObject uiParent;
    [SerializeField]private TextMeshProUGUI successCountText;
    // 游戏结束后按此键直接返回菜单（场景0），可在 Inspector 里改键
    [SerializeField]private KeyCode menuKey = KeyCode.Return;
    private bool isShown;
    private Button menuButton;
    private Button nextButton;      // 通关 → 下一关
    private Button retryButton;     // 失败 → 重新挑战
    private TextMeshProUGUI moneyText;
    private TextMeshProUGUI gradeText;   // 评价等级有S/A/B/C/D，按金额÷目标百分比）
    private TextMeshProUGUI titleText;
    private const string DefaultTitle = "游戏结束";
    void Start()
    {
        Hide();
        GameManager.Instance.OnStateChange += GameManager_OnStateChange;
        CreateRuntimeUI();
    }
    private void OnDestroy()
    {
        // 场景切换时解绑事件，防止对已销毁对象的悬空引用
        if(GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChange -= GameManager_OnStateChange;
        }
    }
    // 运行时生成结算界面全部动态元素（金钱行 + 三按钮），全部走 IceUIFactory（ICE 字体）
    private void CreateRuntimeUI()
    {
        Transform parent = uiParent.transform;
        // 评价行：金钱行上方（S/A/B/C/D 等级）
        gradeText = IceUIFactory.CreateText(parent, "评价：-", 26, Color.white,
            new Vector2(0.5f, 0f), new Vector2(0f, 282f), new Vector2(600f, 44f));
        gradeText.gameObject.SetActive(false);
        // 金钱展示行：屏幕底部中央、按钮区上方（避开"成功制作菜数"下面的大数字和按钮）
        moneyText = IceUIFactory.CreateText(parent, "获得金钱：¥0", 30, new Color(1f, 0.85f, 0.3f, 1f),
            new Vector2(0.5f, 0f), new Vector2(0f, 228f), new Vector2(500f, 48f));
        // 按钮组：底部中央纵向排列
        retryButton = IceUIFactory.CreateButton(parent, "重新挑战", 28,
            new Color(1f, 0.55f, 0.2f, 1f),
            new Vector2(0.5f, 0f), new Vector2(0f, 132f), new Vector2(280f, 60f), Color.white);
        nextButton = IceUIFactory.CreateButton(parent, "下一关", 28,
            new Color(0.3f, 0.75f, 0.35f, 1f),
            new Vector2(0.5f, 0f), new Vector2(0f, 132f), new Vector2(280f, 60f), Color.white);
        menuButton = IceUIFactory.CreateButton(parent, "返回主菜单", 32,
            new Color(1f, 0.55f, 0.2f, 1f),
            new Vector2(0.5f, 0f), new Vector2(0f, 52f), new Vector2(280f, 64f), Color.white);
        retryButton.onClick.AddListener(() =>
        {
            LevelSO cur = LevelManager.GetCurrentLevel();
            LevelManager.SetCurrentLevel(cur);
            Loader.LoadScene(Loader.Scene.GameScene);
        });
        nextButton.onClick.AddListener(() =>
        {
            LevelSO next = LevelManager.GetNextLevel();
            LevelManager.SetCurrentLevel(next);
            Loader.LoadScene(Loader.Scene.GameScene);
        });
        menuButton.onClick.AddListener(() =>
        {
            Loader.LoadScene(Loader.Scene.GameMenuScene);
        });
    }
    private void Update()
    {
        if(isShown && Input.GetKeyDown(menuKey))
        {
            Loader.LoadScene(Loader.Scene.GameMenuScene);
        }
    }
    private void GameManager_OnStateChange(object sender, EventArgs e)
    {
        if(GameManager.Instance.IsGameOverState())
        {
            Show();
        }
    }
    private void Show()
    {
        isShown = true;
        uiParent.SetActive(true);
        bool passed = GameManager.Instance.IsLevelPassed();
        LevelSO level = LevelManager.GetCurrentLevel();
        // 通关瞬间解锁下一关（写入本地存档；沙盒模式/失败不解锁）
        if(passed && level != null)
        {
            LevelManager.UnlockAfterPass(level);
        }
        // 结局标题：选关模式下按通关结果改写，沙盒模式保持"游戏结束"
        if(level != null)
        {
            if(titleText == null)
            {
                // 场景里现成的标题文本（原文"游戏结束"），找到后缓存
                foreach(TextMeshProUGUI t in uiParent.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    if(t.text == DefaultTitle)
                    {
                        titleText = t;
                        break;
                    }
                }
            }
            if(titleText != null)
            {
                titleText.text = passed ? "通关成功！" : "挑战失败";
            }
            // 评价等级（按结算金额 ÷ 最低通过金额的百分比）
            gradeText.text = GameManager.Instance.GetGradeText();
            gradeText.gameObject.SetActive(true);
            gradeText.color = passed ? new Color(0.4f, 1f, 0.5f, 1f) : new Color(1f, 0.55f, 0.35f, 1f);
        }
        else
        {
            gradeText.gameObject.SetActive(false);
        }
        successCountText.text = OrderManager.Instance.GetSuccessCount().ToString();
        moneyText.text = "获得金钱：¥" + OrderManager.Instance.GetMoney();
        // 按钮组按结局切换
        bool hasNext = passed && LevelManager.HasNextLevel();
        nextButton.gameObject.SetActive(hasNext);
        retryButton.gameObject.SetActive(!passed);
        menuButton.gameObject.SetActive(true);
    }
    private void Hide()
    {
        isShown = false;
        uiParent.SetActive(false);
    }
}
