using UnityEngine;
using UnityEngine.InputSystem;

// Reads the player's controls and makes them available to other scripts.
// It never moves anything itself
// Add it to NetworkPlayer's "Owner Only Components" so only your own character reads your input.
public class PlayerInputReader : MonoBehaviour
{
    [Tooltip("Lock and hide the mouse cursor while this script is active.")]
    [SerializeField] private bool lockCursor = true;

    private PlayerControls controls;
    private bool jumpQueued;
    private bool interactQueued;

    // Polled values, updated every frame.
    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }
    public bool DigHeld { get; private set; }


    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Jump.performed += OnJump;
        controls.Player.Interact.performed += OnInteract;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDisable()
    {
        controls.Player.Jump.performed -= OnJump;
        controls.Player.Interact.performed -= OnInteract;
        controls.Player.Disable();

        // Reset everything so nothing stays "held" while disabled.
        Move = Vector2.zero;
        Look = Vector2.zero;
        DigHeld = false;
        jumpQueued = false;
        interactQueued = false;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void OnDestroy()
    {
        controls?.Dispose();
    }

    private void Update()
    {
        Move = controls.Player.Move.ReadValue<Vector2>();
        Look = controls.Player.Look.ReadValue<Vector2>();
        DigHeld = controls.Player.Dig.IsPressed();
        
    }

    private void OnJump(InputAction.CallbackContext context) => jumpQueued = true;
    private void OnInteract(InputAction.CallbackContext context) => interactQueued = true;

    // Returns true once per press, then clears it. Call from PlayerMovement.
    public bool ConsumeJump()
    {
        bool pressed = jumpQueued;
        jumpQueued = false;
        return pressed;
    }

    // Returns true once per press, then clears it. For vehicles, the processor, etc.
    public bool ConsumeInteract()
    {
        bool pressed = interactQueued;
        interactQueued = false;
        return pressed;
    }
}