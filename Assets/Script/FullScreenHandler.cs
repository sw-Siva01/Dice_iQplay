using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.AudioSettings;

public class FullScreenHandler : MonoBehaviour
{

    public static FullScreenHandler instance;
    [Header("------------Game Objects------------")]
    [SerializeField] GameObject historyPanel;
    [SerializeField] GameObject historyPanelFullScreen;
    [SerializeField] GameObject betButtons;
    [SerializeField] GameObject betButtonsFullScreen;
    [SerializeField] GameObject betPanel;
    [SerializeField] GameObject betPanelFullScreen;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject winPanelFullScreen;
    [SerializeField] GameObject fulscreenBg;
    [SerializeField] GameObject verticalBg;


    public GameObject Limitpanel;


    [Header("------------UI Elements------------")]

    public static LandScapeManager Instance;

    public ScreenOrientation CurrentOrientation;
    private ScreenOrientation PreviousOrientation;

    [Header("--Bool--")]
    public bool fullScreen;

    [Header("--Button Elements--")]

    public Button PlusBtn;
    public Button MinusBtn;
    public Button LowButton;
    public Button HighButton;
    public Button StartButton;
    public Button FiveRs;
    public Button TwentyFiveRs;
    public Button FiftyRs;
    public Button HundredRs;
    public Button[] SelectAmtBtns;
    public List<Button> ShortCutBtns = new();
    public List<TMP_Text> ButtonText = new();

    public Image IdleGlow1;
    public Image IdleGlow2;
    public Image IdleGlow5;
    public Image IdleGlow10;
    public Image LowBtnShine;
    public Image HighBtnShine;


    [Header("--Text--")]
    public TMP_Text Button1_txt;
    public TMP_Text Button2_txt;
    public TMP_Text BetAmount_input;
    public TMP_InputField BetAmtInput;
    public Slider Fullscreenslider;
    public TMP_Text FullScreenchance_txt;
    public TMP_Text FullScreenPayoutTxt;
    public TMP_Text FullScreenpotentialWinTxt;

    int lastWidth, lastHeight;


    private void Awake()
    {
        instance = this; 
    }


    private void Start()
    {
        ApplyUI();
        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }
    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            ApplyUI();
        }
    }
    void ApplyUI()
    {
        float aspect = (float)Screen.width / Screen.height;
        bool isMobile = Screen.width < 900 || aspect < 1.6f;

        fullScreen = !isMobile;

        historyPanel.SetActive(isMobile);
        historyPanelFullScreen.SetActive(!isMobile);
        betButtons.SetActive(isMobile);
        betButtonsFullScreen.SetActive(!isMobile);
        betPanel.SetActive(isMobile);
        betPanelFullScreen.SetActive(!isMobile);
        winPanel.SetActive(isMobile);
        winPanelFullScreen.SetActive(!isMobile);
        verticalBg.SetActive(isMobile);
        winPanelFullScreen.SetActive(!isMobile);
        Debug.Log("Dynamic UI Change ismobile " + isMobile);
    }
}

[Serializable]
public enum ScreenOrientation
{
    None,
    Portrait,
    Landscape
}
