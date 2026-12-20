using System;
using Unity.Netcode;
using UnityEngine;

// The team's shared gold. One in the scene, on an object with a NetworkObject.
// Only the host changes it; everyone sees the synced value.
public class Wallet : NetworkBehaviour
{
    public static Wallet Instance { get; private set; }

    [SerializeField] private int startingGold = 0;   // raise it to test the shop quickly

    // Whole numbers: gold doesn't need decimals.
    private readonly NetworkVariable<int> gold = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    // Fired on every machine when the gold changes (for the UI).
    public event Action<int> GoldChanged;

    public int Gold => gold.Value;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer) gold.Value = startingGold;
        gold.OnValueChanged += OnGoldValueChanged;
        GoldChanged?.Invoke(gold.Value);   // let the UI show the starting value
    }

    public override void OnNetworkDespawn()
    {
        gold.OnValueChanged -= OnGoldValueChanged;
    }

    private void OnGoldValueChanged(int oldValue, int newValue)
    {
        GoldChanged?.Invoke(newValue);
    }

    // Host only. The sell zone calls this.
    public void Add(int amount)
    {
        if (!IsServer || amount <= 0) return;
        gold.Value += amount;
    }

    // Host only. For the shop later: spends only if there's enough. Returns true if it did.
    public bool TrySpend(int amount)
    {
        if (!IsServer || amount <= 0 || gold.Value < amount) return false;
        gold.Value -= amount;
        return true;
    }
}