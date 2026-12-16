using Unity.Netcode;
using UnityEngine;

// The middleman for digging. Players ask it to dig; only the host decides
public class DigAuthority : NetworkBehaviour
{
    public static DigAuthority Instance { get; private set; }

    [SerializeField] private TerrainManager terrain;

    [Tooltip("kg of cheese per cubic metre. Placeholder until each cheese has its own CheeseData.")]
    [SerializeField] private float cheeseDensity = 100f;

    private void Awake()
    {
        Instance = this;
    }

    // Called by ToolController on the player who wants to dig
    public void RequestDig(Vector3 point, float radius, float depth)
    {
        DigServerRpc(point, radius, depth);
    }

    // Runs on the host only.
    [Rpc(SendTo.Server)]
    private void DigServerRpc(Vector3 point, float radius, float depth, RpcParams rpcParams = default)
    {
        // Find the digger's inventory
        ulong digger = rpcParams.Receive.SenderClientId;
        if (!PlayerInventory.ByClient.TryGetValue(digger, out PlayerInventory inventory)) return;
        if (inventory.IsFull) return;

        // Dig at most what fits in their backpack (shallower if needed)
        float maxVolume = inventory.FreeSpace / cheeseDensity;
        float volume = terrain.Dig(point, radius, depth, maxVolume, out int targetCm);
        if (volume <= 0f) return;

        float kg = volume * cheeseDensity;
        inventory.Add(kg);

        // Everyone else repeats the exact same dig.
        ApplyDigRpc(point, radius, depth, targetCm);

        ReportDigRpc(kg, RpcTarget.Single(digger, RpcTargetUse.Temp));
    }

    // Runs on every client except the host (the host already dug).
    [Rpc(SendTo.NotServer)]
    private void ApplyDigRpc(Vector3 point, float radius, float depth, int targetCm)
    {
        terrain.DigSync(point, radius, depth, targetCm);
    }

    // Runs only on the player who dug. Just a debug log for now.
    [Rpc(SendTo.SpecifiedInParams)]
    private void ReportDigRpc(float kg, RpcParams rpcParams)
    {
        Debug.Log($"Dug {kg:F2} kg of cheese.");
    }
}