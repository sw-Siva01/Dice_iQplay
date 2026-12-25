using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HowToPlayUiHandler : UIHandler
{
    public ScrollRect scrollView;
    public override void HideMe()
    {
        base.HideMe();
        scrollView.verticalNormalizedPosition = 1;
    }    

    public override void ShowMe()
    {
        scrollView.verticalNormalizedPosition = 1;
        base.ShowMe();
    } 

    public override void OnBack()
    {
        //base.OnBack();
    }

}
