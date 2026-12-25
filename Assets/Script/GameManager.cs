using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using IQPlay.GameClient;
using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // 0 = Low, 1 = High (last choice, kept for the UI)
    [SerializeField] float hardcoreChoice;
    [SerializeField] Toggle hardcoreToggle;

    [Header("--Class References--")]
    public static GameManager instance;
    [SerializeField] GameHud gameHud;
    // Bet limits / quick-bet values now come from the server via SessionState (as in Dice).
    //EntryAmountDetails BetDetails => SessionState.entryAmountDetails;
    IQPlay.GameClient.EntryAmountDetails BetDetails => SessionState.entryAmountDetails;
    bool _uiInitialised;
    bool _holdBalanceUi;
    DiceRoundResultData _lastResult;

    [Header("--Data Types--")]
    public float ChanceNumber;
    public float MinValue = 0f;
    public float MaxValue = 1f;
    [SerializeField] float btnMaxValue;
    [SerializeField] float btnMinValue;
    public float BetAmtVal;
    [SerializeField] float randomValue;
    [SerializeField] float resultIndex;
    [SerializeField] bool isWinAPI = false;
    [SerializeField] bool winApi;
    [SerializeField] bool isHighSelected = false;
    [SerializeField] double playerBal;
    [SerializeField] int currentClickValue;
    bool Winner = false;
    public const double maxAmount = 10000;
    [SerializeField] bool balanceUpdate;

    public bool _isIngame = false;

    [Header("--Lists--")]
    [SerializeField] List<float> results = new();
    public List<HistoryHandler> ResultsList;
    public List<HistoryHandler> ResultsListFullScreen;
    public List<UnityEngine.UI.Button> AmountButton = new();
    [SerializeField] List<string> randomMainsliderValue = new List<string>();

    [Header("--History--")]
    [SerializeField] Transform resultHistory;
    [SerializeField] Transform fullScreenResultHistory;
    [SerializeField] private TMP_Text betHistoryCurrency;

    [Header("--API--")]
    [SerializeField] string playerName;
    [SerializeField] string playerID;
    public string CurrencyType;

    [Header("--Color--")]
    private Color colorBlue, colorYellow, colorGreen;
    Color myColor;

    private void Awake()
    {
        instance = this;
        isWinAPI = false;
        winApi = false;
        gameHud.LoadingScreen.SetActive(true);
    }
    private void Start()
    {
        SessionEvents.OnUserDetailsUpdate += UpdateUserDetails;
        SessionEvents.OnSwitchingTab += OnSwitchTab;

        var mgr = DiceColyseusManager.Instance;
        mgr.OnPlayerStateReceived += OnPlayerStateReceived;
        mgr.OnRoundResult += OnServerRoundResult;
        mgr.OnErrorReceived += OnServerError;

        gameHud.MinusBtn.interactable = false;
        FullScreenHandler.instance.MinusBtn.interactable = false;
        BetAmtVal = BetDetails.minBetValue;
        gameHud.ShortCutBtns[0].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[0]));
        gameHud.ShortCutBtns[1].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[1]));
        gameHud.ShortCutBtns[2].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[2]));
        gameHud.ShortCutBtns[3].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[3]));
        FullScreenHandler.instance.ShortCutBtns[0].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[0]));
        FullScreenHandler.instance.ShortCutBtns[1].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[1]));
        FullScreenHandler.instance.ShortCutBtns[2].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[2]));
        FullScreenHandler.instance.ShortCutBtns[3].onClick.AddListener(() => UpdateBtnFun((int)BetDetails.betValues[3]));
        gameHud.BetAmount_input.text = BetDetails.minBetValue.ToString();
        FullScreenHandler.instance.BetAmount_input.text = BetDetails.minBetValue.ToString();
        gameHud.SliderHideImg.gameObject.SetActive(false);
        AudioController.instance.toggleSound.mute = true;
    }
    // DiceColyseusManager is DontDestroyOnLoad, so we MUST unsubscribe.
    private void OnDestroy()
    {
        SessionEvents.OnUserDetailsUpdate -= UpdateUserDetails;
        SessionEvents.OnSwitchingTab -= OnSwitchTab;

        var mgr = DiceColyseusManager.Instance;
        if (mgr == null) return;
        mgr.OnPlayerStateReceived -= OnPlayerStateReceived;
        mgr.OnRoundResult -= OnServerRoundResult;
        mgr.OnErrorReceived -= OnServerError;
    }
    // Same role as GameController.OnSwitchTab in Dice: mute when hidden / offline.
    private void OnSwitchTab(bool isFocus)
    {
        AudioListener.volume = (isFocus && SessionState.isOnline && SessionState.isInFocus) ? 1 : 0;
    }
    public bool IsDragging = false;
    public void OnDragSlider(bool isDrag)
    {
        IsDragging = isDrag;
    }

    public void ChanceSound()
    {
        if (!AudioController.instance.autoSliderSound.isPlaying)
        {
            AudioController.instance.PlayAutoSlidingSound();
        }
    }
    /// <summary>
    /// SessionEvents.OnUserDetailsUpdate fires on EVERY server player_state
    /// (see BaseColyseusManager.HandlePlayerStateCommon), so the one-time UI
    /// init is guarded and later calls only refresh the balance.
    /// </summary>
    public void UpdateUserDetails()
    {
        var mgr = DiceColyseusManager.Instance;
        playerBal = mgr.Balance;
        CurrencyType = mgr.Currency;

        if (_uiInitialised)
        {
            //UpdateBalanceUI();
            if (!_holdBalanceUi) UpdateBalanceUI();
            return;
        }
        _uiInitialised = true;

        gameHud.LoadingScreen.SetActive(false);
        // B2B sessions are real-money; the non-B2B dev/demo session shows the demo tag.
        gameHud.DemoTxt.gameObject.SetActive(!GameConfig.IsB2BMode);
        playerName = SessionState.name;
        playerID = SessionState.Id;
        gameHud.StartButton.interactable = true;
        AudioController.instance.setToggle(SessionState.sound, SessionState.music);
        var d = BetDetails;
        for (int i = 0; i < gameHud.ButtonText.Count && i < d.betValues.Count; i++)
            gameHud.ButtonText[i].text = d.betValues[i].ToString();
        for (int i = 0; i < FullScreenHandler.instance.ButtonText.Count && i < d.betValues.Count; i++)
            FullScreenHandler.instance.ButtonText[i].text = d.betValues[i].ToString();
        betHistoryCurrency.text = "Bet " + CurrencyType;
        gameHud.LowBtnShine.gameObject.SetActive(true);
        gameHud.HighBtnShine.gameObject.SetActive(true);
        FullScreenHandler.instance.LowBtnShine.gameObject.SetActive(true);
        FullScreenHandler.instance.HighBtnShine.gameObject.SetActive(true);
        BetAmtVal = d.minBetValue;
        currentClickValue = d.minBetValue;
        gameHud.BetAmount_input.text = BetAmtVal.ToString("F2") + " " + $"<size=30>{CurrencyType}";
        FullScreenHandler.instance.BetAmount_input.text = BetAmtVal.ToString("F2") + " " + $"<size=30>{CurrencyType}";
        GameHud.instance.UpdateStats(GameHud.instance.ValueSlider.value);
        gameHud.UpdateStats(GameHud.instance.FullvalueSlider.value);
        AudioController.instance.PlayBgmSound();
        UpdateBalanceUI();
        StartCoroutine(CallWithDelay());
    }
    private void UpdateBalanceUI()
    {
        gameHud.PlayerBalance.text = playerBal.ToString("F2") + " " + $"<size=25>{CurrencyType}";
        double truncatedWinAmount = Math.Floor(GameHud.instance.WinAmount * 100) / 100;
        GameHud.instance.PotentialWinTxt.text = truncatedWinAmount.ToString("F2") + $" {CurrencyType}";
    }
    IEnumerator CallWithDelay()
    {
        int MaxBetAmount = BetDetails.maxBetValue;
        yield return new WaitForSeconds(0.1f);
        GameLimitHandler.instance.SetGameLimitInfo(min: BetDetails.minBetValue.ToString("N2", new CultureInfo("en-IN")), max: BetDetails.maxBetValue.ToString("N2", new CultureInfo("en-IN")), maxBetAmt: (MaxBetAmount * 970f).ToString("N2", new CultureInfo("en-IN")), currency: CurrencyType);
    }
    /// <summary>
    /// Plays the roll animation. randomValue (0..1) must already hold the
    /// SERVER roll / 100 - the client never decides the result.
    /// </summary>
    public async void GameProcess(float SliderValue)
    {
        if (SliderValue == 0)
        {
            GameHud.instance.LowGlow.DOFade(1f, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
            {
                GameHud.instance.LowGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
            });
        }
        else
        {
            gameHud.HighGlow.DOFade(1f, 1f).SetEase(Ease.Linear).OnComplete(() =>
            {
                GameHud.instance.HighGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
            });
        }
        StartButtonFunctionality(SliderValue);
        isWinAPI = false;
        isHighSelected = SliderValue != 0;

        ResultCalculationBtn2(SliderValue);
        gameHud.Main_Slider.value = randomValue;
        float oldValue = 50;
        try
        {
            oldValue = float.Parse(gameHud.MainSlider_value.text);
        }
        catch
        {
            oldValue = 50;
        }
        Circularslider.instance.RandomizeValue(oldValue);
        Circularslider.instance.AssignSliderValue(randomValue);
        gameHud.MainSliderShine.SetActive(false);
        NetworkHandler.instance.StartIdleSession(_check: false);
        StartCoroutine(TimeDely());
        UpdateResultHistory(0);
    }
    public void plusminusbtnhandle()
    {
        gameHud.MinusBtn.interactable = false;
        FullScreenHandler.instance.MinusBtn.interactable = false;
        gameHud.PlusBtn.interactable = false;
        FullScreenHandler.instance.PlusBtn.interactable = false;
    }
    public async void SetRandomSliderValue(float SliderValue)
    {
        if (_isIngame || DiceColyseusManager.Instance.RoundInFlight) return;   // ignore double taps

        hardcoreChoice = SliderValue;
        if (SliderValue == 0)
            gameHud.LowClickAnimation();
        else
            gameHud.HighClickAnimation();

        gameHud.MinusBtn.interactable = false;
        FullScreenHandler.instance.MinusBtn.interactable = false;
        gameHud.PlusBtn.interactable = false;
        FullScreenHandler.instance.PlusBtn.interactable = false;
        gameHud.EnableBtns(false);

        if (BetAmtVal > (float)playerBal)
        {
            ShowInsufficientBalance();
            return;
        }

        // Replaces APIController.CheckInternetandProcess (same check Dice uses).
        if (!SessionState.isOnline)
        {
            Debug.Log("Offline: bet not started");
            gameHud.EnableBtns(true);
            gameHud.LHBtnControl(true);
            return;
        }

        _isIngame = true;
        gameHud.PlusMinusControl();
        gameHud.LowButton.interactable = false;
        FullScreenHandler.instance.LowButton.interactable = false;
        gameHud.HighButton.interactable = false;
        FullScreenHandler.instance.HighButton.interactable = false;
        BetInputController.Instance.BetAmtInput.gameObject.SetActive(false);
        BetAmtVal = float.Parse(BetAmtVal.ToString("N2"));
        AudioController.instance.PlayButtonSound();

        // Server validates, debits, rolls and settles. We only get the answer
        // back via OnServerRoundResult.
        NetworkHandler.instance.StartIdleSession(_check: false);

        //DiceColyseusManager.Instance.SendBet(BetAmtVal, ChanceNumber, SliderValue == 1);
        /*bool hardcore = hardcoreToggle != null && hardcoreToggle.isOn;
        DiceColyseusManager.Instance.SendBet(BetAmtVal, ChanceNumber, SliderValue == 1, hardcore);*/

        DiceColyseusManager.Instance.SendBet(BetAmtVal, ChanceNumber, SliderValue == 1);
    }
    private void ShowInsufficientBalance()
    {
        if (!GameConfig.IsB2BMode)
        {
            gameHud.InsufficientPopupDemo.SetActive(true);
        }
        else if (!gameHud.InsufficientPopup.activeInHierarchy)
        {
            gameHud.InsufficientPopup.SetActive(true);
        }
        gameHud.CloseBtnFn(playerBal >= BetDetails.minBetValue);
        gameHud.EnableBtns(true);
        gameHud.LHBtnControl(true);
    }

    // ---- Colyseus callbacks -------------------------------------------------
    private void OnPlayerStateReceived(PlayerStateData data)
    {
        playerBal = data.balance;
        // Keep the balance label frozen while the roll animation is playing so the
        // result is not spoiled; it is refreshed in ShowRoundOutcome.
        if (!_holdBalanceUi) UpdateBalanceUI();
        if (gameHud.InsufficientPopup.activeInHierarchy || gameHud.InsufficientPopupDemo.activeInHierarchy)
            InitUserDeposit();
    }

    private void OnServerRoundResult(DiceRoundResultData r)
    {
        _lastResult = r;
        _holdBalanceUi = true;      // freeze the balance label until the roll animation ends
        playerBal = r.balance;
        randomValue = Mathf.Clamp01(r.roll / 100f);
        // Server's chance is authoritative for the win check shown in TimeDelay.
        GameProcess(r.isHigh ? 1f : 0f);
    }

    private void OnServerError(ErrorData e)
    {
        switch (e.code)
        {
            case "INSUFFICIENT_BALANCE":
                ResetAfterRejectedBet();
                ShowInsufficientBalance();
                return;
            case "ROUND_IN_PROGRESS":
                return;     // a round_result is on its way
        }
        // INVALID_*, WALLET_ERROR, CONNECTION_LOST, NOT_CONNECTED ...
        ResetAfterRejectedBet();
    }

    private void ResetAfterRejectedBet()
    {
        _holdBalanceUi = false;
        _isIngame = false;
        UpdateBalanceUI();
        BetInputController.Instance.BetAmtInput.gameObject.SetActive(true);
        gameHud.enableinputfieldhandler(true);
        gameHud.EnableBtns(true);
        gameHud.LHBtnControl(true);
        gameHud.PlusMinusControl();
    }
    IEnumerator TimeDely()
    {
        yield return new WaitForSeconds(2.05f);
        float slider_value = gameHud.Main_Slider.value * 100;
        gameHud.MainSlider_value.text = slider_value.ToString("F2");
        randomMainsliderValue.Add(gameHud.MainSlider_value.text);
        yield return new WaitForSeconds(0.01f);
        AudioController.instance.endScrollerSound();
        yield return slider_value;
    }
    public void ResultCalculationBtn2(float index)
    {
        resultIndex = index;
        gameHud.LowShine.gameObject.SetActive(false);
        gameHud.HighShine.gameObject.SetActive(false);
        HighButtonTimeDelay();
    }
    /// <summary>
    /// Function called in Plus Minus Buttons
    /// </summary>
    /// <param name="boolvalue"></param>
    public void PlusBtnFunc(bool boolvalue)
    {
        gameHud.HandGesture.SetActive(false);
        gameHud.PlusMinusControl();
        gameHud.initialBtReset();
        AudioController.instance.PlayButtonSound();
        string val = BetAmtVal.ToString("N2");
        BetAmtVal = float.Parse(val);
        GameHud.instance.PlusMinusControl();
        if (boolvalue)
        {
            BetAmtVal += SessionState.entryAmountDetails.incrementValue;
            gameHud.betAmountGlow();
        }
        else
        {
            BetAmtVal -= SessionState.entryAmountDetails.decrementValue;
            gameHud.betAmountGlow();
        }
        BetAmtVal = Mathf.Clamp(BetAmtVal, SessionState.entryAmountDetails.minBetValue, SessionState.entryAmountDetails.maxBetValue);
        gameHud.PlusMinusControl();
        if (BetAmtVal == SessionState.entryAmountDetails.maxBetValue)
        {
            gameHud.limitpopupControl();
            gameHud.limitpopupControlfullscreen();
        }
        gameHud.BetAmount_input.text = BetAmtVal.ToString("F2") + " " + $"<size=30>{CurrencyType}";
        FullScreenHandler.instance.BetAmount_input.text = BetAmtVal.ToString("F2") + " " + $"<size=30>{CurrencyType}";
        GameHud.instance.SyncBetAndWinUI();
    }
    /// <summary>
    /// ShortCut Bet button Function
    /// </summary>
    /// <param name="value"></param>
    public void UpdateBtnFun(int value)
    {
        gameHud.initialBtReset();
        gameHud.HandGesture.SetActive(false);
        AudioController.instance.PlayButtonSound();
        gameHud.betAmountGlow();
        if (BetAmtVal < SessionState.entryAmountDetails.maxBetValue && currentClickValue == value)
        {
            BetAmtVal += currentClickValue;
        }
        else if (currentClickValue != value)
        {
            currentClickValue = value;
            BetAmtVal = currentClickValue;
        }
        gameHud.SetActiveBtnImg(value);
        BetAmtVal = Mathf.Clamp(BetAmtVal, SessionState.entryAmountDetails.minBetValue, SessionState.entryAmountDetails.maxBetValue);
        if (BetAmtVal >= SessionState.entryAmountDetails.maxBetValue)
        {
            gameHud.limitpopupControl();
            gameHud.limitpopupControlfullscreen();
        }
        gameHud.BetAmount_input.text = BetAmtVal.ToString("F2") + " " + $"<size=30> {CurrencyType}";
        FullScreenHandler.instance.BetAmount_input.text = BetAmtVal.ToString("F2") + " " + $"<size=40> {CurrencyType}";
        GameHud.instance.SyncBetAndWinUI();
        gameHud.PlusMinusControl();
    }
    private void UpdatePotentialWinUI()
    {
        gameHud.WinAmount = BetAmtVal * gameHud.PayOutValue;
        double truncatedWinAmount = Math.Floor(gameHud.WinAmount * 100) / 100;
        string winText = truncatedWinAmount.ToString("F2") + $" {CurrencyType}";
        // Normal UI
        gameHud.PotentialWinTxt.text = winText;
        // Fullscreen UI
        FullScreenHandler.instance.FullScreenpotentialWinTxt.text = winText;
    }
    public void UpdateResultHistory(float result)
    {
        if (results.Count >= 10)
        {
            results.RemoveAt(0);
        }
        results.Add(result);
    }
    public async void StartButtonFunctionality(float SliderVal)
    {
        // Pure UI: the stake was already debited by the server.
        gameHud.WinAmount = (BetAmtVal * gameHud.PayOutValue);
        double truncatedWinAmount = Math.Floor(gameHud.WinAmount * 100) / 100;
        GameHud.instance.PotentialWinTxt.text = truncatedWinAmount.ToString("F2") + $" {CurrencyType}";
        isHighSelected = false;
        gameHud.walletGlow();
        gameHud.StartButtonShine.SetActive(false);
        gameHud.StartButtonGlow.DOFade(1f, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            gameHud.StartButtonGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
        });
        gameHud.enableinputfieldhandler(false);
        gameHud.EnableBtns(false);
    }
    IEnumerator ShowPopLowBtn()
    {
        yield return new WaitForSeconds(1f);
        gameHud.MainSliderShine.SetActive(true);
        gameHud.LowHighInteractable(true, resultIndex);
    }
    void EnableResultPanel()
    {
        Invoke(nameof(PopUpHandler1), 1f);
    }
    public void PopUpHandler1()
    {
        ShowWinnerPanel(Winner);
    }
    void ShowWinnerPanel(bool isWin)
    {
        ShowRoundOutcome(isWin);
    }
    /// <summary>Replaces WinningBetAPICall: shows the popup from the server result.</summary>
    void ShowRoundOutcome(bool isWin)
    {
        //_holdBalanceUi = false;
        //UpdateBalanceUI();
        if (isWin && _lastResult != null)
        {
            gameHud.WinPopUpPanel.SetActive(true);
            gameHud.Winbg.gameObject.SetActive(true);
            gameHud.WinAnimation();
            AudioController.instance.WinningSound();
            double truncatedWinAmount = Math.Floor(_lastResult.payout * 100) / 100;
            gameHud.WinAMountPopUp.text = truncatedWinAmount.ToString("F2") + $" <size=55> {CurrencyType}";
            gameHud.MutiplayerforPopup.text = _lastResult.multiplier.ToString("F2") + "x";
        }
        else
        {
            balanceUpdate = true;
            AudioController.instance.LoosingSound();
        }
        CancelInvoke(nameof(HideWinnerPanel));
        Invoke(nameof(HideWinnerPanel), 2f);
        StartCoroutine(ShowPopLowBtn());
    }
    void HideWinnerPanel()
    {
        // Show the winnings only after the win popup has been seen.
        _holdBalanceUi = false;
        UpdateBalanceUI();

        if (gameHud.WinPopUpPanel.activeInHierarchy)
        {
            gameHud.WinPopUpPanel.SetActive(false);
            gameHud.Winbg.gameObject.SetActive(false);
        }
        else if (gameHud.LossPopUpPanel.activeInHierarchy)
        {
            gameHud.LossPopUpPanel.SetActive(false);
        }
        gameHud.EnableBtns(true);
        gameHud.LHBtnControl(true);
        gameHud.PlusMinusControl();
        gameHud.enableinputfieldhandler(true);
        _isIngame = false;
        BetInputController.Instance.BetAmtInput.gameObject.SetActive(true);
        NetworkHandler.instance.StartIdleSession();
    }
    IEnumerator delayLHBtnEnable()
    {
        yield return new WaitForSeconds(2.5f);
        gameHud.LowHighInteractable(true, resultIndex);
    }
    IEnumerator GetPooledObjects()
    {
        yield return new WaitForSeconds(1f);
        foreach (HistoryHandler prefab in ResultsList)
        {
            prefab.setreserResult();
        }
        foreach (HistoryHandler prefab1 in ResultsListFullScreen)
        {
            prefab1.setreserResult();
        }
        GameObject obj = ObjectPool.instance.GetPooledObjects();
        obj.gameObject.SetActive(true);
        GameObject objFullScreen = ObjectPool.instance.FullScreenGetPooledObjects();
        objFullScreen.gameObject.SetActive(true);
        foreach (HistoryHandler h in ResultsListFullScreen)
        {
            h.SetDefaultBg();
        }
    abcd:
        if (ResultsList.Count < 20)
        {
            ResultsList.Add(obj.GetComponent<HistoryHandler>());
            ResultsListFullScreen.Add(objFullScreen.GetComponent<HistoryHandler>());
        }
        else
        {
            ResultsListFullScreen[0].gameObject.SetActive(false);
            ResultsListFullScreen[0].transform.SetParent(ObjectPool.instance.FullScreenParent.transform);
            ResultsListFullScreen.Remove(ResultsListFullScreen[0]);

            ResultsList[0].gameObject.SetActive(false);
            ResultsList[0].transform.SetParent(ObjectPool.instance.Parent.transform);
            ResultsList.Remove(ResultsList[0]);
            goto abcd;
        }
        string result = (gameHud.Main_Slider.value * 100).ToString("F2");

        obj.GetComponent<HistoryHandler>().payoutx_txt1.color = myColor;
        obj.GetComponent<HistoryHandler>().setResult(result, myColor);
        obj.GetComponent<HistoryHandler>().SHowFirstText();

        objFullScreen.GetComponent<HistoryHandler>().payoutx_txt1.color = myColor;
        objFullScreen.GetComponent<HistoryHandler>().setResult(result, myColor);
        objFullScreen.GetComponent<HistoryHandler>().SHowFirstText();
        objFullScreen.GetComponent<HistoryHandler>().SetLatestBg();
        gameHud.ResultGlow.DOFade(0.3f, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
        {
            gameHud.ResultGlow.DOFade(0f, 0.5f).SetEase(Ease.Linear);
        });
        obj.transform.SetParent(resultHistory);
        objFullScreen.transform.SetParent(fullScreenResultHistory, false);
        objFullScreen.transform.SetSiblingIndex(0);
    }
    void HighButtonTimeDelay()
    {
        gameHud.LowHighInteractable(false, resultIndex);
        CancelInvoke(nameof(TimeDelay));
        Invoke(nameof(TimeDelay), 2f);
    }
    async void TimeDelay()
    {
        // Result comes from the server; the client no longer re-derives it.
        Winner = _lastResult != null && _lastResult.outcome == "won";
        if (Winner)
            myColor = gameHud.HistoryColor[resultIndex == 1 ? 1 : 0];
        else
        {
            isHighSelected = false;
            myColor = gameHud.HistoryColor[3];
        }
        EnableResultPanel();
        StartCoroutine(GetPooledObjects());
    }
    public void HandleInitBetFailure()
    {
        gameHud.LowHighInteractable(true, resultIndex);
        gameHud.EnableBtns(true);
    }
    public void InitUserDeposit()
    {
        if (gameHud.InsufficientPopup.activeInHierarchy || gameHud.InsufficientPopupDemo.activeInHierarchy)
        {
            gameHud.InsufficientPopup.SetActive(false);
            gameHud.InsufficientPopupDemo.SetActive(false);
            gameHud.PlusMinusControl();
        }
    }

    public void OnCLickExitToLobby()
    {
#if UNITY_WEBGL
        if (SessionState.isOnline)
            GameHud.instance.RedirectingPanel.SetActive(true);
        else
            DebugHelper.Log("onexit failure");
#endif
    }
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] private static extern void NotifyTopupRequest();
#else
    private static void NotifyTopupRequest() => Debug.Log("[Dice_SettingsPanelHandler] NotifyTopupRequest (editor stub)");
