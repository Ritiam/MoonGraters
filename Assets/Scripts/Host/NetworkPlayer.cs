using System;
using Unity.Netcode;
using UnityEngine;

// Turns on input, movement and camera only for the player who owns this character.
public class NetworkPlayer : NetworkBehaviour
{
    // Your own character. Other scripts use this instead of searching the scene
    public static NetworkPlayer LocalPlayer { get; private set; }

    // Fired when your own character spawns or despawns (useful for the camera and UI).
    public static event Action<NetworkPlayer> LocalPlayerSpawned;
    public static event Action LocalPlayerDespawned;

    [Tooltip("Scripts that should only run on your own character, e.g. PlayerInput, PlayerMovement.")]
    [SerializeField] private Behaviour[] ownerOnlyComponents;

    [Tooltip("Objects that should only exist for your own character, e.g. a child camera with its AudioListener.")]
    [SerializeField] private GameObject[] ownerOnlyObjects;

    private void Awake()
    {
        SetOwnerOnlyActive(false);
    }

    public override void OnNetworkSpawn()
    {
        SetOwnerOnlyActive(IsOwner);

        if (IsOwner)
        {
            LocalPlayer = this;
            gameObject.name = "Player (local)";
            LocalPlayerSpawned?.Invoke(this);
        }
        else
        {
            gameObject.name = $"Player (client {OwnerClientId})";
        }
    }

    public override void OnNetworkDespawn()
    {
        if (LocalPlayer == this)
        {
            LocalPlayer = null;
            LocalPlayerDespawned?.Invoke();
        }
    }

    private void SetOwnerOnlyActive(bool active)
    {
        foreach (Behaviour component in ownerOnlyComponents)
        {
            if (component != null)
            {
                component.enabled = active;
            }
        }

        foreach (GameObject obj in ownerOnlyObjects)
        {
            if (obj != null)
            {
                obj.SetActive(active);
            }
        }
    }
}