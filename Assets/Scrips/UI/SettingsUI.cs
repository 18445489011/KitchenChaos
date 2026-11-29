using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsUI : MonoBehaviour
{
    public static SettingsUI Instance{get;private set;}
    [SerializeField] private GameObject uiParent;
    [SerializeField] private Button soundButton;
    [SerializeField] private TextMeshProUGUI soundButtonText;
    [SerializeField] private Button musicButton;
    [SerializeField] private TextMeshProUGUI musicButtonText;
    [SerializeField] private Button closeButton;


    [SerializeField] private Button upButton;
    [SerializeField] private Button downButton;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private Button interactButton;
    [SerializeField] private Button operateButton;
    [SerializeField] private Button pauseButton;


    [SerializeField] private TextMeshProUGUI upButtonText;
    [SerializeField] private TextMeshProUGUI downButtonText;
    [SerializeField] private TextMeshProUGUI leftButtonText;
    [SerializeField] private TextMeshProUGUI rightButtonText;
    [SerializeField] private TextMeshProUGUI interactButtonText;
    [SerializeField] private TextMeshProUGUI operateButtonText;
    [SerializeField] private TextMeshProUGUI pauseButtonText;


    [SerializeField] private GameObject rebindingHint;
    private void Start()
    {
        Hide();
        UpdateVisual();
        soundButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.ChangeVolume();
            UpdateVisual();
        });
        musicButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ChangeVolume();
            UpdateVisual();
        });
        closeButton.onClick.AddListener(() =>
        {
            Hide(); 
        });
        upButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Up);
        });
        downButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Down);
        });
        leftButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Left);
        });
        rightButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Right);
        });
        interactButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Interact);
        });
        operateButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Operate);
        });
        pauseButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.BindingType.Pause);
        });
    }
    private void Awake()
    {
        Instance = this;
    }


    public void Show()
    {
        uiParent.SetActive(true);
    }
    public bool IsOpen()//给GameManager用：ESC按下时判断设置页面是否开着
    {
        return uiParent.activeSelf;
    }
    public void Hide()
    {
        uiParent.SetActive(false);
    }
    void UpdateVisual()
    {
        soundButtonText.text = "音效大小：" + SoundManager.Instance.GetVolume();
        musicButtonText.text = "音乐大小：" + MusicManager.Instance.GetVolume();
        upButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Up);
        downButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Down);
        leftButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Left);
        rightButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Right);
        interactButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Interact);
        operateButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Operate);
        pauseButtonText.text = GameInput.Instance.GetBindingDisplayString(GameInput.BindingType.Pause);
    }
    private void ReBinding(GameInput.BindingType bindingType)
    {
        rebindingHint.SetActive(true);
       GameInput.Instance.ReBinding(bindingType,()=>
       {
           rebindingHint.SetActive(false);
           UpdateVisual();
       });
    }
}
