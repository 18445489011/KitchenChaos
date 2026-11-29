using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class KitchenObjectHolder : MonoBehaviour
{
    [SerializeField]private Transform holdPoint;
    private KitchenObject kitchenObject;
    public static event EventHandler OnDrop;
    public static event EventHandler OnPickup;
    // 场景重载前清空静态事件，防止上一局已销毁的对象还挂在事件上
    public static void ResetStaticData()
    {
        OnDrop = null;
        OnPickup = null;
    }
    public KitchenObject GetKitchenObject()
    {
        return kitchenObject;
    }
    public KitchenObjectSO GetKitchenObjectSO()
    {
        return kitchenObject.GetKitchenObjectSO();
    }
    public bool IsHaveKitchenObject()
    {
        return kitchenObject!=null;
    }
    public void SetKitchenObject(KitchenObject kitchenObject)
    {
        if(this.kitchenObject != kitchenObject && kitchenObject != null && this is BaseCounter)
        {
            OnDrop?.Invoke(this,EventArgs.Empty);
        }
        else if(this.kitchenObject != kitchenObject && kitchenObject != null && this is player)
        {
            OnPickup?.Invoke(this,EventArgs.Empty);
        }
        this.kitchenObject = kitchenObject;
        kitchenObject.transform.SetParent(holdPoint);
        kitchenObject.transform.localPosition = Vector3.zero;
        
    }
    public Transform GetHoldPoint()
    {

        return holdPoint;
    }
     public void TransferKitchenObject(KitchenObjectHolder sourceHolder,KitchenObjectHolder targetHolder)
    {
        if(sourceHolder.GetKitchenObject() == null)
        {
            Debug.LogWarning("原持有者上不存在食材！转移失败！");
            return;
        }
        if(targetHolder.GetKitchenObject() != null)
        {
            Debug.LogWarning("目标持有者上存在食材！转移失败！");
            return;
        }
        targetHolder.AddKitchenObject(sourceHolder.GetKitchenObject());
        sourceHolder.ClearKitchenObject();
    }
    public void AddKitchenObject(KitchenObject kitchenObject)
    {
        kitchenObject.transform.SetParent(holdPoint);
        // kitchenObject.transform.localPosition = Vector3.zero;
        // this.kitchenObject = kitchenObject;
        SetKitchenObject(kitchenObject);
    }
    
    public void ClearKitchenObject()
    {
        this.kitchenObject = null;
    }
    public void DestroyKitchenObject()
    {
        Destroy(kitchenObject.gameObject);
        ClearKitchenObject();
    }
    public void CreatKitchenObject(GameObject kitchenObjectPrefab)
    {
         KitchenObject kitchenObject = GameObject.Instantiate(kitchenObjectPrefab,GetHoldPoint()).GetComponent<KitchenObject>();
        SetKitchenObject(kitchenObject);
    }
    public static void ClearStaticData()
    {
        OnDrop = null;
        OnPickup = null;
    }
}
