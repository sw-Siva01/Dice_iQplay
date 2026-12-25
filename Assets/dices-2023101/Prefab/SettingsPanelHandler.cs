using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using IQPlay.GameClient;

public class SettingsPanelHandler : MonoBehaviour
{
    public RectTransform PanelTransform;
    [SerializeField] float xOffPos = 700;
    [SerializeField] Button exitBtn;
    [SerializeField] Button fullScreenBtn;
    [SerializeField] Button closeSettings;
    private bool SoundActive;
    [SerializeField] TMP_Text playerName;
    [SerializeField] Button openSpaceBtn;
    public static SettingsPanelHandler instance;

    private void Awake()
    {
        closeSettings.gameObject.SetActive(false);
         instance = this;
        exitBtn.onClick.RemoveAllListeners();
        exitBtn.onClick.AddListener(OnExitBtnClick);
        if (PanelTransform.gameObject.activeSelf)
        {
            openSpaceBtn.transform.GetComponent<Image>().raycastTarget = true;
        }
        openSpaceBtn.onClick.AddListener(() => { HideSettings(); });
        fullScreenBtn.onClick.AddListener(() => { ShowFullScreen(); });
    }
    private void Start()
    {
        //APIController.instance.OnAuthDataUpdate += OnUserDetailsUpdate;
        SessionEvents.OnUserDetailsUpdate += OnUserDetailsUpdate;
    }
    bool isSettingsOff = false;
    public void ShowSettings()
    {
        closeSettings.gameObject.SetActive(true);
        AudioController.instance.PlayButtonSound();
        openSpaceBtn.gameObject.SetActive(true);
        openSpaceBtn.transform.GetComponent<Image>().raycastTarget = true;
        //playerName.text = APIController.instance.userDetails.name;
        playerName.text = SessionState.name;
        gameObject.SetActive(true);
        PanelTransform.DOAnchorPosX(xOffPos, 0.1f);
    }
    public void HideSettings()
    {
        closeSettings.gameObject.SetActive(false);
        AudioController.instance.PlayButtonSound();
        openSpaceBtn.gameObject.SetActive(false);
        openSpaceBtn.transform.GetComponent<Image>().raycastTarget = false;
        PanelTransform.DOKill();
        PanelTransform.DOAnchorPosX(-640, 0.2f).SetEase(Ease.Linear);
    }
    private void ShowFullScreen()
    {
        HideSettings();
    }
    public void OnExitBtnClick()
    {
        HideSettings();
    }
    public void SetToggleValueFromAPI(bool sound, bool music)
    {
        AudioController.instance.SoundToggleControl(sound);
        AudioController.instance.MusicToggleControl(music);
    }
    void OnUserDetailsUpdate()
    {
        string sounds = LocalStorage.Load("Lootrix_sound");
        string musics = LocalStorage.Load("Lootrix_music");
        bool sound = false;
        bool music = false;
        if (string.IsNullOrEmpty(sounds) && string.IsNullOrEmpty(musics))
        {
            sound = true;
            music = false;
        }
        else
        {
            sound = sounds == "true";
            music = musics == "true";
        }
        SessionState.sound = sound;
        SessionState.music = music;
        SetToggleValueFromAPI(sound, music);
    }
}
