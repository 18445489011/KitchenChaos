using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningControl : MonoBehaviour
{
    private const string IS_FLICKER = "IsFlicker";//必须和ProgressBarUI.controller里的参数名完全一致（区分大小写）
    [SerializeField] private GameObject warningUI;
    [SerializeField] private Animator progressBarAnimator;
    private bool isWarning = false;
    private float warningSoundRate = .2f;
    private float warningSoundTimer = 0;
    private void Update()
    {
        if(isWarning)
        {
            warningSoundTimer += Time.deltaTime;
            if(warningSoundTimer >= warningSoundRate)
            {
                warningSoundTimer = 0;
                SoundManager.Instance.PlayWarningSound();
            }
        }
    }
    public void ShowWarning()
    {
        if(isWarning == false)
        {
            isWarning = true;
            warningUI.SetActive(true);
            progressBarAnimator.SetBool(IS_FLICKER,true);
        }
        
    }
    public void HideWarning()
    {
        isWarning = false;
        warningUI.SetActive(false);
        progressBarAnimator.SetBool(IS_FLICKER,false);
        progressBarAnimator.Play("EmptyState",0,0);//立刻跳回空状态：控制器里闪烁→空的过渡带退出时间，只SetBool的话闪烁动画会继续播完本轮循环并持续把进度条染红
    }
}
