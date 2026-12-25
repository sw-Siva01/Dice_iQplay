using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using IQPlay.GameClient;

public class GameHud : MonoBehaviour
{
    public static GameHud instance;
    [Header("------------UI Elements------------")]
    [Header("--Text--")]
    [SerializeField] TMP_Text button1_txt;
    [SerializeField] TMP_Text button2_txt;
    public TMP_Text MainSlider_value;
    public TMP_Text BetAmount_input;
    [SerializeField] TMP_Text payoutTEXT;
    public TMP_Text PlayerBalance;
    public TMP_Text WinAMountPopUp;
    public TMP_Text MutiplayerforPopup;
    public TMP_Text DemoTxt;

    [Header("--Images--")]
    public Image Meter1;
    public Image Meter2;
    [SerializeField] Image buttonActiveImage;
    [SerializeField] Image active5;
    [SerializeField] Image activeShine5, activeShine25, activeShine50, activeShine100;
    [SerializeField] Image lowBg, highBg;
    public Image LowGlow;
    public Image HighGlow;
    [SerializeField] Image minusGlow;
    [SerializeField] Image plusGlow;
    [SerializeField] Image idleGlow1;
    [SerializeField] Image idleGlow2;
    [SerializeField] Image idleGlow5;
    [SerializeField] Image idleGlow10;
    public Image SliderHideImg;
    [SerializeField] Image lowArrowBg;
    [SerializeField] Image walletShine;
    [SerializeField] Image payoutGlow;
    [SerializeField] Image betAmtGlow;
    [SerializeField] Image winAmountGlow;
    [SerializeField] Image lowText_img;
    [SerializeField] Image highText_img;
    public Image LowBtnShine;
    public Image HighBtnShine;
    [SerializeField] Image bubble1;
    [SerializeField] Image bubble2;
    [SerializeField] Image bubble3;
    [SerializeField] Image bubble4;
    public Image Winbg;
    public Image StartButtonGlow;
    public Image ResultGlow;
    [SerializeField] Image chanceGlow;
    [SerializeField] Image lowBtnHighlight;
    [SerializeField] Image highBtnHighlight;

    [Header("--WinAnimation--")]
    [SerializeField] RectTransform parent;
    [SerializeField] Image image;
    [SerializeField] RectTransform parent1;
    [SerializeField] Image image1;
    [SerializeField] Vector3 endValueParent;
    [SerializeField] float parentDelay;
    [SerializeField] Color endValueChild;
    [SerializeField] float childDelay;

    [Header("--Button Elements--")]
    public Button PlusBtn;
    public Button MinusBtn;
    public Button LowButton;
    public Button HighButton;
    public Button StartButton;
    [SerializeField] Button fiveRs;
    [SerializeField] Button twentyFiveRs;
    [SerializeField] Button fiftyRs;
    [SerializeField] Button hundredRs;
    [SerializeField] Button setting;
    [SerializeField] Button[] selectAmtBtns;

    [Header("--GameObjects--")]
    public GameObject MainSliderShine;
    public GameObject HandGesture;
    [SerializeField] GameObject[] activeImages;
    [SerializeField] GameObject closeBtn, closeBTnReal;
    public GameObject StartButtonShine;

    [Header("--Slider--")]
    public Slider Main_Slider;
    [SerializeField] Slider slider;

    [Header("--Popups--")]
    public GameObject HowToPlay;
    public GameObject InsufficientPopup, InsufficientPopupDemo;
    public GameObject WinPopUpPanel;
    public GameObject LoadingScreen;
    public GameObject LossPopUpPanel;
    [SerializeField] GameObject limit_Popup;
    public GameObject RedirectingPanel;
    public ScrollRect ScrollView;
    [SerializeField] SettingsPanelHandler settingsPanel;
    [SerializeField] GameObject gameLimitPanel;
    public GameObject ProvablyFairPanel;
    public GameObject BetHistoryPanel;

