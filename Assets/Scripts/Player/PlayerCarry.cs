using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// What a player is carrying. Not owner-only: the host runs pickups and drops on everyone's copy.
public class PlayerCarry : NetworkBehaviour
{
    public static readonly Dictionary<ulong, PlayerCarry> ByClient = new Dictionary<ulong, PlayerCarry>();

    [SerializeField] private Transform carryAnchor;
    [SerializeField] private float slotSpacing = 0.45f;
    [SerializeField] private float pickupRange = 4f;
    [SerializeField] private float dropDistance = 1.2f;
    [SerializeField] private float dropPush = 2f;

    // Upgradeable later (skill tree).
    private readonly NetworkVariable<int> carryLimit = new NetworkVariable<int>(5);
    private readonly NetworkVariable<int> carriedCount = new NetworkVariable<int>(0);

    private readonly List<ProductItem> carried = new List<ProductItem>();   // host only, in stack order

    public int CarryLimit => carryLimit.Value;
    public int CarriedCount => carriedCount.Value;
    public bool HasRoom => carriedCount.Value < carryLimit.Value;

    public override void OnNetworkSpawn()
    {
        ByClient[OwnerClientId] = this;
    }

    public override void OnNetworkDespawn()
    {
        ByClient.Remove(OwnerClientId);
    }

    // Where a slot floats, in world space.
    public Vector3 SlotPosition(int slot)
    {
        return carryAnchor.position + Vector3.up * (slot * slotSpacing);
    }

    // Host only. Called by ProductItem.OnInteract.
    public bool TryPickUp(ProductItem item)
    {
        if (!IsServer || !HasRoom) return false;
        if ((item.transform.position - transform.position).sqrMagnitude > pickupRange * pickupRange) return false;

        item.PickUp(OwnerClientId, carried.Count);
        carried.Add(item);
        carriedCount.Value = carried.Count;
        return true;
    }
    
    // Host only. Takes the bottom wheel out of the stack (for the vacuum) and moves the rest down a slot.
    public ProductItem ReleaseBottom()
    {
        if (!IsServer || carried.Count == 0) return null;

        ProductItem bottom = carried[0];
        carried.RemoveAt(0);

        for (int i = 0; i < carried.Count; i++)
        {
            carried[i].SetSlot(i);
        }

        carriedCount.Value = carried.Count;
        return bottom;
    }

    // Called by the owner (PlayerInteractor) when E is pressed with nothing focused.
    [Rpc(SendTo.Server)]
    public void RequestDropRpc()
    {
        if (carried.Count == 0) return;

        ProductItem top = carried[carried.Count - 1];
        carried.RemoveAt(carried.Count - 1);
        carriedCount.Value = carried.Count;

        Vector3 dropPosition = transform.position + transform.forward * dropDistance + Vector3.up * 0.5f;
        top.Drop(dropPosition, transform.forward * dropPush);
    }
}