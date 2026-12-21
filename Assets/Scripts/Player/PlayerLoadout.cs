using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// What a player has bought: their collector with its two upgrade levels, and their backpack.
// Gold is shared, gear is per player. Not owner-only: the host applies purchases,
// every computer reads the synced values.
public class PlayerLoadout : NetworkBehaviour
{
    public static readonly Dictionary<ulong, PlayerLoadout> ByClient = new Dictionary<ulong, PlayerLoadout>();

    // In buying order. Every player starts with the first of each.
    [SerializeField] private CollectorData[] collectors;
    [SerializeField] private BackpackData[] backpacks;

    private readonly NetworkVariable<int> collectorIndex = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<int> radiusLevel = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<int> rateLevel = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private readonly NetworkVariable<int> backpackIndex = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // Fired on every computer when anything here changes (for the shop UI).
    public event Action Changed;

    public CollectorData[] Collectors => collectors;
    public BackpackData[] Backpacks => backpacks;
    public int CollectorIndex => collectorIndex.Value;
    public CollectorData Collector => collectors[collectorIndex.Value];
    public int BackpackIndex => backpackIndex.Value;
    public BackpackData Backpack => backpacks[backpackIndex.Value];

    // The equipped collector's stats, with its upgrades.
    public float DigRadius => Collector.ValueAt(CollectorUpgrade.Radius, radiusLevel.Value);
    public float HitsPerSecond => Collector.ValueAt(CollectorUpgrade.Rate, rateLevel.Value);
    public float DigDepth => Collector.digDepth;
    public float Reach => Collector.reach;

    public int Level(CollectorUpgrade upgrade)
    {
        return upgrade == CollectorUpgrade.Radius ? radiusLevel.Value : rateLevel.Value;
    }

    public override void OnNetworkSpawn()
    {
        ByClient[OwnerClientId] = this;
        collectorIndex.OnValueChanged += OnValueChanged;
        radiusLevel.OnValueChanged += OnValueChanged;
        rateLevel.OnValueChanged += OnValueChanged;
        backpackIndex.OnValueChanged += OnValueChanged;
    }

    public override void OnNetworkDespawn()
    {
        ByClient.Remove(OwnerClientId);
        collectorIndex.OnValueChanged -= OnValueChanged;
        radiusLevel.OnValueChanged -= OnValueChanged;
        rateLevel.OnValueChanged -= OnValueChanged;
        backpackIndex.OnValueChanged -= OnValueChanged;
    }

    private void OnValueChanged(int oldValue, int newValue)
    {
        Changed?.Invoke();
    }

    // ---------- Buying: the owner asks, the host checks the price and applies ----------
    // The client sends what it clicked (collector index, upgrade level), so a double click
    // can't buy twice: the second request no longer matches and is ignored.

    [Rpc(SendTo.Server)]
    public void BuyCollectorRpc(int index, RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
        if (index != collectorIndex.Value + 1 || index >= collectors.Length) return;
        if (!TrySpend(collectors[index].price)) return;

        // The new collector has its own upgrades, starting at level 0.
        radiusLevel.Value = 0;
        rateLevel.Value = 0;
        collectorIndex.Value = index;
    }

    [Rpc(SendTo.Server)]
    public void BuyUpgradeRpc(CollectorUpgrade upgrade, int level, RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;

        CollectorData.UpgradeLevel[] levels = Collector.Levels(upgrade);
        NetworkVariable<int> current = upgrade == CollectorUpgrade.Radius ? radiusLevel : rateLevel;
        if (level != current.Value || level >= levels.Length) return;
        if (!TrySpend(levels[level].price)) return;

        current.Value = level + 1;
    }

    [Rpc(SendTo.Server)]
    public void BuyBackpackRpc(int index, RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
        if (index != backpackIndex.Value + 1 || index >= backpacks.Length) return;
        if (!TrySpend(backpacks[index].price)) return;

        backpackIndex.Value = index;
    }

    private static bool TrySpend(int price)
    {
        return price <= 0 || Wallet.Instance.TrySpend(price);
    }
}
