using System.Collections;
using UnityEngine;
using System.Collections.Generic;



public class BaseCounter : KitchenObjectHolder
{
    [SerializeField]private GameObject selectedcounter;
    public virtual void Interact(player player)
    {
        Debug.LogWarning("交互方法没有重写！");
        // if(GetKitchenObject() == null)
        // {
        //     KitchenObject kitchenObject = GameObject.Instantiate(kitchenObjectSO.prefab,GetHoldPoint()).GetComponent<KitchenObject>();
        //     SetKitchenObject(kitchenObject);
        //     // kitchenObject.transform.localPosition = Vector3.zero;
        // }
        // else
        // {
        //     TransferKitchenObject(this,player.Instance);
        // }
    }
    public virtual void InteractOperate(player player)
    {
        
    }
        public void SelectCounter()
    {
        selectedcounter.SetActive(true);
    }
    public void CancelSelect()
    {
        selectedcounter.SetActive(false);
    }
    
}
