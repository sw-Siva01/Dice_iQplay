using System;
using Colyseus;
using System.Collections.Generic;
using IQPlay.GameClient;
using UnityEngine;

public class DiceColyseusManager : BaseColyseusManager<DiceRoomState>
{
    public static DiceColyseusManager Instance { get; private set; }

    public event Action<DiceRoundResultData> OnRoundResult;

    private bool _roundInFlight;
    public bool RoundInFlight => _roundInFlight;

    // Idempotency key of the round currently in flight (fresh Guid per SendBet).
    public string CurrentClientRoundId { get; private set; }

    protected override string GameSlug => "dice";

    protected override void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        base.Awake();

        // Clear the in-flight flag on any error the base class surfaces.
        OnErrorReceived += _ => _roundInFlight = false;
    }

    protected override ushort GetPlayerCount() => RoomState?.playerCount ?? 0;

    protected override void RegisterGameHandlers()
    {
        _room.OnMessage<DicePlayerStateData>("player_state", data =>
        {
            HandlePlayerStateCommon(data.balance, data.currency, data.username, data.betLimits);
            RaisePlayerStateReceived(data);
        });

        _room.OnMessage<DiceRoundResultData>("round_result", data =>
        {
            Balance = data.balance;
            _roundInFlight = false;
            OnRoundResult?.Invoke(data);
        });
    }

    protected override void OnBrowserOffline()
    {
        if (!_roundInFlight) return;
        _roundInFlight = false;
        SafeInvokeError(new ErrorData { code = "CONNECTION_LOST", message = "Connection lost during round.", retryable = true });
    }

    // Called from GameManager when the player taps Low / High.
    // chance = win chance in % (GameManager.ChanceNumber), isHigh: false = Low, true = High.
    public void SendBet(float betAmount, float chance, bool isHigh, bool hardcore = false)
    {
        if (_room == null)
        {
            SafeInvokeError(new ErrorData { code = "NOT_CONNECTED", message = "Not connected to server.", retryable = true });
            return;
        }
        if (_roundInFlight) return; // ignore double-sends

        CurrentClientRoundId = Guid.NewGuid().ToString("N");
        SendStartRound(betAmount, chance, isHigh, hardcore);
    }

    // clientRoundId should be a fresh Guid per round � it's the idempotency key
    // the server uses to dedupe a retried start_round.
    public void SendStartRound(float betAmount, float chance, bool isHigh, bool hardcore = false)
    {
        if (_room == null)
        {
            SafeInvokeError(new ErrorData { code = "NOT_CONNECTED", message = "Not connected to server.", retryable = true });
            return;
        }
        if (_roundInFlight) return; // ignore double-sends

        CurrentClientRoundId = Guid.NewGuid().ToString("N");
        _roundInFlight = true;
        _ = _room.Send("place_bet", new
        {
            clientRoundId = CurrentClientRoundId,
            betAmount,
            chance,
            isHigh,
            clientSeed = _clientSeed,
            hardcore,
        });
    }

    // Send on both press (holding=true) and release (holding=false) of the
    // pump button. Only send on CHANGE - the server rate-limits messages.
    public void SendSetHolding(bool holding) =>
        _ = _room?.Send("set_holding", new { holding });

    public void SendCashOut() =>
        _ = _room?.Send("cash_out", new { });

    // Optimistic balance update from the page bridge, then an authoritative refresh.
    public override void DirectBalanceUpdate(string amountStr)
    {
        if (!float.TryParse(amountStr, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out float newBalance)) return;

        Balance = newBalance;
        RaisePlayerStateReceived(new PlayerStateData { balance = newBalance, currency = Currency, username = SessionState.name });
        RequestBalanceRefresh();
    }
}

// Wire shape of "player_state": base fields + Dice's live bet state.
[Serializable]
public class DicePlayerStateData : PlayerStateData
{
    public string phase;      // idle | rolling
    public float betAmount;
    public float chance;
    public bool isHigh;
    public float lastRoll;
}

[Serializable]
public class DiceRoundResultData
{
    public string clientRoundId;
    public string outcome;       // "won" | "lost"
    public float roll;           // 0.00 - 99.99
    public float chance;
    public bool isHigh;
    public float multiplier;     // 0 on a loss
    public float payout;         // 0 on a loss
    public string revealedSeed;  // provably-fair reveal (sent on every round)
    public string roundHash;
    public float balance;        // balance AFTER settlement
}