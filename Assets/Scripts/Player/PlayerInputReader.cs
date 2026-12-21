using System;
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

    // True while a menu like the shop is open: no moving, looking or digging, and the cursor is free.
    public bool MenuOpen { get; private set; }

    // Interact or Cancel was pressed while a menu is open.
    public event Action CloseMenuPressed;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Jump.performed += OnJump;
        controls.Player.Interact.performed += OnInteract;
        controls.Player.Cancel.performed += OnCancel;

        SetCursorFree(false);
    }

    private void OnDisable()
    {
        controls.Player.Jump.performed -= OnJump;
        controls.Player.Interact.performed -= OnInteract;
        controls.Player.Cancel.performed -= OnCancel;
        controls.Player.Disable();

        // Reset everything so nothing stays "held" while disabled.
        Move = Vector2.zero;
        Look = Vector2.zero;
        DigHeld = false;
        jumpQueued = false;
        interactQueued = false;
        MenuOpen = false;

        SetCursorFree(true);
    }

    private void OnDestroy()
    {
        controls?.Dispose();
    }

    private void Update()
    {
        if (MenuOpen) return;   // values were cleared when the menu opened

        Move = controls.Player.Move.ReadValue<Vector2>();
        Look = controls.Player.Look.ReadValue<Vector2>();
        DigHeld = controls.Player.Dig.IsPressed();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (!MenuOpen) jumpQueued = true;
    }

    // In a menu, Interact closes it instead.
    private void OnInteract(InputAction.CallbackContext context)
    {
        if (MenuOpen) CloseMenuPressed?.Invoke();
        else interactQueued = true;
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        if (MenuOpen) CloseMenuPressed?.Invoke();
    }

    // Called by menus (the shop). Frees the cursor and pauses moving, looking, digging and jumping.
    public void SetMenuOpen(bool open)
    {
        MenuOpen = open;
        Move = Vector2.zero;
        Look = Vector2.zero;
        DigHeld = false;
        jumpQueued = false;
        interactQueued = false;
        SetCursorFree(open);
    }

    private void SetCursorFree(bool free)
    {
        if (!lockCursor) return;
        Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = free;
    }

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