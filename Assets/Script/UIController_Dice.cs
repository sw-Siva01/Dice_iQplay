using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using IQPlay.GameClient;

public class UIController_Dice : MonoBehaviour
{
    public static UIController_Dice UIInstance;
    [Header("Class References")]
    [SerializeField] GameHud gameHud;

    public SettingsPanelHandler settingsPanel;

    private void Awake()
    {
        UIInstance   = this;
        gameHud.StartButton.interactable = false;
    }
    private void Start()
    {
        /*APIController.instance.OnSwitchingTab += SoundControl;
        APIController.instance.OnSwitchingTab += onSwitchTab;*/
        SessionEvents.OnSwitchingTab += onSwitchTab;
/*#if UNITY_WEBGL && !UNITY_EDITOR
        SessionEvents.OnSwitchingTabs("true");
#endif*/
    }
    void onSwitchTab(bool onSwitch)
    {
        AudioListener.volume = (SessionState.isOnline && SessionState.isInFocus) ? 1 : 0;
        if (onSwitch)
        {
            if (!GameManager.instance._isIngame)
            {
                if ((DateTime.Now - NetworkHandler.instance.GetLastActiveTime()).TotalSeconds >= 180)
                {
                    DebugHelper.Log($"Session Check on Switch Tab Success");
                    if (!NetworkHandler.instance.SessionPopup.activeSelf)
                        NetworkHandler.instance.SessionPopup.SetActive(true);
                }
                else
                {
                    DebugHelper.Log($"Session Check on Switch Tab Entered");
                    NetworkHandler.instance.SetDelay(180-(DateTime.Now - NetworkHandler.instance.GetLastActiveTime()).TotalSeconds);
                    NetworkHandler.instance.StartIdleSession();
                }
            }
        }
    }
    public void CheckSound()
    {
        SoundControl(SessionState.isInFocus);
    }
    void SoundControl(bool a)
    {
        if (a)
        {
            if (SessionState.isOnline && SessionState.isInFocus)
            {
                AudioListener.volume = 1f;
            }
            else
            {
                AudioListener.volume = 0f;
            }
        }
        else
        {
            AudioListener.volume = 0f;
        }
    }
}