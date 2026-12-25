using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UI;
using IQPlay.GameClient;

public class BetHistoryHandler : MonoBehaviour
{
    public static BetHistoryHandler Instance
    {
        get; private set;
    }
    [SerializeField] private List<Betlist> betLists = new List<Betlist>();
    public List<Betlist> Betlists { get { return betLists; } private set { betLists = value; } }

    [SerializeField] private GameObject betItemPrefab;
    [SerializeField] private Transform betContainer;
    [SerializeField] private GameObject betHistoryGameobject;
    [SerializeField] public GameObject loadMoreGameobject;
    [SerializeField] private Button loadMoreButton;
    [SerializeField] private Button closeButton;
    private Dictionary<string, GameObject> betUIItems = new Dictionary<string, GameObject>();
    public ScrollRect scrollView;
    private Queue<GameObject> betItemPool = new Queue<GameObject>();
    private const int PoolSize = 5;
    private int _remainingBetCount;

    void Awake()
    {
        Instance = this;
        loadMoreButton.onClick.AddListener(OnLoadMoreBetsClicked);
        closeButton.onClick.AddListener(HideBetHistory);
        InitializePool();
    }

    void Start()
    {
        SessionEvents.OnUserDetailsUpdate += OnUserDetailsUpdate;
        DiceColyseusManager.Instance.OnBetHistoryReceived += OnBetHistoryReceived;
    }
    private void OnBetHistoryReceived(List<Betlist> bets)
    {
        Debug.Log("betList Check : " + JsonConvert.SerializeObject(bets));
        AddMyBetHistory(bets, 0);
    }

    private void OnUserDetailsUpdate()
    {
        GetLastBet("-1");
    }

    void OnLoadMoreBetsClicked()
    {
        Debug.Log("Loading more bets...");
        if (_remainingBetCount > 0)
        {
            GetLastBet(betLists[^1].matchID);
        }
    }

    private void InitializePool()
    {
        for (int i = 0; i < PoolSize; i++)
        {
            GameObject obj = Instantiate(betItemPrefab, betContainer);
            obj.SetActive(false);
            betItemPool.Enqueue(obj);
        }
    }

    private void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        betItemPool.Enqueue(obj);
    }

    private GameObject GetPooledObject()
    {
        if (betItemPool.Count > 0)
        {
            GameObject obj = betItemPool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        else
        {
            GameObject obj = Instantiate(betItemPrefab, betContainer);
            return obj;
        }
    }

    private void GetLastBet(string matchID)
    {
        if (!GameConfig.IsB2BMode) return;
        DiceColyseusManager.Instance.RequestBetHistory();
    }

    private async void AddMyBetHistory(List<Betlist> bets, int remainingBetCount)
    {
        loadMoreGameobject.SetActive(false);
        DebugHelper.Log($"Adding {bets.Count} bets. Remaining on server: {remainingBetCount}");
        if (bets == null || bets.Count == 0)
        {
            Debug.LogWarning("No bets to add.");
            return;
        }
        foreach (var item in bets)
        {
            UpdateBet(item);
        }
        _remainingBetCount = remainingBetCount;
        SortBetsByDate();
        Debug.Log($"Processed {bets.Count} bets. Remaining on server: {_remainingBetCount}");
        await UniTask.Delay(200);

        loadMoreGameobject.SetActive(_remainingBetCount > 0);
    }

    public void RemoveBet(string betId)
    {
        betLists.RemoveAll(b => b.id == betId);
        if (betUIItems.TryGetValue(betId, out GameObject item))
        {
            ReturnToPool(item);
            betUIItems.Remove(betId);
        }
    }

    public void AddBet(Betlist bet)
    {
        UpdateBet(bet);
    }

    public void UpdateBet(Betlist bet)
    {
        if (bet == null)
        {
            Debug.LogWarning("Bet is null. Cannot add.");
            return;
        }

        if (!betLists.Exists(x => x.id == bet.id))
        {
            betLists.Add(bet);
            GameObject newItem = GetPooledObject();
            MyBetDetailsContailer betUI = newItem.GetComponent<MyBetDetailsContailer>();
            if (betUI != null)
            {
                int index = betLists.Count - 1;
                betUI.SetData(bet, index);
            }
            betUIItems[bet.id] = newItem;
            Debug.Log($"Added single bet: {bet.id}");
        }
        else
        {
            int index = betLists.FindIndex(b => b.id == bet.id);
            betLists[index] = bet;
            if (betUIItems.TryGetValue(bet.id, out GameObject existingItem))
            {
                MyBetDetailsContailer betUI = existingItem.GetComponent<MyBetDetailsContailer>();
                if (betUI != null)
                {
                    betUI.SetData(bet, index);
                }
            }
            Debug.Log($"Updated existing bet: {bet.id}");
        }
        SortBetsByDate();
    }

    private void SortBetsByDate()
    {
        betLists = betLists.OrderByDescending(bet => bet.GetDateAndTime()).ToList();

        ReorderUIItems();
    }

    private async void ReorderUIItems()
    {
        for (int i = 0; i < betLists.Count; i++)
        {
            string betId = betLists[i].id;
            if (betUIItems.TryGetValue(betId, out GameObject item))
            {
                item.transform.SetSiblingIndex(i);

                // Update the visual appearance based on new index
                MyBetDetailsContailer betUI = item.GetComponent<MyBetDetailsContailer>();
                if (betUI != null)
                {
                    betUI.SetData(betLists[i], i);
                }
                await UniTask.Yield();
            }
        }
    }
    public void ShowBetHistory()
    {

        betHistoryGameobject.SetActive(true);
        scrollView.verticalNormalizedPosition = 1;
        UIController_Dice.UIInstance.settingsPanel.HideSettings();
    }

    public void HideBetHistory()
    {
        betHistoryGameobject.SetActive(false);
    }
}