using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public enum ProductState : byte { Loose, Carried, Sucked }

// A cheese wheel: lies around (Loose), floats next to a player (Carried), or flies into a vacuum (Sucked).
[RequireComponent(typeof(Rigidbody))]
public class ProductItem : Interactable
{
    public static readonly HashSet<ProductItem> All = new HashSet<ProductItem>();

    [SerializeField] private int value = 10;

    [Header("Floating while carried")]
    [SerializeField] private float followSmoothTime = 0.15f;
    [SerializeField] private float driftAmount = 0.08f;
    [SerializeField] private float driftSpeed = 0.6f;
    [SerializeField] private float spinSpeed = 25f;

    private readonly NetworkVariable<ProductState> state = new NetworkVariable<ProductState>(ProductState.Loose);
    private readonly NetworkVariable<ulong> carrierId = new NetworkVariable<ulong>(0);
    private readonly NetworkVariable<int> slot = new NetworkVariable<int>(0);
    private readonly NetworkVariable<ulong> vacuumId = new NetworkVariable<ulong>(0);

    private Rigidbody rb;
    private NetworkTransform networkTransform;
    private Collider[] colliders;
    private Vector3 baseScale;
    private Vector3 followVelocity;
    private float seed;

    // Flight into the vacuum (each computer animates its own).
    private Vector3 flightStart;
    private float flightTime;

    public int Value => value;
    public ProductState State => state.Value;
    public bool IsLoose => state.Value == ProductState.Loose;
    public bool IsCarried => state.Value == ProductState.Carried;
    public ulong CarrierId => carrierId.Value;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
        networkTransform = GetComponent<NetworkTransform>();
        colliders = GetComponentsInChildren<Collider>();
        baseScale = transform.localScale;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        All.Add(this);
        seed = NetworkObjectId * 13.37f;
        transform.localScale = baseScale;   // undo the shrink when reused from the pool

        if (IsServer)
        {
            state.Value = ProductState.Loose;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        state.OnValueChanged += OnStateChanged;
        ApplyState(state.Value);
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        All.Remove(this);
        state.OnValueChanged -= OnStateChanged;
    }

    // ---------- Interaction ----------

    public override bool CanInteract(ulong clientId)
    {
        return IsLoose
            && PlayerCarry.ByClient.TryGetValue(clientId, out PlayerCarry carry)
            && carry.HasRoom;
    }

    protected override void OnInteract(ulong clientId)
    {
        PlayerCarry.ByClient[clientId].TryPickUp(this);
    }

    // ---------- Host only ----------

    public void PickUp(ulong carrier, int stackSlot)
    {
        if (!IsServer) return;
        carrierId.Value = carrier;
        slot.Value = stackSlot;
        state.Value = ProductState.Carried;
    }

    public void SetSlot(int stackSlot)
    {
        if (IsServer) slot.Value = stackSlot;
    }

    public void Drop(Vector3 position, Vector3 velocity)
    {
        if (!IsServer) return;
        state.Value = ProductState.Loose;
        networkTransform.Teleport(position, transform.rotation, transform.localScale);
        rb.linearVelocity = velocity;
    }

    public void StartSucked(ulong vacuumObjectId)
    {
        if (!IsServer) return;
        vacuumId.Value = vacuumObjectId;
        state.Value = ProductState.Sucked;
    }

    // ---------- Every computer ----------

    private void OnStateChanged(ProductState oldState, ProductState newState)
    {
        ApplyState(newState);
    }

    private void ApplyState(ProductState newState)
    {
        bool loose = newState == ProductState.Loose;

        foreach (Collider c in colliders) c.enabled = loose;
        networkTransform.enabled = loose;   // only loose wheels are moved by the network
        if (IsServer) rb.isKinematic = !loose;

        followVelocity = Vector3.zero;

        if (newState == ProductState.Sucked)
        {
            flightStart = transform.position;
            flightTime = 0f;
        }
    }

    private void Update()
    {
        switch (state.Value)
        {
            case ProductState.Carried: UpdateFloating(); break;
            case ProductState.Sucked: UpdateFlight(); break;
        }
    }

    private void UpdateFloating()
    {
        if (!PlayerCarry.ByClient.TryGetValue(carrierId.Value, out PlayerCarry carry)) return;

        float t = Time.time * driftSpeed;
        Vector3 drift = new Vector3(
            Mathf.PerlinNoise(seed, t) - 0.5f,
            Mathf.PerlinNoise(seed + 10f, t) - 0.5f,
            Mathf.PerlinNoise(seed + 20f, t) - 0.5f) * (driftAmount * 2f);

        Vector3 target = carry.SlotPosition(slot.Value) + drift;
        transform.position = Vector3.SmoothDamp(transform.position, target, ref followVelocity, followSmoothTime);

        float tilt = (Mathf.PerlinNoise(seed + 30f, t) - 0.5f) * 20f;
        Quaternion targetRotation = Quaternion.Euler(tilt, Time.time * spinSpeed + seed, tilt * 0.5f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }

    private void UpdateFlight()
    {
        if (!SellZone.ById.TryGetValue(vacuumId.Value, out SellZone vacuum)) return;

        flightTime += Time.deltaTime;
        float t = Mathf.Clamp01(flightTime / vacuum.FlightDuration);
        float eased = t * t;   // starts slow, speeds into the mouth

        // Arc: a curve through a point above the middle of the path.
        Vector3 end = vacuum.MouthPosition;
        Vector3 control = (flightStart + end) * 0.5f + Vector3.up * vacuum.ArcHeight;
        Vector3 a = Vector3.Lerp(flightStart, control, eased);
        Vector3 b = Vector3.Lerp(control, end, eased);
        transform.position = Vector3.Lerp(a, b, eased);

        transform.Rotate(0f, 720f * Time.deltaTime, 0f, Space.World);
        transform.localScale = baseScale * Mathf.Lerp(1f, 0.2f, Mathf.SmoothStep(0.6f, 1f, t));
    }
}