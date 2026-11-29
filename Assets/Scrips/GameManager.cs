using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance{get;private set;}
    public event EventHandler OnStateChange;
    public event EventHandler OnGamePause;
    public event EventHandler OnGameResume;
    private enum State
    {
        WaitingToStart,
        CountDownToStart,
        GamePlaying,
        GameOver
    }
    private State state;
    private float waitingToStartTimer = 2;
    private float countDownToStartTimer = 3;
    private float gamePlayingTimer = 60;
    private bool isGamePaused = false;
    private float gamePlayingTimeTotal;
    [SerializeField]private player player;
    void Awake()
    {
       Instance = this;
       // 读取当前关卡配置（未选关 = 沙盒模式，保持 Inspector 默认值）
       LevelSO level = LevelManager.GetCurrentLevel();
       if(level != null)
       {
           gamePlayingTimer = level.timeLimit;
       }
       gamePlayingTimeTotal = gamePlayingTimer;
    }
    private void Start()
    {

        TurnToWaitingToStart();
        GameInput.Instance.OnPauseAction += OnPauseAction;
        // 选关模式下自动生成金钱 HUD（沙盒模式不显示）
        if(LevelManager.GetCurrentLevel() != null)
        {
            new GameObject("MoneyUI", typeof(MoneyUI));
        }
    }
    private void OnPauseAction(object sender, EventArgs e)
    {
        if(SettingsUI.Instance != null && SettingsUI.Instance.IsOpen())
        {//设置页面开着时按ESC：只关闭设置退回暂停页面，不取消暂停
            SettingsUI.Instance.Hide();
            return;
        }
        ToggleGame();

    }
    // Update is called once per frame
    void Update()
    {
        switch(state)
        {
            case State.WaitingToStart:
                waitingToStartTimer -= Time.deltaTime;
                  if(waitingToStartTimer <= 0)
                {
                    TurnToCountDownToStart();
                }
                break;
            case State.CountDownToStart:
                countDownToStartTimer -= Time.deltaTime;
                if(countDownToStartTimer <= 0)
                    {
                       TurnToGamePlaying();
                    }
                break;
            case State.GamePlaying:
                gamePlayingTimer -= Time.deltaTime;
                if(gamePlayingTimer <= 0)
                    {
                       // 倒计时结束才结算：达标后不提前结束，玩家可以继续赚分冲更高评价
                       TurnToGameOver();
                    }
                break;
            case State.GameOver:
                break;
        }
    }
    private void TurnToWaitingToStart()
    {
        state = State.WaitingToStart;
        DisablePlayer();
        OnStateChange?.Invoke(this,EventArgs.Empty);
    }
    private void TurnToCountDownToStart()
    {
        state = State.CountDownToStart;
        DisablePlayer();
        OnStateChange?.Invoke(this,EventArgs.Empty);
    }
    private void TurnToGamePlaying()
    {
        state = State.GamePlaying;
        EnablePlayer();
        OnStateChange?.Invoke(this,EventArgs.Empty);
    }
    private void TurnToGameOver()
    {
        state = State.GameOver;
        DisablePlayer();
        OnStateChange?.Invoke(this,EventArgs.Empty);
    }
    private void DisablePlayer()
    {
        player.enabled = false;
    }
    private void EnablePlayer()
    {
        player.enabled = true;
    }
    public bool IsWaitingToStartState()
    {
        return state == State.WaitingToStart;
    }
    public bool IsCountDownState()
    {
        return state == State.CountDownToStart;
    }
    public bool IsGamePlayingState()
    {
        return state == State.GamePlaying;
    }
    public bool IsGameOverState()
    {
        return state == State.GameOver;
    }
    public float GetCountDownTimer()
    {
        return countDownToStartTimer;
    }
    public void ToggleGame()
    {
        isGamePaused = !isGamePaused;
        if(isGamePaused)
        {
            Time.timeScale = 0;
            OnGamePause?.Invoke(this,EventArgs.Empty);
        }
        else
        {
            Time.timeScale = 1;
            OnGameResume?.Invoke(this,EventArgs.Empty);
        }
    }
    public float GetGamePlayingTimer()
    {
        return gamePlayingTimer;
    }
    public float GetGamePlayingTimerNormalized()
    {
        return gamePlayingTimer / gamePlayingTimeTotal;
    }
    // 是否已达成关卡目标金额（未选关或未配置目标时永远 false）
    private bool IsMoneyTargetReached()
    {
        LevelSO level = LevelManager.GetCurrentLevel();
        if(level == null || level.targetMoney <= 0) return false;
        return OrderManager.Instance != null && OrderManager.Instance.GetMoney() >= level.targetMoney;
    }
    // 结算判定：未选关 = 沙盒模式一律视为通关；选了关 = 金额达标才通关
    public bool IsLevelPassed()
    {
        LevelSO level = LevelManager.GetCurrentLevel();
        if(level == null) return true;
        if(level.targetMoney <= 0) return true;
        return OrderManager.Instance != null && OrderManager.Instance.GetMoney() >= level.targetMoney;
    }
    // 评价等级：结算金额 ÷ 本关最低通过金额 的百分比越高，评价越高
    public string GetGradeText()
    {
        LevelSO level = LevelManager.GetCurrentLevel();
        if(level == null || level.targetMoney <= 0) return "";
        float money = OrderManager.Instance != null ? OrderManager.Instance.GetMoney() : 0;
        float ratio = money / level.targetMoney;
        if(ratio >= 2f)  return "评价：S 级 · 厨神降临！";
        if(ratio >= 1.5f) return "评价：A级 · 优秀大厨";
        if(ratio >= 1f)  return "评价：B级 · 合格出师";
        if(ratio >= 0.6f) return "评价：C级 · 就差一点点";
        return "评价：D级 · 回去练练刀工";
    }
}
