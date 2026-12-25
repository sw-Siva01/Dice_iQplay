using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using IQPlay.GameClient;
using UnityEngine.Windows;
using static System.Net.Mime.MediaTypeNames;
using Debug = UnityEngine.Debug;
using Input = UnityEngine.Input;

public class BetInputController : MonoBehaviour
{
    public KeyBoardHandler _KeyBoardHandler;
    public TMP_InputField BetAmtInput;
    public Button Done;
    int clickCount = 0;
    public RectTransform BetPanel;
    public static BetInputController Instance;
    public bool IsEmptyInput = false;
    private void Awake()
    {
        Instance = this;
        BetAmtInput.onSelect.AddListener(delegate { OnEditInput(); });
        BetAmtInput.onValueChanged.AddListener(delegate { OnValueChangeInput(); });
        BetAmtInput.onEndEdit.AddListener(delegate { OnEndEditBetInputFld(); });
    }
    public void OnEditInput()
    {
        Debug.Log("OnEditInput()");
        BetAmtInput.text = string.Empty;
        EnableInput(true);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || (Input.GetKeyDown(KeyCode.KeypadEnter)))
        {
            {
                OnEndEditBetInputFld();
                GameHud.instance.BetAmount_input.gameObject.SetActive(true);
                FullScreenHandler.instance.BetAmount_input.gameObject.SetActive(true);
                BetAmtInput.textViewport.gameObject.SetActive(false);
            }
        }
    }
    public void OnEndEditBetInputFld()
    {
        try
        {
            float value = string.IsNullOrWhiteSpace(BetAmtInput.text) ? SessionState.entryAmountDetails.minBetValue : float.Parse(BetAmtInput.text);
            value = Mathf.Clamp(value, SessionState.entryAmountDetails.minBetValue, SessionState.entryAmountDetails.maxBetValue);
            UpdateBetAmount(value);
            BetAmtInput.textComponent.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            BetAmtInput.transform.GetChild(0).GetChild(0).GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            if (BetAmtInput.interactable)
                BetAmtInput.interactable = false;
            BetAmtInput.interactable = true;
            if (value >= SessionState.entryAmountDetails.maxBetValue)
            {
                GameHud.instance.limitpopupControl();
                GameHud.instance.limitpopupControlfullscreen();
            }

            EnableInput(false);
        }
        catch (FormatException e)
        {
            DebugHelper.Log(e + " Error in conversion");
        }
    }
    string pattern = @"^\d*(\.\d{0,2})?$";
    public void OnValueChangeInput()
    {
        if (Regex.IsMatch(BetAmtInput.text, pattern))
        {
            BetAmtInput.text = BetAmtInput.text;
        }
        else
        {
            BetAmtInput.text = BetAmtInput.text.Substring(0, BetAmtInput.text.Length - 1);
        }
        if (BetAmtInput.text.Contains(SessionState.entryAmountDetails.currency_type))
            BetAmtInput.text = GameManager.instance.BetAmtVal.ToString("F2");
    }
    public void UpdateBetAmount(double value)
    {
        Debug.Log("The input field bet amount check" + value);
        GameManager.instance.BetAmtVal = (float)value;
        Debug.Log("The input field bet amount check-1" + value);
        GameHud.instance.BetAmount_input.text = GameManager.instance.BetAmtVal.ToString("F2") + " " + $"<size=30>{GameManager.instance.CurrencyType}";
        FullScreenHandler.instance.BetAmount_input.text = GameManager.instance.BetAmtVal.ToString("F2") + " " + $"<size=30>{GameManager.instance.CurrencyType}";
        GameHud.instance.WinAmount = (GameManager.instance.BetAmtVal * GameHud.instance.PayOutValue);
        double truncatedWinAmount = Math.Floor(GameHud.instance.WinAmount * 100) / 100;
        GameHud.instance.PotentialWinTxt.text = truncatedWinAmount.ToString("F2") + $" {GameManager.instance.CurrencyType}";
        GameHud.instance.FullpotentialWinTxt.text = truncatedWinAmount.ToString("F2") + $" {GameManager.instance.CurrencyType}";
        GameHud.instance.BetAmount_input.text = $"{value:F2} " + $"<size=30>{SessionState.entryAmountDetails.currency_type}</size>";
        FullScreenHandler.instance.BetAmount_input.text = $"{value:F2} " + $"<size=30>{SessionState.entryAmountDetails.currency_type}</size>";
        FullScreenHandler.instance.BetAmount_input.text = $"{value:F2} " + $"<size=30>{SessionState.entryAmountDetails.currency_type}</size>";
        GameHud.instance.PlusMinusControl();
    }
    public void EnableInput(bool isOn)
    {
        GameHud.instance.BetAmount_input.gameObject.SetActive(!isOn);
        FullScreenHandler.instance.BetAmount_input.gameObject.SetActive(!isOn);
        BetAmtInput.textViewport.gameObject.SetActive(isOn);
        Done.gameObject.SetActive(isOn);
    }
}
