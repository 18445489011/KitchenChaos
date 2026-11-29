using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameMenuUI : MonoBehaviour
{
    [SerializeField]private Button startButton;
    [SerializeField]private Button exitButton;

    void Start()
    {
        HideSceneButtons();
        BuildMenuUI();
    }

    //场景里的 Start/Quit 按钮矩形被拉成全屏且互相遮挡，直接整体隐藏，菜单改为运行时生成
    private void HideSceneButtons()
    {
        if(startButton != null) startButton.gameObject.SetActive(false);
        if(exitButton != null) exitButton.gameObject.SetActive(false);
    }

    //代码化重建主菜单：开始/退出 两按钮竖排（ICE 动态字体，不怕缺字）
    private void BuildMenuUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if(canvas == null)
        {
            GameObject cv = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = cv.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = cv.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }
        RectTransform root = canvas.GetComponent<RectTransform>();
        Vector2 anchor = new Vector2(0.3f, 0.5f);
        Button start = IceUIFactory.CreateButton(root, "开始", 32,
            new Color(1f, 0.55f, 0.2f, 1f), anchor, new Vector2(0f, 60f), new Vector2(360f, 92f), Color.white);
        start.onClick.AddListener(() =>
        {
            Loader.LoadScene(Loader.Scene.LevelSelectScene);
        });
        Button quit = IceUIFactory.CreateButton(root, "退出", 32,
            new Color(0.45f, 0.47f, 0.52f, 1f), anchor, new Vector2(0f, -60f), new Vector2(360f, 92f), Color.white);
        quit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
