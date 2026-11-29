using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//仓库（冰箱）类柜台
public class ContainerCounter : BaseCounter
{
    [SerializeField]private KitchenObjectSO kitchenObjectSO;
    [SerializeField]private ContainerCounterVisual containerCounterVisual;
    // private void Start()
    // //要注意其父类是否使用Start方法，如果父类已经使用，贸然重构可能会出现问题
    // {
    //     containerCounterVisual = GetCommen
    // }
    public override void Interact(player player)
    {
        if(player.IsHaveKitchenObject()) return;
        CreatKitchenObject(kitchenObjectSO.prefab);
        // kitchenObject.transform.localPosition = Vector3.zero;
        TransferKitchenObject(this,player);
        containerCounterVisual.PlayOpen();
        // if(GetKitchenObject() == null)
        // {
           
           
        // }
        // else
        // {
            
        // }
    }
    
}
