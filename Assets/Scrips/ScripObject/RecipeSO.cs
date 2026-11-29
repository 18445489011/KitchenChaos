using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

[CreateAssetMenu()]
public class RecipeSO : ScriptableObject
{
    public string recipleName;
    // 这道菜的售价（金钱系统）：难度越高越值钱，资产里已配置，0 则按配料数兜底
    public int price;
    public List<KitchenObjectSO> kitchenObjectSOList;

}
