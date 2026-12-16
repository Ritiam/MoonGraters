using Unity.Netcode;
using UnityEngine;

// Turns unloaded cheese into product items over time. Only the host processes.
// Needs a NetworkObject on the same object.
public class CheeseProcessor : NetworkBehaviour
{
    [Header("Input")]
    [Tooltip("Most cheese (kg) that can wait to be processed. Unloading pauses when full.")]
    [SerializeField] private float inputCapacity = 100f;

    [Header("Processing")]
    [Tooltip("kg processed per second.")]
    [SerializeField] private float processRate = 2f;
    [Tooltip("kg of cheese needed for one product.")]
    [SerializeField] private float kgPerProduct = 10f;
    [Tooltip("Seconds between checks. 0.1 = 10 times per second.")]
    [SerializeField] private float checkInterval = 0.1f;

    [Header("Output")]
    [SerializeField] private NetworkObject productPrefab;
    [Tooltip("Where new products appear.")]
    [SerializeField] private Transform outputPoint;
    [Tooltip("Processing pauses while this many products are waiting at the output.")]
    [SerializeField] private int maxWaitingProducts = 5;
    [Tooltip("Products within this distance of the output count as waiting.")]
    [SerializeField] private float outputRadius = 2f;

    // Cheese waiting to be processed (synced, for displays).
    private readonly NetworkVariable<float> input = new NetworkVariable<float>(
        0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // Progress towards the next product, 0 to 1 (synced, for a progress bar).
    private readonly NetworkVariable<float> progress = new NetworkVariable<float>(
        0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    private readonly NetworkVariable<bool> outputFull = new NetworkVariable<bool>(false);

    public bool OutputFull => outputFull.Value;
    public event System.Action StateChanged;
    
    private float progressKg;   // host only
    private float timer;

    public float Input => input.Value;
    public float InputCapacity => inputCapacity;
    public float FreeInput => Mathf.Max(0f, inputCapacity - input.Value);
    public float Progress => progress.Value;
    public bool IsProcessing => input.Value > 0f;

    // Host only. UnloadZone calls this. Returns how much was accepted.
    public float AddInput(float kg)
    {
        if (!IsServer || kg <= 0f) return 0f;
        float accepted = Mathf.Min(kg, FreeInput);
        input.Value += accepted;
        return accepted;
    }
    
    public override void OnNetworkSpawn()
    {
        input.OnValueChanged += (a, b) => StateChanged?.Invoke();
        progress.OnValueChanged += (a, b) => StateChanged?.Invoke();
        outputFull.OnValueChanged += (a, b) => StateChanged?.Invoke();
        StateChanged?.Invoke();
    }


    private void Update()
    {
        if (!IsServer) return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        float elapsed = timer;
        timer = 0f;

        if (input.Value <= 0f) return;

    // Output full? Tell everyone, and wait.
        bool full = CountWaitingProducts() >= maxWaitingProducts;
        outputFull.Value = full;
        if (full) return;

    // Process some cheese.
        float take = Mathf.Min(processRate * elapsed, input.Value);
        input.Value -= take;
        progressKg += take;

    // Enough for a product? Spawn it.
        if (progressKg >= kgPerProduct)
        {
            progressKg -= kgPerProduct;
            SpawnProduct();
        }

        progress.Value = progressKg / kgPerProduct;
    }

    private void SpawnProduct()
    {
        // Small random offset so products don't spawn inside each other.
        Vector2 jitter = Random.insideUnitCircle * 0.3f;
        Vector3 position = outputPoint.position + new Vector3(jitter.x, 0f, jitter.y);

        NetworkObject product = NetworkObjectPool.Instance.Get(productPrefab, position, outputPoint.rotation);
        product.Spawn();
    }

    // Products resting near the output that nobody has picked up yet.
    private int CountWaitingProducts()
    {
        Vector3 center = outputPoint.position;
        float radiusSq = outputRadius * outputRadius;
        int count = 0;

        foreach (ProductItem item in ProductItem.All)
        {
            if (!item.IsLoose) continue;
            if ((item.transform.position - center).sqrMagnitude <= radiusSq) count++;
        }
        return count;
    }
}