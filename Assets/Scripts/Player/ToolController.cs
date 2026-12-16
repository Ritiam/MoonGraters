using UnityEngine;

// While dig is held, aims from the camera and asks DigAuthority to dig where you look
[RequireComponent(typeof(PlayerInputReader))]
public class ToolController : MonoBehaviour
{
    [Tooltip("The player's camera (the child object).")]
    [SerializeField] private Transform viewCamera;

    [Header("Tool (temporary, until ToolData exists)")]
    [SerializeField] private float digRadius = 0.75f;   // metres
    [SerializeField] private float digDepth = 0.05f;    // metres at the centre, per hit
    [SerializeField] private float hitsPerSecond = 6f;
    [SerializeField] private float reach = 3.5f;        // metres
    
    [SerializeField] private LayerMask terrainLayers;

    private PlayerCarry carry;
    private PlayerInputReader input;
    private float nextHitTime;

    private void Awake()
    {
        carry = GetComponent<PlayerCarry>();
        input = GetComponent<PlayerInputReader>();
    }

    private void Update()
    {
        // Pressed or held, and the cooldown is over: do one hit
        if (input.DigHeld && carry.CarriedCount == 0 && Time.time >= nextHitTime)
        {
            DigOnce();
        }
    }

    // One hit: the swing animation plus one dig request
    private void DigOnce()
    {
        nextHitTime = Time.time + 1f / hitsPerSecond;

        // TODO: play the dig swing animation here.

        Ray ray = new Ray(viewCamera.position, viewCamera.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, reach)) return;
        if ((terrainLayers.value & (1 << hit.collider.gameObject.layer)) == 0) return;

        DigAuthority.Instance.RequestDig(hit.point, digRadius, digDepth);
    }
}