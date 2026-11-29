using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class CountDownUI : MonoBehaviour
{
    private const string IS_SHAKE = "IsShake";
    [SerializeField]private TextMeshProUGUI numberTest;
    private Animator animator;
    private int PreNumber = -1;
    
    private void Start()
    {
        animator = GetComponent<Animator>();//先在自己身上找
        if(animator == null)//自己身上没有：去子物体里找（Animator实际挂在Number上）
        {
            animator = GetComponentInChildren<Animator>(true);
        }
        GameManager.Instance.OnStateChange += GameManager_OnStateChange;
    }
    private void Update()
    {
        if(GameManager.Instance.IsCountDownState())
        {
            int nowNumber = Mathf.CeilToInt(GameManager.Instance.GetCountDownTimer());
            numberTest.text = nowNumber.ToString();

            if(nowNumber != PreNumber)
            {
                PreNumber = nowNumber;
                animator.SetTrigger(IS_SHAKE);
                SoundManager.Instance.PlayCountDownSound();
            }
        }
    }
    private void GameManager_OnStateChange(object sender,System.EventArgs e)
    {
        if(GameManager.Instance.IsCountDownState())
        {
            numberTest.gameObject.SetActive(true);
        }
        else
        {
            numberTest.gameObject.SetActive(false);
        }
    }
}
