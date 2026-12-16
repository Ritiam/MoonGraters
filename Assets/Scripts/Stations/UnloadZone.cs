using Unity.Netcode;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Stand inside the circle to slowly unload your backpack. Only the host moves the cheese.
// Needs a NetworkObject on the same object. No collider needed.
[RequireComponent(typeof(LineRenderer))]
public class UnloadZone : NetworkBehaviour
{
    [Tooltip("Radius of the unload area on the ground, in metres.")]
    [SerializeField] private float radius = 3f;

    [Tooltip("How far above or below the centre a player still counts, in metres.")]
    [SerializeField] private float heightLimit = 3f;

    [Tooltip("kg per second taken from each player inside.")]
    [SerializeField] private float unloadRate = 5f;

    [Tooltip("Seconds between checks. 0.1 = 10 times per second.")]
    [SerializeField] private float checkInterval = 0.1f;
    
    [Tooltip("The processor this zone feeds.")]
    [SerializeField] private CheeseProcessor processor;
    
    [SerializeField] private float transferRate = 2f;
    

    [Header("Ring visual")]
    [SerializeField] private int ringSegments = 64;
    [SerializeField] private float ringWidth = 0.12f;
    [SerializeField] private float ringHeight = 0.05f;     // lifted slightly so it doesn't flicker into the ground
    [SerializeField] private Color ringColor = new Color(1f, 0.85f, 0.3f, 1f);
    [SerializeField] private float pulseSpeed = 2f;        // 0 = no pulse

    private LineRenderer ring;
    
    public event System.Action<float> StoredChanged;
    
    // Total cheese unloaded here. Synced to everyone (for a display or the processor later).
    private readonly NetworkVariable<float> storedCheese = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private float timer;

    public float StoredCheese => storedCheese.Value;

    private void Awake()
         {
             BuildRing();
         }

    public override void OnNetworkSpawn()
    {
        storedCheese.OnValueChanged += (oldValue, newValue) => StoredChanged?.Invoke(newValue);
        StoredChanged?.Invoke(storedCheese.Value);
    }

    
    private void Update()
    {
        PulseRing();
        if (!IsServer) return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        float elapsed = timer;
        timer = 0f;

        Vector3 center = transform.position;
        float radiusSq = radius * radius;
        float amount = unloadRate * elapsed;

        // 1. Unload every player standing in the circle into the zone's storage.
        foreach (PlayerInventory inventory in PlayerInventory.ByClient.Values)
        {
            if (inventory == null || inventory.Cheese <= 0f) continue;

            Vector3 offset = inventory.transform.position - center;
            if (Mathf.Abs(offset.y) > heightLimit) continue;                      // too far above or below
            if (offset.x * offset.x + offset.z * offset.z > radiusSq) continue;   // outside the circle

            storedCheese.Value += inventory.Remove(amount);
        }

        // Feed the processor at transferRate, never more than it has room for.
        if (processor != null && storedCheese.Value > 0f)
        {
            float toSend = Mathf.Min(storedCheese.Value, transferRate * elapsed);
            storedCheese.Value -= processor.AddInput(toSend);
        }
    }
    
    
    // Draws a circle of the zone's radius with the LineRenderer.
    private void BuildRing()
    {
        if (ring == null) ring = GetComponent<LineRenderer>();
        if (ring == null) return;

        ring.useWorldSpace = false;   // points are relative to the zone, so the ring moves with it
        ring.loop = true;
        ring.widthMultiplier = ringWidth;
        ring.positionCount = ringSegments;

        for (int i = 0; i < ringSegments; i++)
        {
            float angle = i / (float)ringSegments * Mathf.PI * 2f;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, ringHeight, Mathf.Sin(angle) * radius));
        }

        ring.startColor = ringColor;
        ring.endColor = ringColor;
    }

// Gentle breathing glow. Visual only, so it runs on every computer.
    private void PulseRing()
    {
        if (ring == null || pulseSpeed <= 0f) return;
        float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * pulseSpeed);
        Color c = ringColor;
        c.a = ringColor.a * pulse;
        ring.startColor = c;
        ring.endColor = c;
    }

#if UNITY_EDITOR
    // Draws the area in the Scene view so you can see and size it.
    private void OnDrawGizmos()
    {
        Handles.color = new Color(1f, 0.8f, 0.2f, 0.9f);
        Handles.DrawWireDisc(transform.position, Vector3.up, radius);
    }
    

    // Redraw the ring in the editor when you change the radius or ring settings.
    private void OnValidate()
    {
        BuildRing();
    }

#endif
}