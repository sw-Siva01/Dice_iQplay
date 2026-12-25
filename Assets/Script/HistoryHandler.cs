using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HistoryHandler : MonoBehaviour
{
    public List<Sprite> BgSprite = new();
    public List<Color> HistoryColor = new();
    public TMP_Text FResultTxt;
    public TMP_Text OtherResultTxt;
    public TMP_Text payoutx_txt1;
    public TMP_Text payoutx_txt2;
    public GameObject HighLight;
    public Image HistoryBg;



 
    private void OnEnable()
    {
        HighLight.SetActive(false);
    }
    public Sprite ChangeHistoryBg(int i)
    {
        HistoryBg.sprite = BgSprite[i];
        return BgSprite[i];
    }

    public void setResult(string mainSliderVal, Color mycolor)
    {
        FResultTxt.text = mainSliderVal;
        FResultTxt.color = mycolor;
        OtherResultTxt.text = mainSliderVal;
        OtherResultTxt.color = mycolor;
        payoutx_txt2.fontSize = 45;

        setreserResult();
    }
    public void setreserResult()
    {
        FResultTxt.gameObject.SetActive(false);
        OtherResultTxt.gameObject.SetActive(true);
    }
    public void SHowFirstText()
    {
        FResultTxt.gameObject.SetActive(true);
        OtherResultTxt.gameObject.SetActive(false);
    }

    public void SetDefaultBg()
    {
        HistoryBg.sprite = BgSprite[0];
    }

    public void SetLatestBg()
    {
        HistoryBg.sprite = BgSprite[1];
    }

}

