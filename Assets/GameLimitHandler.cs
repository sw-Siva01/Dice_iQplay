using TMPro;
using UnityEngine;

public class GameLimitHandler : MonoBehaviour
{
    public static GameLimitHandler instance;
    public TMP_Text GameLimitMinBet;
    public TMP_Text GameLimitMaxBet;
    public TMP_Text MaxBetAmt;


    private void Awake()
    {
        instance=this;
    }
    public void SetGameLimitInfo(string min, string max,string maxBetAmt, string currency)
    {

        Debug.Log("123----------------->");
        Debug.Log($"Min{min} Max{max} Currency{currency}");
        GameLimitMinBet.text =$"{min} {currency}";
        GameLimitMaxBet.text = $"{max} {currency}";
        MaxBetAmt.text = $"{maxBetAmt} {currency}";
    }
}
