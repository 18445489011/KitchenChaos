using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RecipeUI : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI recipeNameText;
    [SerializeField]private Transform kitchenObjectParent;
    [SerializeField]private Image iconUITemplate;
    public void UpdateUI(RecipeSO recipeSO)
    {
        recipeNameText.text = recipeSO.recipleName;
        // 相同食材合并显示：图标只出一个，右上角标 ×N
        // （双层汉堡需要 10 份食材，全部铺开会撑爆订单卡）
        Dictionary<KitchenObjectSO, int> counts = new Dictionary<KitchenObjectSO, int>();
        foreach(KitchenObjectSO kitchenObjectSO in recipeSO.kitchenObjectSOList)
        {
            if(counts.ContainsKey(kitchenObjectSO)) counts[kitchenObjectSO]++;
            else counts[kitchenObjectSO] = 1;
        }
        foreach(KeyValuePair<KitchenObjectSO, int> kv in counts)
        {
           Image newIcon = GameObject.Instantiate(iconUITemplate);
           newIcon.transform.SetParent(kitchenObjectParent);
           newIcon.sprite = kv.Key.sprite;
           newIcon.gameObject.SetActive(true);
           if(kv.Value > 1)
           {
               // 数量角标（ICE 字体，跟图标一起走）
               IceUIFactory.CreateText(newIcon.transform, "x" + kv.Value, 14,
                   new Color(1f, 0.85f, 0.3f, 1f),
                   new Vector2(1f, 1f), new Vector2(-4f, -6f), new Vector2(40f, 20f));
           }
        }
    }
    private void Start()
    {
        iconUITemplate.gameObject.SetActive(false);
    }
}
