using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UIElements;

public class StoveCounter : BaseCounter
{
    [SerializeField]private FryingRecipeListSO fryingRecipeList;
    [SerializeField]private FryingRecipeListSO BurningRecipeList;
    [SerializeField]private StoveCounterVisual stoveCounterVisual;
    [SerializeField]private ProgressBarUI progressBarUI;
    [SerializeField]private AudioSource sound;
    public enum StoveState
    {
        Idle,
        Frying,
        Burning,
    }
    private FryingRecipe fryingRecipe;
    private float fryingTimer = 0;
    private StoveState state = StoveState.Idle;
    private WarningControl warningControl;
    private float soundBaseVolume;//Inspector里调好的基准音量，实际音量=基准×音效总音量
    private void Start()
    {
        warningControl = GetComponent<WarningControl>();
        soundBaseVolume = sound.volume;
        SoundManager.Instance.OnVolumeChanged += SoundManager_OnVolumeChanged;
        UpdateSoundVolume();
    }
    private void OnDestroy()
    {
        if(SoundManager.Instance != null)
        {
            SoundManager.Instance.OnVolumeChanged -= SoundManager_OnVolumeChanged;//退订，防止场景重载后访问已销毁对象
        }
    }
    private void SoundManager_OnVolumeChanged(object sender, EventArgs e)
    {
        UpdateSoundVolume();
    }
    private void UpdateSoundVolume()
    {
        if(sound != null)
        {
            sound.volume = soundBaseVolume * SoundManager.Instance.GetVolumeNormalized();//煎肉声跟随音效总音量（0~10换算成0~1）
        }
    }
    public override void Interact(player player)
    {
         if(player.IsHaveKitchenObject())
        {//手上有食材
            if(IsHaveKitchenObject() == false )
            {//当前柜台为空
                if( fryingRecipeList.TryGetFryingRecipe(player.GetKitchenObject().GetKitchenObjectSO(),out FryingRecipe fryingRecipe))
                {
                    TransferKitchenObject(player,this);
                    StartFrying(fryingRecipe);
                }
                else if(BurningRecipeList.TryGetFryingRecipe(player.GetKitchenObject().GetKitchenObjectSO(),out FryingRecipe burningRecipe))
                {
                    TransferKitchenObject(player,this);
                    StartBurning(burningRecipe);
                }
                else
                {
                    
                }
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
                TurnToIdle();
                TransferKitchenObject(this,player);
                
            }
        }
    }
    private void Update()
    {
        switch(state)
        {
            case StoveState.Idle:
                break;
            case StoveState.Frying:
                fryingTimer += Time.deltaTime;
                progressBarUI.UpdateProgress(fryingTimer/fryingRecipe.fryingTime);
                if(fryingTimer >= fryingRecipe.fryingTime)
                {
                    DestroyKitchenObject();
                    CreatKitchenObject(fryingRecipe.output.prefab);
                    state = StoveState.Burning;

                    BurningRecipeList.TryGetFryingRecipe(GetKitchenObject().GetKitchenObjectSO(),out FryingRecipe newFryingRecipe);
                    StartBurning(newFryingRecipe);
                    // fryingTimer = 0;
                    // KitchenObjectSO kitchenObjectSO = fryingRecipe.output;
                    // KitchenObject kitchenObject = KitchenObject.Spawn(kitchenObjectSO,this);
                    // TransferKitchenObject(this,kitchenObject);
                    // state = StoveState.Burning;
                }
                break;
            case StoveState.Burning:
            fryingTimer += Time.deltaTime;
            progressBarUI.UpdateProgress(fryingTimer/fryingRecipe.fryingTime);
            float warningTime = .5f;//熟肉烧到一半就开始警告，提醒玩家快烧焦了
                if(fryingTimer >= fryingRecipe.fryingTime * warningTime)
                {
                    warningControl.ShowWarning();
                }
            if(fryingTimer >= fryingRecipe.fryingTime)
                {

                    DestroyKitchenObject();
                    CreatKitchenObject(fryingRecipe.output.prefab);
                    TurnToIdle();
                }
                
                break;
            default:
                break;
            //把frying状态和Burning状态分开的原因：
            //虽然大体上来看，二者调用的方法以及所用到的烹饪配方的地方各个相同
            //但frying状态下是正常运行的煎炉，而到了Burning阶段则需要提醒
            //分开后方便在后续写代码在Burning里写提示，写下此段时注意我已经把原本
            //的Frying食谱中两个都包含变为了Frying和Burning两个食谱
        }
    }
    private void StartFrying(FryingRecipe fryingRecipe)
    {
        fryingTimer = 0;
        this.fryingRecipe = fryingRecipe;
        state = StoveState.Frying;
        stoveCounterVisual.ShowStoveEffect();
        sound.Play();
    }
    private void StartBurning(FryingRecipe fryingRecipe)
    {
        if(fryingRecipe == null)
        {
            Debug.LogWarning("无法获得烹饪配方，进行Buring");
            TurnToIdle();
            return;
        }//安全检查
        fryingTimer = 0;
        this.fryingRecipe = fryingRecipe;
        state = StoveState.Burning;
        stoveCounterVisual.ShowStoveEffect();
        sound.Play();
    }
    private void TurnToIdle()
    {
        warningControl.HideWarning();//先关警告+把动画机拉回空状态（要在进度条隐藏前做，隐藏后动画机就不再求值了）
        progressBarUI.Hide();
        state = StoveState.Idle;
        stoveCounterVisual.HideStoveEffect();
        sound.Pause();
    }
}