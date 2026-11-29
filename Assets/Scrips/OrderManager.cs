using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance{get;private set;}
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeSuccessed;
    public event EventHandler OnRecipeFailed;
    [SerializeField]private RecipeListSO recipeSOList;
    private List<RecipeSO> orderRecipeSOList = new List<RecipeSO>();
    [SerializeField]private float orderRate = 2;
    private float orderTimer = 0;
    // 下一次下单的随机间隔（秒）：开局第一单固定 1 秒后下单
    private float nextOrderDelay = 1f;
    private bool IsStartOrder = false;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        GameManager.Instance.OnStateChange += GameManager_OnStateChange;
        money = 0;
        // 读取当前关卡配置（未选关时保持 Inspector 默认值 = 沙盒模式）
        LevelSO level = LevelManager.GetCurrentLevel();
        if(level != null)
        {
            OrderMaxCount = level.orderMaxCount;
            orderRate = level.orderRate;
            if(level.availableRecipes != null && level.availableRecipes.Count > 0)
            {
                levelRecipePool = level.availableRecipes;
            }
        }
    }
    private void OnDestroy()
    {
        // 场景切换时解绑事件，防止对已销毁对象的悬空引用
        if(GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChange -= GameManager_OnStateChange;
        }
    }
    // ===== 金钱系统 =====
    private int money = 0;
    public event EventHandler OnMoneyChanged;
    private List<RecipeSO> levelRecipePool = null;
    public int GetMoney()
    {
        return money;
    }
    private void GameManager_OnStateChange(object sender,System.EventArgs e)
    {
        if(GameManager.Instance.IsGamePlayingState())
        {
            StartSpawnOrder();
        }
    }
    [SerializeField]private int OrderMaxCount = 5;
    private int SuccessCount = 0;
    private void Update()
    {
        if(IsStartOrder)
        {
            OrderUpdate();
        }
    }
    private void OrderUpdate()
    {
        orderTimer += Time.deltaTime;
        if(orderTimer >= nextOrderDelay)
        {
            orderTimer = 0;
            nextOrderDelay = GetRandomOrderInterval();
            OrderANewRecipe();
        }
    }
    // 随机下单间隔：围绕关卡配置的 orderRate 波动 ±30%，并夹在 1.5~6 秒之间
    // （既不会秒连单，也不会让玩家干等十几秒）
    private float GetRandomOrderInterval()
    {
        float baseRate = Mathf.Max(orderRate, 0.5f);
        float t = UnityEngine.Random.Range(baseRate * 0.7f, baseRate * 1.3f);
        return Mathf.Clamp(t, 1.5f, 6f);
    }
    private void OrderANewRecipe()
    {
        // 按"当前在架订单数"判断：客人吃完一单立刻补一单，保证不满时一直有单到倒计时结束
        // （旧版用历史累计下单数判断，只增不减——累计下过5单后永久停单，这就是"不满5单也不下单"的根因）
        if(orderRecipeSOList.Count >= OrderMaxCount) return;

        List<RecipeSO> pool = (levelRecipePool != null && levelRecipePool.Count > 0)
            ? levelRecipePool : recipeSOList.recipeSOList;
        int index = UnityEngine.Random.Range(0, pool.Count);
        orderRecipeSOList.Add(pool[index]);
        OnRecipeSpawned?.Invoke(this,EventArgs.Empty);
    }
    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject)
    {
        RecipeSO correctRecipe = null;
        foreach(RecipeSO recipe in orderRecipeSOList)
        {
            if(IsCorrect(recipe,plateKitchenObject))
            {
                correctRecipe = recipe;
                break;
            }
        }
        if(correctRecipe == null)
        {
            OnRecipeFailed?.Invoke(this,EventArgs.Empty);
            print("上菜失败，没有一个客人要的是这个");
            
        }
        else
        {
            orderRecipeSOList.Remove(correctRecipe);
            OnRecipeSuccessed.Invoke(this,EventArgs.Empty);
            print("上菜成功");
            SuccessCount++;
            // 按菜谱难度结算金钱（价格在 RecipeSO 资产里配置；未配置则按配料数兜底）
            int price = correctRecipe.price > 0
                ? correctRecipe.price
                : correctRecipe.kitchenObjectSOList.Count * 5;
            money += price;
            OnMoneyChanged?.Invoke(this,EventArgs.Empty);
        }
    }
    private bool IsCorrect(RecipeSO recipe,PlateKitchenObject plateKitchenObject)
    {
        List<KitchenObjectSO> list1 =recipe.kitchenObjectSOList;
        List<KitchenObjectSO> list2 =plateKitchenObject.GetKitchenObjectSOList();
        if(list1.Count != list2.Count) return false;
        foreach(KitchenObjectSO kitchenObjectSO in list1)
        {
            if(list2.Contains(kitchenObjectSO) == false)
            {
                return false;
            }
        }
        return true;
    }
    // 盘子当前内容是否与任一在架订单完全匹配（不消耗订单，用于汉堡配齐时自动盖上胚）
    public bool HasOrderMatching(PlateKitchenObject plateKitchenObject)
    {
        foreach(RecipeSO recipe in orderRecipeSOList)
        {
            if(IsCorrect(recipe, plateKitchenObject)) return true;
        }
        return false;
    }
    public List<RecipeSO> GetOrderList()
    {
        return orderRecipeSOList;
    }
    public void StartSpawnOrder()
    {
        IsStartOrder = true;
        orderTimer = 0;
        // 进游戏 1 秒立刻来第一单，之后走随机间隔
        nextOrderDelay = 1f;
    }
    public int GetSuccessCount()
    {
        return SuccessCount;
    }
}
