using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class SoundPopHandler : MonoBehaviour
{
    public Button Closebtn;
    public Button ContinueBtn;
    public Button NoBtn;
    public SettingsPanelHandler SettingsPanel;
    public Image yesGlow;
    public Image noGlow;

    void Start()
    {
        
        ContinueBtn.onClick.AddListener(ClosePanel);
        Closebtn.onClick.AddListener(ClosePanel);
        ContinueBtn.onClick.AddListener(hideSoundPop);
        NoBtn.onClick.AddListener(ClosePanel);
        WelcomeShineHanlder();
    }
    void HandleSound()
    {
    }
    void hideSoundPop()
    {
        gameObject.SetActive(false);
    }
    void enable_Togglesfx()
    {
    }

    void ClosePanel()
    {
        GameHud.instance.BtnshineControl();
       this.gameObject.SetActive(false);
    }

    void exit()

    {
        GameHud.instance.RedirectingPanel.SetActive(true);
    }
    void Update()
    {
        
    }

    public void WelcomeShineHanlder()
    {
        yesGlow.DOFade(1f, 0.5f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        noGlow.DOFade(1f, 0.5f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
    }
}
