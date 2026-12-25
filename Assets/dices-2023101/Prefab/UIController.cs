using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    #region _variable
  //  public SettingsHandler settingsManager;
    public AlertPanelHandler alertWindow;
    public ConfirmationPanelHandler confirmationPopUpHandler;
    public List<UIHandler> openedPages;
    public static UIController instance;
    #endregion
    private void Awake()
    {
        instance = this;
      //  Application.targetFrameRate = 120;
    }
  
#region Adding & Removing CurrentPages
    /// <summary>
    /// Add the current page to the list of opened pages to handle back button
    /// </summary>
    /// <param name="handler"></param>

    public void AddToOpenPages(UIHandler handler)
    {
        //  by saravanan
        if (openedPages.Contains(handler))
        {
            openedPages.Remove(handler);
        }
        //if (openedPages.Count > 1 && openedPages[openedPages.Count - 1] == GameController.Instance.alertWindow)
        //{
        //   // openedPages.Remove(GameController.Instance.alertWindow);
        //    openedPages.Add(handler);
        //    //openedPages.Add(GameController.Instance.alertWindow);
        //}
        //else
        openedPages.Add(handler);
    }

    /// <summary>
    /// Removes the current page from the list of opened pages to handle back button
    /// </summary>
    /// <param name="handler"></param>

    public void RemoveFromOpenPages(UIHandler handler)
    {
        if (openedPages.Contains(handler))
            openedPages.Remove(handler);
    }
#endregion


    public void HideLastActivePage()
    {
        openedPages[openedPages.Count - 1].HideMe();
    }

    public void OnBackLastActivePage()
    {
        openedPages[openedPages.Count - 1].OnBack();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && openedPages.Count > 0 && openedPages.Count != 0 /*&& !loading.gameObject.activeSelf && !reconnectionPanel.gameObject.activeSelf*/)
            openedPages[openedPages.Count - 1].OnBack();

    }

  
}

//[System.Serializable]
//public class GradientColors
//{
//    public Color Color1;
//    public Color Color2;
//}