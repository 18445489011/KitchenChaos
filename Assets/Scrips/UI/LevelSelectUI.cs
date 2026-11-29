using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

/// <summary>
/// 选关界面：运行时根据关卡列表生成所有关卡按钮。
/// 场景里只需要一个空物体挂本脚本——Canvas / EventSystem / 背景全部自动创建，
/// 不依赖场景搭建，避免手工配置出错。
/// 点击关卡 → LevelManager 记录配置 → 走 Loading → 进入对应关卡。
/// </summary>
public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private LevelListSO levelList;
    private RectTransform uiRoot;
    private void Start()
    {
        EnsureUIRoot();
        if(levelList == null)
        {
            levelList = Resources.Load<LevelListSO>("LevelList");
        }
        if(levelList == null || levelList.levels == null || levelList.levels.Count == 0)
        {
            Debug.LogError("[LevelSelectUI] 找不到关卡列表资产！请先运行编辑器菜单[工具→关卡系统→一键生成]。");
            IceUIFactory.CreateText(uiRoot, "未找到关卡数据，请在 Unity 菜单[工具→关卡系统]一键生成", 30,
                Color.red, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 100f));
            return;
        }
        BuildUI();
    }
    // 自动搭好 Canvas（1920x1080 缩放）+ EventSystem + 深色背景
    private void EnsureUIRoot()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if(canvas == null)
        {
            GameObject cv = new GameObject("LevelSelectCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = cv.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = cv.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            // 全屏深色背景
            GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            RectTransform brt = bg.GetComponent<RectTransform>();
            brt.SetParent(canvas.transform, false);
            brt.anchorMin = Vector2.zero;
            brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.12f, 0.14f, 0.18f, 1f);
            bg.GetComponent<Image>().raycastTarget = true;
        }
        uiRoot = canvas.GetComponent<RectTransform>();
        if(FindObjectOfType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }
    private void BuildUI()
    {
        // 标题
        IceUIFactory.CreateText(uiRoot, "选择关卡", 72, Color.white,
            new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(600f, 120f));
        // 关卡按钮：纵向排列
        float startY = 240f;
        float step = 130f;
        for(int i = 0; i < levelList.levels.Count; i++)
        {
            LevelSO lv = levelList.levels[i];
            if(lv == null) continue;
            float y = startY - i * step;
            // 逐关解锁：未解锁的关卡灰色禁用，提示需先通关上一关
            bool unlocked = LevelManager.IsLevelUnlocked(i);
            Color btnColor = unlocked
                ? new Color(1f, 0.55f, 0.2f, 1f)          // 橙色（可挑战）
                : new Color(0.42f, 0.44f, 0.48f, 1f);     // 灰色（锁定）
            Button btn = IceUIFactory.CreateButton(uiRoot, lv.levelName, 34,
                btnColor,
                new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(460f, 96f),
                unlocked ? Color.white : new Color(0.75f, 0.75f, 0.75f, 0.6f));
            btn.interactable = unlocked;
            // 副标题：已解锁显示目标金额 + 时限；未解锁显示解锁条件
            string subtitle = unlocked
                ? string.Format("目标 ¥{0} · 时限 {1} 秒", lv.targetMoney, Mathf.RoundToInt(lv.timeLimit))
                : "未解锁 · 通关上一关后解锁";
            IceUIFactory.CreateText(uiRoot, subtitle,
                22, unlocked ? new Color(1f, 0.9f, 0.8f, 1f) : new Color(0.7f, 0.7f, 0.72f, 0.8f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, y - 74f), new Vector2(460f, 36f));
            LevelSO captured = lv;
            btn.onClick.AddListener(() =>
            {
                LevelManager.SetCurrentLevel(captured);
                Loader.LoadScene(Loader.Scene.GameScene);
            });
        }
        // 返回菜单按钮
        Button back = IceUIFactory.CreateButton(uiRoot, "返回主菜单", 30,
            new Color(0.45f, 0.45f, 0.5f, 1f),
            new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(260f, 60f), Color.white);
        back.onClick.AddListener(() =>
        {
            Loader.LoadScene(Loader.Scene.GameMenuScene);
        });
    }
}
