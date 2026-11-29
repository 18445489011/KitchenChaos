using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    [SerializeField]private Image progressImage;
    private Color progressOriginalColor;//进度条原始颜色（黄色），闪烁动画会把它染成红紫色，还原时用
    private void Awake()
    {
        progressOriginalColor = progressImage.color;
    }
   public void Show()
    {
        gameObject.SetActive(true);
        progressImage.color = progressOriginalColor;//每次显示进度条先还原颜色，防止上次闪烁的红紫色残留
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        progressImage.color = progressOriginalColor;//隐藏时也还原颜色：隐藏状态下动画机不会再覆写，下次亮出来一定是黄色
    }
    public void UpdateProgress(float progress)
    {
        Show();
        progressImage.fillAmount = progress;
        if(progress == 1)
        {
            Invoke("Hide", 0.5f);
        }
    }
}
