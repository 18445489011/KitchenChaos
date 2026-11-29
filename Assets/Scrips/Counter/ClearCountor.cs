using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCountor : BaseCounter

{
    
    // [SerializeField]private KitchenObjectSO kitchenObjectSO;
        
    // [SerializeField]private bool testing = false;
    // [SerializeField]private ClearCountor transformTargetCounter;
    // private void Update()
    // {
    //     if(testing && Input.GetMouseButtonDown(0))
    //     {
    //         TransferKitchenObject(this,transformTargetCounter);
    //     }
    // }


   public override void Interact(player player)
    {
        if(player.IsHaveKitchenObject())
        {//手上有KitchenObject
           if(player.GetKitchenObject().TryGetComponent<PlateKitchenObject>(out PlateKitchenObject plateKitchenObject))
            {//手上是盘子
                if(IsHaveKitchenObject() == false)
                {//当前柜柜台为空
                   TransferKitchenObject(player,this);
                }
                else
                {//当前柜台不为空
                   bool isSuccess = plateKitchenObject.AddKitchenObjectSO(GetKitchenObjectSO());
                   if(isSuccess)
                   {
                       DestroyKitchenObject();
                   }    
                }
            }
            else
            {//手上是普通食材
                if(IsHaveKitchenObject() == false)
                {//当前柜台为空
                    TransferKitchenObject(player,this);
                }
                else
                {//当前柜台不为空
                    if(GetKitchenObject().TryGetComponent<PlateKitchenObject>(out plateKitchenObject))
                    {
                        if(plateKitchenObject.AddKitchenObjectSO(player.GetKitchenObjectSO()))
                        {
                            player.DestroyKitchenObject();
                        }
                    }
                }
            }
            
        }
        else
        {//手上无食材
            if(IsHaveKitchenObject() == false)
            {//当前柜台为空
                
            }
            else
            {//当前柜台不为空
                TransferKitchenObject(this,player);
                
            }
        }
        // if(GetKitchenObject() == null)
        // {
        //     // KitchenObject kitchenObject = GameObject.Instantiate(kitchenObjectSO.prefab,GetHoldPoint()).GetComponent<KitchenObject>();
        //     // SetKitchenObject(kitchenObject);
        //     // kitchenObject.transform.localPosition = Vector3.zero;
        // }
        // else
        // {
        //     TransferKitchenObject(this,player);
        // }
    }

    
   
}
