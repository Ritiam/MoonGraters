using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// A vacuum that pulls in nearby cheese wheels (carried or loose) and sells them.
// Any number can exist. Only the host grabs and sells; every computer animates the flights.
public class SellZone : NetworkBehaviour
{
    public static readonly Dictionary<ulong, SellZone> ById = new Dictionary<ulong, SellZone>();

    [SerializeField] private float radius = 4f;
    [SerializeField] private float heightLimit = 3f;
    [SerializeField] private Transform mouth;
    [SerializeField] private float grabInterval = 0.1f;
    [SerializeField] private float flightDuration = 0.6f;
    [SerializeField] private float arcHeight = 1f;

    private readonly NetworkVariable<int> goldEarned = new NetworkVariable<int>(0);

    private readonly List<ProductItem> flying = new List<ProductItem>();   // host only
    private readonly List<float> landTimes = new List<float>();            // host only
    private float grabTimer;

    public Vector3 MouthPosition => mouth.position;
    public float FlightDuration => flightDuration;
    public float ArcHeight => arcHeight;
    public int GoldEarned => goldEarned.Value;
    public event System.Action<int> GoldEarnedChanged;

    public override void OnNetworkSpawn()
    {
        ById[NetworkObjectId] = this;
        goldEarned.OnValueChanged += (a, b) => GoldEarnedChanged?.Invoke(b);
    }

    public override void OnNetworkDespawn()
    {
        ById.Remove(NetworkObjectId);
    }

    private void Update()
    {
        if (!IsServer) return;

        SellLandedWheels();

        grabTimer += Time.deltaTime;
        if (grabTimer < grabInterval) return;
        grabTimer = 0f;

        GrabOneWheel();
    }

    // One wheel per interval: first from players' stacks, then loose ones on the ground.
    private void GrabOneWheel()
    {
        foreach (PlayerCarry carry in PlayerCarry.ByClient.Values)
        {
            if (carry.CarriedCount == 0 || !InRange(carry.transform.position)) continue;

            ProductItem wheel = carry.ReleaseBottom();
            if (wheel != null)
            {
                StartFlight(wheel);
                return;
            }
        }

        foreach (ProductItem wheel in ProductItem.All)
        {
            if (!wheel.IsLoose || !InRange(wheel.transform.position)) continue;
            StartFlight(wheel);
            return;
        }
    }

    private void StartFlight(ProductItem wheel)
    {
        wheel.StartSucked(NetworkObjectId);
        flying.Add(wheel);
        landTimes.Add(Time.time + flightDuration);
    }

    // When a flight is over: add the gold and send the wheel back to the pool.
    private void SellLandedWheels()
    {
        for (int i = flying.Count - 1; i >= 0; i--)
        {
            if (Time.time < landTimes[i]) continue;

            ProductItem wheel = flying[i];
            flying.RemoveAt(i);
            landTimes.RemoveAt(i);

            if (wheel == null || !wheel.IsSpawned) continue;

            Wallet.Instance.Add(wheel.Value);
            goldEarned.Value += wheel.Value;
            wheel.NetworkObject.Despawn();
        }
    }

    private bool InRange(Vector3 position)
    {
        Vector3 offset = position - transform.position;
        return Mathf.Abs(offset.y) <= heightLimit
            && offset.x * offset.x + offset.z * offset.z <= radius * radius;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        UnityEditor.Handles.color = new Color(0.4f, 1f, 0.6f, 0.9f);
        UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.up, radius);
    }
#endif
}