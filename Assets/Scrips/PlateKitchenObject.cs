using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObject
{
    [SerializeField]private List<KitchenObjectSO> validKitchenObjectSOList;
    [SerializeField]private PlateCompleteVisual plateCompleteVisual;
    [SerializeField]private KitchenObjectGridUI kitchenObjectGridUI;
    private List<KitchenObjectSO> kitchenObjectSOList = new List<KitchenObjectSO>();
   public bool AddKitchenObjectSO(KitchenObjectSO kitchenObjectSO)
    {
        // 注意：不再拒绝同种食材——双层汉堡需要 2 份肉饼/面包等重复食材
        if(validKitchenObjectSOList.Contains(kitchenObjectSO)==false)
        {
            Debug.LogWarning("此食材不是应添加的东西！");
            return false;
        }
        plateCompleteVisual.ShowKitchenObject(kitchenObjectSO);
        kitchenObjectGridUI.ShowKitchenObjectUI(kitchenObjectSO);
        kitchenObjectSOList.Add(kitchenObjectSO);
        // 盘子内容一旦和某个在架订单完全一致，就盖上面包上胚（整份汉堡配料齐了）
        if(OrderManager.Instance != null && OrderManager.Instance.HasOrderMatching(this))
        {
            plateCompleteVisual.ShowTopBun();
        }
        return true;
    }
    public List<KitchenObjectSO> GetKitchenObjectSOList()
    {
        return kitchenObjectSOList;
    }
}
