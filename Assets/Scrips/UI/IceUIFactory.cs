using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

/// <summary>
/// ICE 字体 + UI 元素统一工厂：全项目所有运行时生成的文字/按钮一律走这里，
/// 保证字体统一为 ICE（动态模式，缺字自动补图集）。
/// </summary>
public static class IceUIFactory
{
    private static TMP_FontAsset iceFontAsset;
    private static Sprite whiteSprite;

    // 运行时加载 ICE 字体：动态模式，字符集中没有的字会自动从 TTF 补进图集
    public static TMP_FontAsset GetIceFont()
    {
        if(iceFontAsset != null) return iceFontAsset;
        Font ttf = Resources.Load<Font>("ICE");
        if(ttf != null)
        {
            try
            {
                iceFontAsset = TMP_FontAsset.CreateFontAsset(ttf);
                iceFontAsset.name = "ICE_Runtime_Dynamic";
            }
            catch(Exception e)
            {
                Debug.LogWarning("[IceUIFactory] ICE 字体动态创建失败，回退默认字体: " + e.Message);
            }
        }
        if(iceFontAsset == null && TMP_Settings.defaultFontAsset != null)
        {
            iceFontAsset = TMP_Settings.defaultFontAsset;
        }
        return iceFontAsset;
    }

    // 白图缓存（团结引擎无 UI/Skin/UISprite.psd 内置资源，必须运行时生成）
    public static Sprite GetWhiteSprite()
    {
        if(whiteSprite == null)
        {
            Texture2D white = Texture2D.whiteTexture;
            whiteSprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
                new Vector2(0.5f, 0.5f), 100f);
        }
        return whiteSprite;
    }

    /// <summary>生成 TMP 文本（ICE 字体）</summary>
    /// <param name="anchor">锚点（anchorMin=anchorMax）</param>
    /// <param name="pos">anchoredPosition</param>
    /// <param name="size">尺寸（sizeDelta）</param>
    public static TextMeshProUGUI CreateText(Transform parent, string text, int fontSize,
        Color color, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject("IceText_" + text, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI txt = go.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset font = GetIceFont();
        if(font != null) txt.font = font;
        txt.text = text;
        txt.fontSize = fontSize;
        txt.alignment = TextAlignmentOptions.Center;
        txt.color = color;
        txt.raycastTarget = false;
        return txt;
    }

    /// <summary>生成按钮（白图背景 + ICE 字体文字）</summary>
    public static Button CreateButton(Transform parent, string text, int fontSize,
        Color bgColor, Vector2 anchor, Vector2 pos, Vector2 size, Color textColor)
    {
        GameObject btnGo = new GameObject("IceButton_" + text, typeof(RectTransform), typeof(Image), typeof(Button));
        RectTransform rt = btnGo.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = btnGo.GetComponent<Image>();
        img.sprite = GetWhiteSprite();
        img.type = Image.Type.Simple;
        img.color = bgColor;

        Button btn = btnGo.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(bgColor.r * 1.3f, bgColor.g * 1.3f, bgColor.b * 1.3f, 1f);
        cb.pressedColor = new Color(bgColor.r * 0.75f, bgColor.g * 0.75f, bgColor.b * 0.75f, 1f);
        btn.colors = cb;

        GameObject txtGo = new GameObject("Text", typeof(RectTransform));
        RectTransform trt = txtGo.GetComponent<RectTransform>();
        trt.SetParent(btnGo.transform, false);
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        TextMeshProUGUI txt = txtGo.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset font = GetIceFont();
        if(font != null) txt.font = font;
        txt.text = text;
        txt.fontSize = fontSize;
        txt.alignment = TextAlignmentOptions.Center;
        txt.color = textColor;
        txt.raycastTarget = false;

        return btn;
    }
}
