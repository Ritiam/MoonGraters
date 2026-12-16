using UnityEngine;

// First-person camera: tilts the view up and down.
// Left/right turning is done by PlayerMovement on the body, so it stays synced over the network.
// Goes on the camera object, a child of the player at eye height (about 1.6 m).
public class CameraController : MonoBehaviour
{
    [SerializeField] private float minPitch = -85f;
    [SerializeField] private float maxPitch = 85f;
    [SerializeField] private bool invertY = false;

    private PlayerInputReader input;
    private PlayerMovement movement;
    private float pitch;

    // Current up/down angle. Can be synced later to tilt the head and arms for other players.
    public float Pitch => pitch;

    private void Awake()
    {
        input = GetComponentInParent<PlayerInputReader>();
        movement = GetComponentInParent<PlayerMovement>();

        if (input == null || movement == null)
        {
            Debug.LogError("CameraController: Needs PlayerInputReader and PlayerMovement on a parent object.");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        pitch = 0f;
        transform.localRotation = Quaternion.identity;
    }

    private void LateUpdate()
    {
        float lookY = input.Look.y * movement.LookSensitivity;
        pitch += invertY ? lookY : -lookY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}