    [Header("--Color--")]
    [SerializeField] Color btnBgChangecolor;
    [SerializeField] Color amtBtnDisableclr;
    [SerializeField] Color amtBtnEnableclr;
    Color newdisabledColor = new Color(.4f, .4f, .4f, 255f);
    Color newButtonDisbledColor = new Color(0.454902f, 0.3882353f, 0.3882353f, 255f);
    Color AmtBtntextEnable = new Color(195, 195, 195, 225);
    Color AmtBtntextDisable = new Color(123, 123, 123, 225);
    Color NewTextColor;
    Color DefaultColor;
    public List<Color> HistoryColor = new();

    [Header("--Others--")]
    [SerializeField] Vector3 newScsle = new Vector3(0.95f, 0.95f, 1);
    [SerializeField] Vector3 newScsle1 = new Vector3(1.05f, 1.05f, 1);
    public RectTransform LowShine;
    public RectTransform HighShine;
    public List<TMP_Text> ButtonText = new();
    public List<Button> ShortCutBtns = new();
    public AudioSource[] audioSources;  // 0 => Button , 1 -> Chance , 2 -> SliderDrag , 3-> Slider End , 4 -> Win , 5 -> Lose , 6->Background

    [Header("Portrail")]
    public UnityEngine.UI.Slider ValueSlider;
    [SerializeField] TMP_Text chance_txt;
    public TMP_Text PotentialWinTxt;

    [Header("fullscreen")]
    public UnityEngine.UI.Slider FullvalueSlider;
    [SerializeField] TMP_Text fullchance_txt;
    [SerializeField] TMP_Text fullPayoutTxt;
    public TMP_Text FullpotentialWinTxt;

