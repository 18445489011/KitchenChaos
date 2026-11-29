using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    public override void Interact(player player)
    {
        if(player.IsHaveKitchenObject() && player.GetKitchenObject().TryGetComponent<PlateKitchenObject>(out PlateKitchenObject plateKitchenObject))
        {//满足手里有东西而且这个东西是盘子才能上菜
            //第一步判断是否正确
            OrderManager.Instance.DeliveryRecipe(plateKitchenObject);
            //第二步销毁这个菜
            player.DestroyKitchenObject();
        }
    }
}
