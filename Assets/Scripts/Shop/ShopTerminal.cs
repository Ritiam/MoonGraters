using UnityEngine;

// The shop at the base. E opens the shop window on your own screen; buying goes through PlayerLoadout.
// Needs a NetworkObject and a collider on the Interactable layer.
public class ShopTerminal : Interactable
{
    public override bool CanInteract(ulong clientId)
    {
        return true;
    }

    public override void Interact()
    {
        if (ShopUI.Instance != null) ShopUI.Instance.Open();
        else Debug.LogWarning("ShopTerminal: no Shop Canvas in the scene.", this);
    }

    // Nothing runs on the host: opening the window is local.
    protected override void OnInteract(ulong clientId)
    {
    }
}
