using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Base class for anything the player can interact with (products now; shop, vehicles later).
public abstract class Interactable : NetworkBehaviour
{
    // Every interactable collider in the game, pointing back to its Interactable.
    public static readonly Dictionary<Collider, Interactable> ByCollider = new Dictionary<Collider, Interactable>();

    [SerializeField] private float interactRadius = 1f;
    [SerializeField] private string promptText = "Interact";
    [SerializeField] private float promptHeight = 0.5f;

    public Vector3 PromptPosition => transform.position + Vector3.up * promptHeight;

    private Collider[] ownColliders;

    public float InteractRadius => interactRadius;
    public virtual string PromptText => promptText;

    protected virtual void Awake()
    {
        ownColliders = GetComponentsInChildren<Collider>(true);   // once, when created
    }

    public override void OnNetworkSpawn()
    {
        foreach (Collider c in ownColliders) ByCollider[c] = this;
    }

    public override void OnNetworkDespawn()
    {
        foreach (Collider c in ownColliders) ByCollider.Remove(c);
    }

    // Can this player interact right now? Checked on the player's machine (for the prompt)
    // and again on the host (to be safe).
    public abstract bool CanInteract(ulong clientId);

    // Called by PlayerInteractor on the player's machine. Most things ask the host;
    // things that only open something on your own screen (the shop) override this.
    public virtual void Interact()
    {
        RequestInteractRpc();
    }

    // What happens. Runs on the host only.
    protected abstract void OnInteract(ulong clientId);

    // Called by PlayerInteractor on the player's machine; runs on the host.
    [Rpc(SendTo.Server)]
    public void RequestInteractRpc(RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;
        if (!CanInteract(clientId)) return;
        OnInteract(clientId);
    }
}