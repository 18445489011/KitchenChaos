using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TrashCounter : BaseCounter
{
    public static event EventHandler OnObjectTrashed;
    public static new void ResetStaticData()//new=故意隐藏父类同名静态方法
    {
        OnObjectTrashed = null;
    }
    public override void Interact(player player)
    {
        if(player.IsHaveKitchenObject())
        {
            OnObjectTrashed?.Invoke(this,EventArgs.Empty);
            player.DestroyKitchenObject();
        }
    }
    public static new void ClearStaticData()//new=故意隐藏父类同名静态方法
    {
        OnObjectTrashed = null;
    }
}
