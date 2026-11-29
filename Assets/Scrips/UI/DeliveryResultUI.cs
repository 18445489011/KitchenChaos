using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;



public class DeliveryResultUI : MonoBehaviour
{
    //注意：DiliverRuslut.controller 里没有任何参数（m_AnimatorParameters为空），
    //所以不能用SetTrigger("IsShow")——参数不存在时SetTrigger会静默失效。
    //这里改成：激活物体后用Play从第0帧强制重播弹出动画，播完按时长隐藏。
    [SerializeField]private Animator deliverySuccessUIAnimator;
    [SerializeField]private Animator deliveryFailUIAnimator;
    [SerializeField]private float popShowTime = 1;//弹出动画停留时长（秒），与动画时长一致
    void Start()
    {
        OrderManager.Instance.OnRecipeSuccessed += OrderManager_OnRecipeSuccessed;//事件名必须和OrderManager里一致
        OrderManager.Instance.OnRecipeFailed += OrderManager_OnRecipeFailed;
        deliverySuccessUIAnimator.gameObject.SetActive(false);//开局先藏起来
        deliveryFailUIAnimator.gameObject.SetActive(false);
    }
    void LateUpdate()
    {
        //世界空间Canvas和TextMesh一样：顺着它的forward方向看过去才是正面。
        //所以让forward背对相机（指向远处），玩家看到的就是正面。每帧强制，Self-healing。
        if(Camera.main == null) return;
        Vector3 away = transform.position - Camera.main.transform.position;
        away.y = 0;//只调水平朝向，牌子保持立着不随相机低头
        if(away.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(away);
        }
    }
    private void OrderManager_OnRecipeSuccessed(object sender, EventArgs e)
    {
        ShowPop(deliverySuccessUIAnimator);
    }
    private void OrderManager_OnRecipeFailed(object sender, EventArgs e)
    {
        ShowPop(deliveryFailUIAnimator);
    }
    private void ShowPop(Animator animator)
    {
        animator.gameObject.SetActive(true);//SetActive在GameObject上，不在Animator上
        animator.Play("DeliveryRusultUI",-1,0f);//从第0帧重播默认弹出动画（-1=所有层，0=归一化时间0）
        StartCoroutine(HideAfterPlay(animator,popShowTime));
    }
    private IEnumerator HideAfterPlay(Animator animator,float seconds)
    {
        yield return new WaitForSeconds(seconds);
        animator.gameObject.SetActive(false);//播完藏回去，等下一次事件
    }
}
