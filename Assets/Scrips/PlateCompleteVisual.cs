using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public class KitchenObjectSO_Model
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject model;
    }
    [SerializeField]private List<KitchenObjectSO_Model> modelMap;
    // 每种食材已放份数：第一份点亮原型，之后每多一份克隆一层
    private Dictionary<KitchenObjectSO, int> stackCounts = new Dictionary<KitchenObjectSO, int>();
    // 当前堆顶的世界坐标 Y（第一层放下后按模型真实包围盒累加）
    private float stackTopY = 0f;
    private bool hasAnyLayer = false;
    // 上胚是否已盖（一份汉堡只盖一次）
    private bool topBunShown = false;
    // 面包模型缓存（通过子物体 "Bread top" 识别）
    private KitchenObjectSO_Model breadModel = null;
    // 层与层之间的空隙（防穿模）
    private const float StackGap = 0.01f;
    // Bread_Visual.prefab 里上胚子物体的名字
    private const string BunTopChildName = "Bread top";

    public void ShowKitchenObject(KitchenObjectSO kitchenObjectSO)
    {
        foreach(KitchenObjectSO_Model item in modelMap)
        {
            if(item.kitchenObjectSO != kitchenObjectSO) continue;

            int count = 0;
            stackCounts.TryGetValue(kitchenObjectSO, out count);
            stackCounts[kitchenObjectSO] = count + 1;

            // 通过 "Bread top" 子物体识别面包模型（Bread_Visual 专属结构）
            Transform bunTop = item.model.transform.Find(BunTopChildName);
            bool isBread = bunTop != null;
            if(isBread && breadModel == null) breadModel = item;

            GameObject layer;
            if(count == 0)
            {
                // 第一份：点亮原型模型（沿用美术预设位置，保证底层贴合盘子）
                layer = item.model;
                layer.SetActive(true);
            }
            else
            {
                // 后续份数：克隆一层
                layer = Instantiate(item.model, item.model.transform.parent);
                layer.SetActive(true);
            }

            if(isBread)
            {
                // 面包只显示下胚；上胚等整份汉堡配料齐（盘子匹配到订单）再由 ShowTopBun 盖上
                // 否则双层汉堡的上胚会悬浮在半中央
                Transform t = layer.transform.Find(BunTopChildName);
                if(t != null) t.gameObject.SetActive(false);
            }

            if(count == 0)
            {
                hasAnyLayer = true;
                stackTopY = GetModelBounds(layer).max.y;
            }
            else
            {
                PlaceLayerOnStackTop(layer);
            }
            return;
        }
    }

    // 盘子内容和某个在架订单完全一致时由 PlateKitchenObject 调用：盖上面包上胚
    public void ShowTopBun()
    {
        if(topBunShown || breadModel == null || !hasAnyLayer) return;
        GameObject layer = Instantiate(breadModel.model, breadModel.model.transform.parent);
        layer.SetActive(true);
        // 克隆体只保留上胚，下胚隐藏
        foreach(Transform child in layer.transform)
        {
            child.gameObject.SetActive(child.name == BunTopChildName);
        }
        PlaceLayerOnStackTop(layer);
        topBunShown = true;
    }

    // 把一层放到当前堆顶：量出该层实际包围盒，整体平移让层的底部贴住 堆顶+间隙
    // （按包围盒定位对任意枢轴/缩放的模型都成立，不会出现悬浮或穿模）
    private void PlaceLayerOnStackTop(GameObject layer)
    {
        Bounds b = GetModelBounds(layer);
        float targetBottom = stackTopY + StackGap;
        float delta = targetBottom - b.min.y;
        layer.transform.position += new Vector3(0f, delta, 0f);
        stackTopY = targetBottom + b.size.y;
    }

    // 模型世界包围盒（只统计激活且启用的 Renderer，排除隐藏子物体——如未显示的上胚）
    private Bounds GetModelBounds(GameObject go)
    {
        bool any = false;
        Bounds b = default;
        foreach(Renderer r in go.GetComponentsInChildren<Renderer>(false))
        {
            if(!r.enabled) continue;
            if(!any){ b = r.bounds; any = true; }
            else b.Encapsulate(r.bounds);
        }
        return b;
    }
}
