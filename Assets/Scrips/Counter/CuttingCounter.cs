using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounter : BaseCounter
{
   [SerializeField]private CuttingRecipeListSO cuttingRecipeList;
   [SerializeField]private ProgressBarUI progressBarUI;
   public static event EventHandler OnCut;
   private int cuttingCount = 0;
   [SerializeField]private CuttingCounterVisual cuttingCounterVisual;
    public override void Interact(player player)
    {
        if(player.IsHaveKitchenObject())
        {//手上有食材
            if(IsHaveKitchenObject() == false)
            {//当前柜台为空
                cuttingCount=0;
                TransferKitchenObject(player,this);
            }
            else
            {//当前柜台不为空
                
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
                progressBarUI.Hide();
                
            }
        }
    }
    private void Awake()
    {
        if(cuttingRecipeList == null)
        {
            Debug.LogError($"[{name}] 的 Cutting Recipe List 没有赋值，切菜会失效！", this);
        }
    }
    // 场景重载前清空静态事件，防止上一局已销毁的对象还挂在事件上
    public static new void ResetStaticData()//new=故意隐藏父类同名静态方法
    {
        OnCut = null;
    }
    public override void InteractOperate(player player)
    {
        if(IsHaveKitchenObject() == false) return;
        if(cuttingRecipeList == null)
        {
            Debug.LogError($"[{name}] 缺少 Cutting Recipe List，无法切菜！", this);
            return;
        }
        // KitchenObjectSO output = cuttingRecipeList.GetOutput(GetKitchenObject().GetKitchenObjectSO());
        if(cuttingRecipeList.TryGetRecipe(GetKitchenObject().GetKitchenObjectSO(),out CuttingRecipe cuttingRecipe) == false) return;

        Cut();

        if(progressBarUI != null)
        {
            progressBarUI.UpdateProgress((float)cuttingCount/cuttingRecipe.cuttingCountMax);
        }
        if(cuttingCount >= cuttingRecipe.cuttingCountMax)
        {
            DestroyKitchenObject();
            CreatKitchenObject(cuttingRecipe.output.prefab);
            cuttingCount = 0;
        }
    }
    public void Cut()
    {
        OnCut?.Invoke(this,EventArgs.Empty);
        cuttingCount++;
        cuttingCounterVisual.PlayCut();
    }
    public static new void ClearStaticData()//new=故意隐藏父类同名静态方法
    {
        OnCut = null;
    }
}