    [Header("Data Types")]
    public float WinAmount;
    [SerializeField] float payoutval;
    public float PayOutValue;
    [SerializeField] GameObject sliderShine;
    private void Awake()
    {
        instance = this;
        StartButton.interactable = false;
        setting.onClick.AddListener(() => { CallSettingAction(); });
        active5.gameObject.SetActive(true);
        instance = this;
        ValueSlider.onValueChanged.RemoveAllListeners();
        FullvalueSlider.onValueChanged.RemoveAllListeners();
        ValueSlider.onValueChanged.AddListener(OnPortraitSliderChanged);
        FullvalueSlider.onValueChanged.AddListener(OnFullscreenSliderChanged);
        if (FullScreenHandler.instance != null && FullScreenHandler.instance.Fullscreenslider != null)
        {
            FullScreenHandler.instance.Fullscreenslider.onValueChanged.RemoveAllListeners();
            FullScreenHandler.instance.Fullscreenslider.onValueChanged.AddListener(UpdateStats);
        }
    }
    private void Start()
    {
        chance_txt.text = ValueSlider.value.ToString("0.00") + "%";
        fullchance_txt.text = FullvalueSlider.value.ToString("0.00") + "%";
        float startValue = 0.5f;
        ValueSlider.SetValueWithoutNotify(startValue);
        FullvalueSlider.SetValueWithoutNotify(startValue);
        UpdateStats(startValue);
        float value = 0;
        UpdateStats(ValueSlider.value);
        UpdateStats(FullvalueSlider.value);

        DOTween.To(() => value, x =>
        {
            value = x;
            ValueSlider.value = value;
        }, 0.5f, 0.03f);

        foreach (Button btn in selectAmtBtns)
        {
            btn.onClick.AddListener(() => selectBetAmountAnimation(btn));
        }

        foreach (Button btn in FullScreenHandler.instance.SelectAmtBtns)
        {
            btn.onClick.AddListener(() => selectBetAmountAnimation(btn));
        }
    }
    public void EnableBtns(bool _isTrue)
    {
        StartButton.interactable = _isTrue;
        fiveRs.interactable = _isTrue;
        twentyFiveRs.interactable = _isTrue;
        fiftyRs.interactable = _isTrue;
        hundredRs.interactable = _isTrue;
        FullScreenHandler.instance.FiveRs.interactable = _isTrue;
        FullScreenHandler.instance.TwentyFiveRs.interactable = _isTrue;
        FullScreenHandler.instance.FiftyRs.interactable = _isTrue;
        FullScreenHandler.instance.HundredRs.interactable = _isTrue;
        LowBtnShine.gameObject.SetActive(_isTrue);
        HighBtnShine.gameObject.SetActive(_isTrue);
        FullScreenHandler.instance.LowBtnShine.gameObject.SetActive(_isTrue);
        FullScreenHandler.instance.HighBtnShine.gameObject.SetActive(_isTrue);
        ValueSlider.interactable = _isTrue;
        FullvalueSlider.interactable = _isTrue;
        ValueSlider.GetComponent<CanvasGroup>().blocksRaycasts = _isTrue;
        FullvalueSlider.GetComponent<CanvasGroup>().blocksRaycasts = _isTrue;
        /////////old////////////////
        PlusBtn.interactable = _isTrue;
        FullScreenHandler.instance.PlusBtn.interactable = _isTrue;
        MinusBtn.interactable = _isTrue;
        FullScreenHandler.instance.MinusBtn.interactable = _isTrue;
        slider.interactable = _isTrue;
        StartButtonShine.SetActive(_isTrue);
        sliderShine.SetActive(_isTrue);
        chanceGlow.gameObject.SetActive(_isTrue);
        payoutGlow.gameObject.SetActive(_isTrue);
        if (_isTrue)
        {
            buttonActiveImage.color = new Color32(44, 188, 155, 255);
        }
        else
        {
            buttonActiveImage.color = new Color32(31, 94, 69, 255);
        }
        SliderHideImg.gameObject.SetActive(!_isTrue);
    }
    public void setamtcl(bool _isTrue)
    {
        foreach (TMP_Text TMP_Text in ButtonText)
        {
            TMP_Text.color = _isTrue ? amtBtnEnableclr : amtBtnDisableclr;
        }

        foreach (TMP_Text TMP_Text in FullScreenHandler.instance.ButtonText)
        {
            TMP_Text.color = _isTrue ? amtBtnEnableclr : amtBtnDisableclr;
        }
    }
    public void LowHighInteractable(bool _isTrue, float resultIndex)
    {
        LowShine.gameObject.SetActive(false);
        HighShine.gameObject.SetActive(false);
        if (_isTrue == false && resultIndex == 0)
        {
            button2_txt.color = newButtonDisbledColor;
            FullScreenHandler.instance.Button2_txt.color = newButtonDisbledColor;
            highText_img.color = btnBgChangecolor;
            highText_img.color = btnBgChangecolor;
            ColorBlock colors = HighButton.colors;
            colors.disabledColor = new Color(.4f, .4f, .4f, 1f);
            HighButton.colors = colors;
            LowButton.GetComponent<Image>().color = Color.white;
            FullScreenHandler.instance.LowButton.GetComponent<Image>().color = Color.white;
            highBg.color = newButtonDisbledColor;
        }
        else if (_isTrue == false && resultIndex == 1)
        {
            button1_txt.color = newButtonDisbledColor;
            FullScreenHandler.instance.Button1_txt.color = newButtonDisbledColor;
            lowText_img.color = btnBgChangecolor;
            lowText_img.color = btnBgChangecolor;
            ColorBlock colors = HighButton.colors;
            colors.disabledColor = new Color(.4f, .4f, .4f, 1f);
            LowButton.colors = colors;
            FullScreenHandler.instance.LowButton.colors = colors;
            HighButton.GetComponent<Image>().color = Color.white;
            lowBg.color = newButtonDisbledColor;
        }
        else if (_isTrue == true)
        {
            Invoke(nameof(initialBtReset), 1f);
        }
        foreach (var image in activeImages)
        {
            image.SetActive(false);
        }
    }
    public void enableinputfieldhandler(bool _isTrue)
    {
        BetInputController.Instance.BetAmtInput.interactable = _isTrue;
        FullScreenHandler.instance.BetAmtInput.interactable = _isTrue;
    }
    public void SetActiveBtnImg(int val)
    {
        for (int i = 0; i < SessionState.entryAmountDetails.betValues.Count; i++)
        {
            if (val == SessionState.entryAmountDetails.betValues[i])
            {
                switch (i)
                {
                    case 0:
                        ChangeSelectAmttextColor(0); // only button 0 text color changes
                        activeShine5.DOFade(1f, 0.5f).SetEase(Ease.Linear).SetLoops(1, LoopType.Yoyo);
                        DG.Tweening.Sequence seq0 = DOTween.Sequence();
                        seq0.Append(idleGlow1.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq0.Append(idleGlow1.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq0.AppendCallback(() => ChangeDeselctAmtColot(0)); // reset only button 0 color
                        DG.Tweening.Sequence seq01 = DOTween.Sequence();
                        seq01.Append(FullScreenHandler.instance.IdleGlow1.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq01.Append(FullScreenHandler.instance.IdleGlow1.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq01.AppendCallback(() => ChangeDeselctAmtColot(0)); // reset only button 0 color
                        break;
                    case 1:
                        ChangeSelectAmttextColor(1); // only button 0 text color changes
                        activeShine25.DOFade(1f, 0.5f).SetEase(Ease.Linear).SetLoops(1, LoopType.Yoyo);
                        DG.Tweening.Sequence seq1 = DOTween.Sequence();
                        seq1.Append(idleGlow2.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq1.Append(idleGlow2.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq1.AppendCallback(() => ChangeDeselctAmtColot(1)); // reset only button 0 color
                        DG.Tweening.Sequence seq11 = DOTween.Sequence();
                        seq11.Append(FullScreenHandler.instance.IdleGlow2.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq11.Append(FullScreenHandler.instance.IdleGlow2.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq11.AppendCallback(() => ChangeDeselctAmtColot(1)); // reset only button 0 colo

                        break;
                    case 2:
                        ChangeSelectAmttextColor(2); // only button 0 text color changes
                        activeShine50.DOFade(1f, 0.5f).SetEase(Ease.Linear).SetLoops(1, LoopType.Yoyo);
                        DG.Tweening.Sequence seq2 = DOTween.Sequence();
                        seq2.Append(idleGlow5.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq2.Append(idleGlow5.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq2.AppendCallback(() => ChangeDeselctAmtColot(2)); // reset only button 0 color
                        DG.Tweening.Sequence seq22 = DOTween.Sequence();
                        seq22.Append(FullScreenHandler.instance.IdleGlow5.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq22.Append(FullScreenHandler.instance.IdleGlow5.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq22.AppendCallback(() => ChangeDeselctAmtColot(2)); // reset only button 0 color
                        break;
                    case 3:
                        ChangeSelectAmttextColor(3); // only button 0 text color changes
                        activeShine100.DOFade(1f, 0.5f).SetEase(Ease.Linear).SetLoops(1, LoopType.Yoyo);
                        DG.Tweening.Sequence seq3 = DOTween.Sequence();
                        seq3.Append(idleGlow10.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq3.Append(idleGlow10.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq3.AppendCallback(() => ChangeDeselctAmtColot(3)); // reset only button 0 color
                        DG.Tweening.Sequence seq33 = DOTween.Sequence();
                        seq33.Append(FullScreenHandler.instance.IdleGlow10.DOFade(1f, 0.1f).SetEase(Ease.Linear));
                        seq33.Append(FullScreenHandler.instance.IdleGlow10.DOFade(0f, 0.5f).SetEase(Ease.Linear));
                        seq33.AppendCallback(() => ChangeDeselctAmtColot(3)); // reset only button 0 color
                        break;
                }
                break;
            }
        }
    }
    public void CloseBtnFn(bool _isTrue)
    {
        closeBtn.gameObject.SetActive(_isTrue);
        closeBTnReal.gameObject.SetActive(_isTrue);
    }
    public void setSliderDragSound()
    {
        if (!AudioController.instance.sliderSound.isPlaying)
        {
            AudioController.instance.sliderSound.Play();
        }
    }
    public void setAutosliderSound()
    {
        if (!AudioController.instance.autoSliderSound.isPlaying)
        {
            AudioController.instance.autoSliderSound.Play();
            AudioController.instance.autoSliderSound.loop = true;
        }
    }
    public void ButtonRangeUpdate()
    {
        float chance = GameManager.instance.ChanceNumber;
        GameManager.instance.MaxValue = chance;
        GameManager.instance.MaxValue = Mathf.Abs(99.99f - chance);
        button1_txt.text = chance.ToString("F2");
        FullScreenHandler.instance.Button1_txt.text = chance.ToString("F2");
        button2_txt.text = (99.99f - chance).ToString("F2");
        FullScreenHandler.instance.Button2_txt.text = (99.99f - chance).ToString("F2");
        Meter1.fillAmount = Mathf.Max(0.01f, chance / 100f);
        Meter2.fillAmount = Mathf.Max(0.01f, chance / 100f);
        Invoke(nameof(setSliderDragSound), 0.1f);
    }
    public void CallSettingAction()
    {
        if (settingsPanel.PanelTransform.anchoredPosition.x < 590)
        {
            settingsPanel.ShowSettings();
        }
        else
        {
            settingsPanel.HideSettings();
        }
    }
    public void GameLimitHandle()
    {
        gameLimitPanel.SetActive(true);
    }
    public void PlusMinusControl()
    {
        PlusBtn.interactable = (GameManager.instance.BetAmtVal < SessionState.entryAmountDetails.maxBetValue);
        FullScreenHandler.instance.PlusBtn.interactable = (GameManager.instance.BetAmtVal < SessionState.entryAmountDetails.maxBetValue);
        MinusBtn.interactable = (GameManager.instance.BetAmtVal > SessionState.entryAmountDetails.minBetValue);
        FullScreenHandler.instance.MinusBtn.interactable = (GameManager.instance.BetAmtVal > SessionState.entryAmountDetails.minBetValue);
    }
    public void setcolorShade()
    {
        payoutGlow.DOFade(1f, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            payoutGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
        });

        chanceGlow.DOFade(1f, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            chanceGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
        });

    }
    public void betAmountGlow()
    {
        betAmtGlow.DOFade(1f, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            betAmtGlow.DOFade(0f, 0.2f).SetEase(Ease.Linear)/*.SetLoops(3, LoopType.Yoyo)*/;
        });
    }
    public void HighClickAnimation()
    {
        float delay1 = 2f;
        float delay2 = 0.5f;

        // Sequence for HighBtnHighlight (runs once)
        DOTween.Sequence()
            .Append(highBtnHighlight.DOFade(1f, 0.1f))
            .Append(highBtnHighlight.DOFade(0f, 1f))
            .AppendInterval(delay1)
            .SetEase(Ease.Linear);

        // Sequence for highGlow (runs once)
        DOTween.Sequence()
            .Append(HighGlow.DOFade(1f, 0.1f))
            .Append(HighGlow.DOFade(0f, 1f))
            .AppendInterval(delay2)
            .SetEase(Ease.Linear);
    }
    public void LowClickAnimation()
    {
        float delay1 = 2f;
        float delay2 = 0.5f;

        // Sequence for HighBtnHighlight (runs once)
        DOTween.Sequence()
            .Append(lowBtnHighlight.DOFade(1f, 0.1f))
            .Append(lowBtnHighlight.DOFade(0f, 1f))
            .AppendInterval(delay1)
            .SetEase(Ease.Linear);

        // Sequence for highGlow (runs once)
        DOTween.Sequence()
            .Append(LowGlow.DOFade(1f, 0.1f))
            .Append(LowGlow.DOFade(0f, 1f))
            .AppendInterval(delay2)
            .SetEase(Ease.Linear);
    }
    public void walletGlow()
    {
        walletShine.DOFade(1f, 01f).SetEase(Ease.Linear).OnComplete(() =>
        {
            walletShine.DOFade(0f, 0.5f).SetEase(Ease.Linear);
        });
    }
    public void minusBtnGlow()
    {
        minusGlow.DOFade(1f, 0.10f).SetEase(Ease.Linear).OnComplete(() =>
        {
            minusGlow.DOFade(0f, 0.2f).SetEase(Ease.Linear);
        });
    }
    public void plusBtnGlow()
    {
        plusGlow.DOFade(1f, 0.10f).SetEase(Ease.Linear).OnComplete(() =>
        {
            plusGlow.DOFade(0f, 0.2f).SetEase(Ease.Linear);
        });
    }
    void selectBetAmountAnimation(Button clickedButton)
    {
        clickedButton.transform.DOScale(1.1f, 0.1f).SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                clickedButton.transform.DOScale(1f, 0.1f).SetEase(Ease.InQuad);
            });
    }
    public void winAmountGloww()
    {
        winAmountGlow.DOFade(1f, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            winAmountGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
        });
    }
    public void BtnshineControl()
    {
        bubble1.gameObject.SetActive(true);
        bubble2.gameObject.SetActive(true);
        bubble3.gameObject.SetActive(true);
        bubble4.gameObject.SetActive(true);
        HandGesture.SetActive(true);
    }
    public void limitpopupControl()
    {
        StopCoroutine(limitPopup());
        StartCoroutine(limitPopup());
    }
    public void limitpopupControlfullscreen()
    {
        StopCoroutine(limitPopupfullscreen());
        StartCoroutine(limitPopupfullscreen());
    }
    public void WinAnimation()
    {
        WinAnimationRotateAndColor(parent, image, endValueParent, parentDelay, endValueChild, childDelay);
        WinAnimationRotateAndColor(parent1, image1, -endValueParent, parentDelay, endValueChild, childDelay);
    }
    private void WinAnimationRotateAndColor(RectTransform targetParent, Image targetImage, Vector3 rotation, float delay, Color color, float colorDelay)
    {
        targetParent.DOLocalRotate(rotation, delay, RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear)
                    .SetLoops(-1);

        targetImage.DOColor(color, colorDelay)
                   .SetEase(Ease.Linear)
                   .SetLoops(-1, LoopType.Yoyo);
    }
    IEnumerator limitPopup()
    {
        limit_Popup.SetActive(true);
        yield return new WaitForSeconds(1f);
        limit_Popup.SetActive(false);
    }
    IEnumerator limitPopupfullscreen()
    {
        FullScreenHandler.instance.Limitpanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        FullScreenHandler.instance.Limitpanel.SetActive(false);
    }
    public void LHBtnControl(bool _isBool)
    {
        LowButton.interactable = _isBool;
        HighButton.interactable = _isBool;
        FullScreenHandler.instance.LowButton.interactable = _isBool;
        FullScreenHandler.instance.HighButton.interactable = _isBool;
    }
    public void ChangeSelectAmttextColor(int index)
    {
        Color clr = amtBtnEnableclr;
        ButtonText[index].color = clr;
        FullScreenHandler.instance.ButtonText[index].color = clr;
    }
    public void ChangeDeselctAmtColot(int index)
    {
        ButtonText[index].color = Color.white;
        FullScreenHandler.instance.ButtonText[index].color = Color.white;
    }
    public void initialBtReset()
    {
        LowGlow.gameObject.SetActive(true);
        HighGlow.gameObject.SetActive(true);
        ColorBlock colorHigh = HighButton.colors;
        ColorBlock colorLow = LowButton.colors;
        ColorBlock colorLow1 = FullScreenHandler.instance.LowButton.colors;
        ColorBlock colorLow2 = FullScreenHandler.instance.HighButton.colors;
        colorHigh.disabledColor = Color.white;
        colorLow.disabledColor = Color.white;
        colorLow1.disabledColor = Color.white;
        colorLow2.disabledColor = Color.white;
        HighButton.colors = colorHigh;
        LowButton.colors = colorLow;
        FullScreenHandler.instance.LowButton.colors = colorLow1;
        FullScreenHandler.instance.HighButton.colors = colorLow2;
        button1_txt.color = Color.white;
        FullScreenHandler.instance.Button1_txt.color = Color.white;
        FullScreenHandler.instance.Button2_txt.color = Color.white;
        lowBg.color = Color.white;
        lowText_img.color = Color.white;
        lowArrowBg.color = Color.white;
        button2_txt.color = Color.white;
        FullScreenHandler.instance.Button1_txt.color = Color.white;
        FullScreenHandler.instance.Button2_txt.color = Color.white;
        highBg.color = Color.white;
        highText_img.color = Color.white;
        HighShine.gameObject.SetActive(true);
        LowShine.gameObject.SetActive(true);
        chanceGlow.gameObject.SetActive(true);
        payoutGlow.gameObject.SetActive(true);
        ValueSlider.interactable = true;
        FullvalueSlider.interactable = true;
    }
    public void UpdateStats(float value)
    {
        DebugHelper.Log("[SliderCheck]");
        GameManager.instance.ChanceNumber = CalculateChance(value);
        payoutval = Mathf.Min(
            970f,
            (100f / GameManager.instance.ChanceNumber) * 0.97f
        );

        PayOutValue = Mathf.Floor(payoutval * 100f) / 100f;
        WinAmount = GameManager.instance.BetAmtVal * PayOutValue;
        WinAmount = Mathf.Floor(WinAmount * 100f) / 100f;

        ApplySliderUI(
            GameManager.instance.ChanceNumber,
            PayOutValue,
            WinAmount
        );
        ButtonRangeUpdate();
    }

    bool isSyncing;
    void OnPortraitSliderChanged(float value)
    {
        if (isSyncing) return;
        isSyncing = true;

        FullvalueSlider.SetValueWithoutNotify(value);
        UpdateStats(value);

        isSyncing = false;
    }
    void OnFullscreenSliderChanged(float value)
    {
        if (isSyncing) return;
        isSyncing = true;

        ValueSlider.SetValueWithoutNotify(value);
        UpdateStats(value);

        isSyncing = false;
    }
    void ApplySliderUI(
        float chance,
        float payout,
        float winAmount
    )
    {
        // Chance
        chance_txt.text = $"{chance:0.00}%";
        fullchance_txt.text = $"{chance:0.00}%";

        // Payout
        payoutTEXT.text = "<size=30>x</size>" + payout;
        fullPayoutTxt.text = "<size=30>x</size>" + payout;

        // Potential Win
        PotentialWinTxt.text = $"{winAmount:F2} {GameManager.instance.CurrencyType}";
        FullpotentialWinTxt.text = $"{winAmount:F2} {GameManager.instance.CurrencyType}";
    }
    float CalculateChance(float sliderValue)
    {
        float chance = Mathf.Lerp(10f, 8818f, sliderValue) / 100f;
        return Mathf.Floor(chance * 100f) / 100f;
    }
    public void SyncBetAndWinUI()
    {
        // Bet Amount
        string betText =
            GameManager.instance.BetAmtVal.ToString("F2") +
            $" <size=30>{GameManager.instance.CurrencyType}";

        BetAmount_input.text = betText;
        FullScreenHandler.instance.BetAmount_input.text = betText;

        // Recalculate win using current payout
        WinAmount = GameManager.instance.BetAmtVal * PayOutValue;
        WinAmount = Mathf.Floor(WinAmount * 100f) / 100f;

        // Potential Win (SYNCED)
        PotentialWinTxt.text = $"{WinAmount:F2} {GameManager.instance.CurrencyType}";
        FullpotentialWinTxt.text = $"{WinAmount:F2} {GameManager.instance.CurrencyType}";

        // Plus / Minus state
        PlusMinusControl();
    }
    public void UpdateAmount()
    {
        SyncBetAndWinUI();
    }
}