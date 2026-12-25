using System;
using System.Collections;
using UnityEngine;
using IQPlay.GameClient;

public class NetworkHandler : MonoBehaviour
{
    public GameObject ConnectionPanel;
    public GameObject ServerPopPanel;
    public static NetworkHandler instance;

    public GameObject waitingForResponse;

    public GameObject SessionPopup;

    private void Start()
    {
        instance = this;
        SessionEvents.OnInternetStatusChange += GetNetworkStatus;
        SetDelay(180);
        StartIdleSession();
    }


    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Mouse0) && !GameManager.instance._isIngame) || (GameHud.instance.HowToPlay.gameObject.activeSelf && Input.mouseScrollDelta.y != 0))
        {
            
            if (GameManager.instance.IsDragging)
            {
                StopIdleSession();
            }
            else
            {
                StartIdleSession();
            }
        }
    }

    public void GetNetworkStatus(IQPlay.GameClient.NetworkStatus data)
    {
        DebugHelper.Log($"NetworkStatus ==> {data.ToString()}");
        if (data != IQPlay.GameClient.NetworkStatus.Active)
        {
            if (data == IQPlay.GameClient.NetworkStatus.NetworkIssue)
            {
                ConnectionPanel.SetActive(true);
                waitingForResponse.gameObject.SetActive(false);
            }
            else if (!ConnectionPanel.activeSelf && data == IQPlay.GameClient.NetworkStatus.ServerIssue)
            {
                CancelInvoke(nameof(CheckToEnable));
                Invoke(nameof(CheckToEnable), 3);
                waitingForResponse.gameObject.SetActive(false);
            }
            else if (data == IQPlay.GameClient.NetworkStatus.WaitingforResponse)
            {
                if (!waitingForResponse.activeSelf)
                    ShowWaitingForResponse();
            }
        }
        else
        {
            HideWaitingForResponse();
            CancelInvoke(nameof(CheckToEnable));
            ConnectionPanel.SetActive(false);
            ServerPopPanel.SetActive(false);
        }

        //AudioListener.volume = (data == NetworkStatus.Active && !ConnectionPanel.gameObject.activeSelf && APIController.instance.isOnline && APIController.instance.isInFocus) ? 1 : 0;
        AudioListener.volume = (data == IQPlay.GameClient.NetworkStatus.Active && !ConnectionPanel.gameObject.activeSelf && SessionState.isOnline && SessionState.isInFocus) ? 1 : 0;

    }
    private void CheckToEnable()
    {
        if (!ConnectionPanel.activeSelf)
        {
            ServerPopPanel.SetActive(true);
        }
    }

    public void ShowWaitingForResponse()
    {
        waitingForResponse.gameObject.SetActive(true);
        ConnectionPanel.SetActive(false);
    }
    public void HideWaitingForResponse()
    {
        waitingForResponse.gameObject.SetActive(false);
        ConnectionPanel.SetActive(false);
    }









    private DateTime _LastActiveTime;
    [SerializeField] private double _SessionDelay;


    
    private IEnumerator ValidateIdle()
    {
        while ((DateTime.Now - _LastActiveTime).TotalSeconds <= _SessionDelay)
        {
            yield return new WaitForSeconds(1f);
            DebugHelper.Log($"ValidateIdle : {(int)((DateTime.Now - _LastActiveTime).TotalSeconds)}");
        }
        if (!GameManager.instance._isIngame && !SessionPopup.activeSelf && !waitingForResponse.activeSelf && !ServerPopPanel.activeSelf)
            SessionPopup.SetActive(true);
        SetDelay();
    }

    public void StartIdleSession(bool _check = true)
    {
        Debug.Log("Last active time"+_LastActiveTime+"_sessionDelay"+_SessionDelay);
        //SessionPopup.SetActive(false);
        StopCoroutine(nameof(ValidateIdle));
        if (_check)
        {
            _LastActiveTime = DateTime.Now;
            DebugHelper.Log($"Active Time : {_LastActiveTime}, {_SessionDelay}");
            StartCoroutine(nameof(ValidateIdle));
        }
    }

    public void StopIdleSession()
    {
        SessionPopup.SetActive(false);
        StopCoroutine(nameof(ValidateIdle));
    }

    public DateTime GetLastActiveTime()
    {
        return _LastActiveTime;
    }

    public void SetDelay(double delay = 180)
    {
        _SessionDelay = delay;
    }
}
