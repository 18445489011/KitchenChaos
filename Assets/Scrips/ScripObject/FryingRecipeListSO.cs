using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu()]
public class FryingRecipeListSO : ScriptableObject
{
    public List<FryingRecipe> list;
    public bool TryGetFryingRecipe(KitchenObjectSO input, out FryingRecipe fryingRecipe)
    {
        foreach (FryingRecipe r in list)
        {
            if(r.input == input)
            {
                fryingRecipe = r;
                return true;
            }
            
        }
        fryingRecipe = null;
        return false;
    }
}
[Serializable]
public class FryingRecipe
{
    public KitchenObjectSO input;
  public KitchenObjectSO output;
  public float fryingTime;
}