#endif
    public void OnCLickShowDeposit()
    {
        if (!SessionState.isOnline) return;

        AudioController.instance.PlayButtonSound();
#if UNITY_WEBGL
        if (GameConfig.IsB2BMode)
            NotifyTopupRequest();
#endif
        UIController_Dice.UIInstance.settingsPanel.HideSettings();
    }
    public void OnClickHowToPlay()
    {
        gameHud.ScrollView.verticalNormalizedPosition = 1;
        if (!gameHud.HowToPlay.activeInHierarchy)
            gameHud.HowToPlay.SetActive(true);
        else
            gameHud.HowToPlay.SetActive(false);
        UIController_Dice.UIInstance.settingsPanel.HideSettings();
    }
    public void OnClickShowProvablyFairPanel()
    {
        if (!gameHud.ProvablyFairPanel.activeInHierarchy)
            gameHud.ProvablyFairPanel.SetActive(true);
        else
            gameHud.ProvablyFairPanel.SetActive(false);
        UIController_Dice.UIInstance.settingsPanel.HideSettings();
    }
    public void OnClickShowBetHistoryPanel()
    {
        if (!gameHud.BetHistoryPanel.activeInHierarchy)
            BetHistoryHandler.Instance.ShowBetHistory();
        else
            BetHistoryHandler.Instance.HideBetHistory();
        UIController_Dice.UIInstance.settingsPanel.HideSettings();
    }
}