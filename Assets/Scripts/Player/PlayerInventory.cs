using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// What a player is carrying. Goes on the player prefab
public class PlayerInventory : NetworkBehaviour
{
    // Every spawned player's inventory, by their client ID. Lets the host find one instantly
    public static readonly Dictionary<ulong, PlayerInventory> ByClient = new Dictionary<ulong, PlayerInventory>();
    
    [Tooltip("How much cheese this player can carry, in kg.")]
    [SerializeField] private float capacity = 50f;
    

    // Synced to everyone. Only the host (server) can write it.
    private readonly NetworkVariable<float> cheese = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    // Fired on every machine when the amount changes (for the UI later)
    public event Action<float> CheeseChanged;

    public float Cheese => cheese.Value;
    public float Capacity => capacity;
    public float FreeSpace => Mathf.Max(0f, capacity - cheese.Value);
    public bool IsFull => FreeSpace <= 0.001f;
    public float Fill => capacity > 0f ? cheese.Value / capacity : 0f;   // 0 to 1

    public override void OnNetworkSpawn()
    {
        ByClient[OwnerClientId] = this;
        cheese.OnValueChanged += OnCheeseValueChanged;
    }

    public override void OnNetworkDespawn()
    {
        ByClient.Remove(OwnerClientId);
        cheese.OnValueChanged -= OnCheeseValueChanged;
    }

    private void OnCheeseValueChanged(float oldValue, float newValue)
    {
        CheeseChanged?.Invoke(newValue);
    }

    // Host only. Adds up to the free space and returns how much was actually added.
    public float Add(float kg)
    {
        if (!IsServer || kg <= 0f) return 0f;
        float added = Mathf.Min(kg, FreeSpace);
        cheese.Value += added;
        return added;
    }

    // Host only. Removes up to what's carried and returns how much was actually removed.
    public float Remove(float kg)
    {
        if (!IsServer || kg <= 0f) return 0f;
        float removed = Mathf.Min(kg, cheese.Value);
        cheese.Value -= removed;
        return removed;
    }
}