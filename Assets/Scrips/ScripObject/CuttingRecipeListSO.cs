using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class CuttingRecipe
{
  public KitchenObjectSO input;
  public KitchenObjectSO output;
  public int cuttingCountMax;
}
[CreateAssetMenu()]
public class CuttingRecipeListSO : ScriptableObject
{
    public List<CuttingRecipe> list;
    public KitchenObjectSO GetOutput(KitchenObjectSO input)
    {
        foreach (CuttingRecipe recipe in list)
        {
            if(recipe.input == input)
            {
                return recipe.output;
            }

        }
        return null;
    }
    public bool TryGetRecipe(KitchenObjectSO input, out CuttingRecipe recipe)
    {
        foreach (CuttingRecipe r in list)
        {
            if(r.input == input)
            {
                recipe = r;
                return true;
            }
            
        }
        recipe = null;
        return false;
    }
}
