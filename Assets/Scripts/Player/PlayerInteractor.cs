using System;
using Unity.Netcode;
using UnityEngine;

// Finds the interactable you're aiming at and sends the request when you press Interact.
// Owner-only.
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform viewCamera;
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private float lookDistance = 4f;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] private float checkInterval = 0.1f;

    private PlayerCarry carry;
    private PlayerInputReader input;
    private readonly Collider[] nearby = new Collider[32];
    private float timer;

    public Interactable Focused { get; private set; }
    public event Action<Interactable> FocusChanged;

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        carry = GetComponent<PlayerCarry>();
    }

    private void OnDisable()
    {
        SetFocus(null);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            timer = 0f;
            SetFocus(input.MenuOpen ? null : FindFocus());   // no prompt while a menu is open
        }

        if (input.ConsumeInteract())
        {
            if (Focused != null) Focused.Interact();
            else if (carry.CarriedCount > 0) carry.RequestDropRpc();   // nothing aimed at: drop the top one
        }
    }

    private Interactable FindFocus()
    {
        ulong myId = NetworkManager.Singleton.LocalClientId;

        // Look ray stops at whatever it hits, so you can't target through walls.
        Vector3 rayStart = viewCamera.position;
        Vector3 rayDir = viewCamera.forward;
        float rayLength = lookDistance;
        if (Physics.Raycast(rayStart, rayDir, out RaycastHit hit, lookDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            rayLength = hit.distance;
        }

        int count = Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, nearby,
                                                  interactableLayers, QueryTriggerInteraction.Collide);

        Interactable best = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            if (!Interactable.ByCollider.TryGetValue(nearby[i], out Interactable candidate)) continue;
            if (!candidate.CanInteract(myId)) continue;

            float distance = DistanceToRay(candidate.transform.position, rayStart, rayDir, rayLength);
            if (distance > candidate.InteractRadius || distance >= bestDistance) continue;

            best = candidate;
            bestDistance = distance;
        }
        return best;
    }

    private static float DistanceToRay(Vector3 point, Vector3 start, Vector3 dir, float length)
    {
        float along = Mathf.Clamp(Vector3.Dot(point - start, dir), 0f, length);
        return (point - (start + dir * along)).magnitude;
    }

    private void SetFocus(Interactable newFocus)
    {
        if (newFocus == Focused) return;
        Focused = newFocus;
        FocusChanged?.Invoke(Focused);
    }
}