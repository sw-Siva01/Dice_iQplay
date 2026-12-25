using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using IQPlay.GameClient;

public class KeyBoardHandler : MonoBehaviour
{
    public Button[] NumKeys;
    [SerializeField] Button decimalButton, submitButton, backSpaceButton, cancelButton;
    [SerializeField] TMP_InputField displayText;
    private string currentInput = "";
    private float minValue;
    private float maxValue;
    Action<float> OnSubmitAction, OnValurChangedAction;
    Action<float> OnCancelAction;
    [SerializeField] CanvasGroup canvasGroup;
    public RectTransform betInputTextRect;
    public static KeyBoardHandler instance;
    private void Awake()
    {
        instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
    }
    private void Start()
    {
        for (int i = 0; i < NumKeys.Length; i++)
        {
            int j = i;
            NumKeys[i].onClick.AddListener(() => OnNumberPressed(j));
        }
        submitButton.onClick.AddListener(() => OnSubmitInput());
        backSpaceButton.onClick.AddListener(() => OnBackSpacePressed());
        decimalButton.onClick.AddListener(() => OnDecimalValuePressed());
        cancelButton.onClick.AddListener(() => OnCancelInput());
    }
    public void OnNumberPressed(int number)
    {
        if (currentInput.Length >= 15)
            return;

        int decimalIndex = currentInput.IndexOf('.');
        if (decimalIndex != -1)
        {
            string decimalPart = currentInput.Substring(decimalIndex + 1);
            if (decimalPart.Length == 2)
                return;
        }
        BetInputController.Instance.BetAmtInput.text = string.Empty;
        currentInput += number;
        UpdateDisplay(false);
    }
    void OnDecimalValuePressed()
    {
        currentInput += ".";
        UpdateDisplay(false);
    }
    void UpdateDisplay(bool clampValue = true)
    {
        if (float.TryParse(currentInput, out float result))
        {
            if (clampValue)
            {
                result = Mathf.Clamp(result, SessionState.entryAmountDetails.minBetValue, SessionState.entryAmountDetails.maxBetValue);
                displayText.text = result.ToString();
            }
            else
            {
                displayText.text = currentInput;
            }
        }
        else
        {
            displayText.text = currentInput;
        }
        currentInput = displayText.text;
        decimalButton.interactable = !currentInput.Contains(".");
        GameHud.instance.BetAmount_input.gameObject.SetActive(false);
        FullScreenHandler.instance.BetAmount_input.gameObject.SetActive(false);
        if (currentInput.Length > 10)
        {
            betInputTextRect.localPosition = new Vector2(-((betInputTextRect.sizeDelta.x / 2)), 0);
        }
        else
        {
            betInputTextRect.localPosition = Vector3.zero;
        }
    }
    void OnBackSpacePressed()
    {
        if (currentInput.Length > 0)
        {
            currentInput = displayText.text.Substring(0, displayText.text.Length - 1);
            UpdateDisplay(false);
        }
        if (!currentInput.Contains("."))
        {
            decimalButton.interactable = true;
        }
    }
    public void OnClearButtonPressed()
    {
        currentInput = "";
        displayText.text = "0";

    }
    void OnSubmitInput()
    {
        currentInput = displayText.text;
        if (string.IsNullOrWhiteSpace(currentInput))
        {
            GameManager.instance.BetAmtVal = SessionState.entryAmountDetails.minBetValue;
            OnSubmitAction?.Invoke(float.Parse(GameManager.instance.BetAmtVal.ToString("0.00")));
        }
        else
        {
            if (displayText.text == ".")
            {
                currentInput = SessionState.entryAmountDetails.minBetValue.ToString();
                GameManager.instance.BetAmtVal = SessionState.entryAmountDetails.minBetValue;
            }
            else
            {
                currentInput = displayText.text;
            }
            float f;
            try
            {
                f = Mathf.Clamp(float.Parse(currentInput), SessionState.entryAmountDetails.minBetValue, SessionState.entryAmountDetails.maxBetValue);
                OnSubmitAction?.Invoke(f);
            }
            catch
            {
                DebugHelper.Log("Cant Convert Too lengthy");
                OnSubmitAction?.Invoke(100.00f);
                GameManager.instance.BetAmtVal = SessionState.entryAmountDetails.maxBetValue;
            }
        }
        GameHud.instance.PlusMinusControl();
        BetInputController.Instance.BetAmtInput.textViewport.gameObject.SetActive(false);
        GameHud.instance.BetAmount_input.text = GameManager.instance.BetAmtVal.ToString("F2") +" "+ $"<size=30>{GameManager.instance.CurrencyType}";
        FullScreenHandler.instance.BetAmount_input.text = GameManager.instance.BetAmtVal.ToString("F2") + " " + $"<size=30>{GameManager.instance.CurrencyType}";
        GameHud.instance.WinAmount = (float)(GameManager.instance.BetAmtVal * GameHud.instance.PayOutValue);
        double truncatedWinAmount = Math.Floor(GameHud.instance.WinAmount * 100) / 100;
        GameHud.instance.PotentialWinTxt.text = truncatedWinAmount.ToString("F2") + $" {GameManager.instance.CurrencyType}";
    }
    void OnCancelInput()
    {
        currentInput = displayText.text;
        if (string.IsNullOrWhiteSpace(currentInput))
        {
            DebugHelper.Log("IsEmptyInput " + BetInputController.Instance.IsEmptyInput);
            BetInputController.Instance.IsEmptyInput = true;
            GameManager.instance.BetAmtVal = SessionState.entryAmountDetails.minBetValue;

            OnCancelAction?.Invoke(float.Parse(GameManager.instance.BetAmtVal.ToString("0.00")));
        }
        else
        {
            if (displayText.text == ".")
            {
                currentInput = SessionState.entryAmountDetails.minBetValue.ToString();
                GameManager.instance.BetAmtVal = SessionState.entryAmountDetails.minBetValue;

            }
            else
            {
                currentInput = displayText.text;

            }
            float f;
            try
            {
                f = Mathf.Clamp(float.Parse(currentInput), SessionState.entryAmountDetails.minBetValue, SessionState.entryAmountDetails.maxBetValue);
                OnSubmitAction?.Invoke(f);

            }
            catch
            {
                DebugHelper.Log("Cant Convert Too lengthy");
                OnSubmitAction?.Invoke(100.00f);
                GameManager.instance.BetAmtVal = SessionState.entryAmountDetails.maxBetValue;
            }
        }
        GameHud.instance.PlusMinusControl();
        BetInputController.Instance.BetAmtInput.textViewport.gameObject.SetActive(false);
        
        GameHud.instance.BetAmount_input.text = GameManager.instance.BetAmtVal.ToString("F2") +" "+ $"<size=30>{GameManager.instance.CurrencyType}";
        FullScreenHandler.instance.BetAmount_input.text = GameManager.instance.BetAmtVal.ToString("F2") + " " + $"<size=30>{GameManager.instance.CurrencyType}";
        GameHud.instance.WinAmount = (float)(GameManager.instance.BetAmtVal * GameHud.instance.PayOutValue);

        double truncatedWinAmount = Math.Floor(GameHud.instance.WinAmount * 100) / 100;
        GameHud.instance.PotentialWinTxt.text = truncatedWinAmount.ToString("F2") + $"<size=25>{GameManager.instance.CurrencyType}";

    }

    public void ShowKeyBoard(float currentValue, Action<float> _onSubmitAction, Action<float> _onValueChanged, Action<float> _onCancelAction)
    {
        currentInput = string.Empty;
        UpdateDisplay();
        OnSubmitAction = _onSubmitAction;
        OnCancelAction = _onCancelAction;
        OnValurChangedAction = _onValueChanged;
    }
}
