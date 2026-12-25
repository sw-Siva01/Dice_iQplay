using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EXITLOADING : MonoBehaviour
{
    private void OnEnable()
    {
        InvokeRepeating(nameof(ExitToMain), 1, 5);
    }

    /*void ExitToMain()
      {
          APIController.CloseWindow();
      }*/

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] private static extern void NotifyGameExit();
#else
    private static void NotifyGameExit() => Debug.Log("[SettingsPanelHandler] NotifyGameExit (editor stub)");
#endif

    void ExitToMain()
    {
#if UNITY_WEBGL
        NotifyGameExit();
#endif
    }
}
