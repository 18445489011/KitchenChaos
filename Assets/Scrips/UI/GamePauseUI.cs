using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;



public class GamePauseUI : MonoBehaviour
{
    [SerializeField]private GameObject uiparent;
    [SerializeField]private Button resumeButton;
    [SerializeField]private Button menuButton;
    [SerializeField]private Button settingsButton;
    private void Start()
    {
        Hide();
        GameManager.Instance.OnGamePause += OnGamePause;
        GameManager.Instance.OnGameResume += OnGameResume;
        resumeButton.onClick.AddListener(() =>
        {
            GameManager.Instance.ToggleGame();
        });
        menuButton.onClick.AddListener(() =>
        {
            Loader.LoadScene(Loader.Scene.GameMenuScene);
        });
        settingsButton.onClick.AddListener(() =>
        {
            SettingsUI.Instance.Show();
        });
    }
    private void OnGamePause(object sender, EventArgs e)
    {
        Show();
    }
    private void OnGameResume(object sender, EventArgs e)
    {
        Hide();
    }
    private void Show()
    {
        uiparent.SetActive(true);
    }
    private void Hide()
    {
        uiparent.SetActive(false);
    }
}
