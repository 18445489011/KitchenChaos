using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;



public class GameInput : MonoBehaviour
{
    private const string BINDING_OVERVERRIDES_KEY = "BindingOverrides";
    public static GameInput Instance{get;private set;}
    public event EventHandler OnInteractAction;
    public event EventHandler OnOperateAction;
    public event EventHandler OnPauseAction;
    private Gamecontrol gamecontrol;
    public enum BindingType
    {
        Up,
        Down,
        Left,
        Right,
        Interact,
        Operate,
        Pause,
    }
    private void Awake()
    {
        Instance = this;
        gamecontrol=new Gamecontrol();
        if(PlayerPrefs.HasKey(BINDING_OVERVERRIDES_KEY))
        {
            gamecontrol.LoadBindingOverridesFromJson(PlayerPrefs.GetString(BINDING_OVERVERRIDES_KEY));
        }
        
        gamecontrol.Player.Enable();//启用名为Player的行为操作
        gamecontrol.Player.Interact.performed += Interact_Performed;
        //当按下E交互键时，执行Interact_Performed方法
        gamecontrol.Player.Operate.performed += Operate_Performed;
        gamecontrol.Player.Pause.performed += Pause_Performed;
        //当按下F交互键时，执行Operate_Performed方法
        
    }
    // private void Update()
    // {
    //     if(Input.GetMouseButtonDown(0))
    //     {
    //         print("开始绑定");
    //         gamecontrol.Player.Disable();
    //         gamecontrol.Player.Move.PerformInteractiveRebinding(1)
    //             .OnComplete(callback =>
    //             {
    //                 print(callback.action.bindings[1].path);
    //                 print(callback.action.bindings[1].overridePath);
    //                 callback.Dispose();
    //                 print("绑定完成");
    //                 gamecontrol.Player.Enable();
    //             })
    //             .Start();
    //     }
    // }
    public void ReBinding(BindingType bindingType,Action onComplete)
    {
        gamecontrol.Player.Disable();
        InputAction inputAction = null;
        int index = -1;
        switch (bindingType)
        {
            case BindingType.Up:
                index = 1;
                inputAction = gamecontrol.Player.Move;
                break;
            case BindingType.Down:
                index = 2;
                inputAction = gamecontrol.Player.Move;
                break;
            case BindingType.Left:
                index = 3;
                inputAction = gamecontrol.Player.Move;
                break;
            case BindingType.Right:
                index = 4;
                inputAction = gamecontrol.Player.Move;
                break;
            case BindingType.Interact:
                index = 0;
                inputAction = gamecontrol.Player.Interact;
                break;
            case BindingType.Operate:
                index = 0;
                inputAction = gamecontrol.Player.Operate;
                break;
            case BindingType.Pause:
                index = 0;
                inputAction = gamecontrol.Player.Pause;
                break;
            default:
                break;
        }
        inputAction.PerformInteractiveRebinding(index).OnComplete(callback =>
        {
            callback.Dispose();
            gamecontrol.Player.Enable();
            // print(callback.action.bindings[index].path);
            // print(callback.action.bindings[index].overridePath);

            // print("绑定完成");
            //上述为测试用，实际绑定完成后，需要更新显示的按键名    
            onComplete?.Invoke();
            print(gamecontrol.SaveBindingOverridesAsJson());
            PlayerPrefs.SetString(BINDING_OVERVERRIDES_KEY,gamecontrol.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }).Start();
    }
    //供设置界面显示当前按键名（SettingsUI 的 upButtonText.text 等在用）
    public string GetBindingDisplayString(BindingType bindingType)
    {
        switch (bindingType)
        {
            case BindingType.Up:
                return gamecontrol.Player.Move.bindings[1].ToDisplayString();
            case BindingType.Down:
                return gamecontrol.Player.Move.bindings[2].ToDisplayString();
            case BindingType.Left:
                return gamecontrol.Player.Move.bindings[3].ToDisplayString();
            case BindingType.Right:
                return gamecontrol.Player.Move.bindings[4].ToDisplayString();
            case BindingType.Interact:
                return gamecontrol.Player.Interact.bindings[0].ToDisplayString();
            case BindingType.Operate:
                return gamecontrol.Player.Operate.bindings[0].ToDisplayString();
            case BindingType.Pause:
                return gamecontrol.Player.Pause.bindings[0].ToDisplayString();
            default:
                break;
        }
        return "";
    }
    private void OnDestroy()
    {
        gamecontrol.Player.Interact.performed -= Interact_Performed;
        gamecontrol.Player.Operate.performed -= Operate_Performed;
        gamecontrol.Player.Pause.performed -= Pause_Performed;
        gamecontrol.Dispose();
    }
     private void Pause_Performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this,EventArgs.Empty);
    }
    //提供Operate_Performed的方法
    private void Operate_Performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnOperateAction?.Invoke(this,EventArgs.Empty);
    }
    //提供Interact_Performed的方法
    private void Interact_Performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this,EventArgs.Empty);
        // OnInteractActionthrow new System.NotImplementedException();
    }
    
    public Vector3 GetMovementDirectionNormalized()
    {
        Vector2 inputVector2 = gamecontrol.Player.Move.ReadValue<Vector2>();
        //通过Input外界接入按键来使代码能访问并接受玩家操作
        // float horizontal = Input.GetAxisRaw("Horizontal");//对应控制X轴
        // float vertical = Input.GetAxisRaw("Vertical");//对应控制Z轴
        Vector3 direction = new Vector3(inputVector2.x,0,inputVector2.y);//三维向量控制主角移动
        direction = direction.normalized;
        //如果不加这行代码，则主角在X轴和Z轴上运行速度正常，但在X和Z同时（即往例如右上角移动）时会导致速度叠加，加入改行使（1，0，1）初始化变为（0.7，1，0.7）
        return direction;
    }
}
