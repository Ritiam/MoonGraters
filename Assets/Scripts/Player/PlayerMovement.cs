using UnityEngine;

// First-person movement with real physics (Rigidbody) and low gravity.
// Handles walking, jumping, gravity and turning the body left/right with the mouse.
// Goes on the player prefab. Add it to NetworkPlayer's "Owner Only Components".
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Walking")]
    [SerializeField] private float walkSpeed = 5f;
    [Tooltip("How fast you speed up and slow down on the ground (m/s per second).")]
    [SerializeField] private float groundAcceleration = 30f;
    [Tooltip("How much you can steer in the air (m/s per second). Lower = floatier, more momentum.")]
    [SerializeField] private float airAcceleration = 6f;
    [Tooltip("Steepest slope you can stand on without sliding, in degrees.")]
    [SerializeField] private float maxSlopeAngle = 45f;

    [Header("Jumping and gravity")]
    [Tooltip("Gravity strength in m/s^2. Earth is 9.81, the real Moon is 1.62.")]
    [SerializeField] private float gravity = 4.5f;
    [Tooltip("Jump height in metres. The jump speed is calculated from this and gravity.")]
    [SerializeField] private float jumpHeight = 2.5f;
    [SerializeField] private float maxFallSpeed = 20f;
    [Tooltip("You can still jump this many seconds after walking off an edge.")]
    [SerializeField] private float coyoteTime = 0.12f;
    [Tooltip("A jump pressed this many seconds before landing still counts.")]
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("Looking")]
    [Tooltip("Degrees turned per unit of mouse movement. Also used by CameraController for up/down.")]
    [SerializeField] private float lookSensitivity = 0.1f;

    [Header("Ground check")]
    [Tooltip("Layers that count as ground.")]
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private float groundCheckDistance = 0.15f;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private PlayerInputReader input;

    private float yaw;
    private float timeSinceGrounded = float.MaxValue;
    private float timeSinceJumpPressed = float.MaxValue;
    private Vector3 groundNormal = Vector3.up;

    public bool IsGrounded { get; private set; }
    public Vector3 Velocity => rb.linearVelocity;
    public float LookSensitivity => lookSensitivity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        input = GetComponent<PlayerInputReader>();

        // Rigidbody setup for a player character.
        rb.useGravity = false;                                  // we apply our own low gravity
        rb.freezeRotation = true;                               // don't tip over
        rb.interpolation = RigidbodyInterpolation.Interpolate;  // smooth first-person camera
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // No friction, so we don't stick to walls. Our code handles speeding up and stopping.
        capsule.material = new PhysicsMaterial("Player (no friction)")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Minimum
        };
    }

    private void OnEnable()
    {
        yaw = transform.eulerAngles.y;
    }

    // Input is read every frame so nothing is missed.
    private void Update()
    {
        yaw += input.Look.x * lookSensitivity;

        if (input.ConsumeJump())
        {
            timeSinceJumpPressed = 0f;
        }
    }

    // Physics runs at a fixed rate.
    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        // Turn the body left/right.
        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        // Ground check and timers.
        IsGrounded = CheckGrounded(out groundNormal);
        timeSinceGrounded = IsGrounded ? 0f : timeSinceGrounded + dt;
        timeSinceJumpPressed += dt;

        // Walking: work out the velocity we want, then push towards it.
        Vector2 move = Vector2.ClampMagnitude(input.Move, 1f);
        Vector3 wishDirection = transform.right * move.x + transform.forward * move.y;
        if (IsGrounded)
        {
            // Walk along the slope instead of into it.
            wishDirection = Vector3.ProjectOnPlane(wishDirection, groundNormal).normalized * wishDirection.magnitude;
        }

        Vector3 velocity = rb.linearVelocity;
        Vector3 currentPlanar = IsGrounded ? Vector3.ProjectOnPlane(velocity, groundNormal) : new Vector3(velocity.x, 0f, velocity.z);
        Vector3 targetPlanar = wishDirection * walkSpeed;

        float acceleration = IsGrounded ? groundAcceleration : airAcceleration;
        Vector3 change = Vector3.ClampMagnitude(targetPlanar - currentPlanar, acceleration * dt);
        rb.AddForce(change, ForceMode.VelocityChange);

        // Gravity. On walkable ground, pull into the slope instead of down, so we don't slide when standing still.
        Vector3 gravityDirection = IsGrounded ? -groundNormal : Vector3.down;
        rb.AddForce(gravityDirection * gravity, ForceMode.Acceleration);

        // Jumping, with coyote time and jump buffering.
        if (timeSinceJumpPressed <= jumpBufferTime && timeSinceGrounded <= coyoteTime)
        {
            velocity = rb.linearVelocity;
            velocity.y = Mathf.Sqrt(2f * gravity * jumpHeight);
            rb.linearVelocity = velocity;

            timeSinceJumpPressed = float.MaxValue;
            timeSinceGrounded = float.MaxValue;
            IsGrounded = false;
        }

        // Limit fall speed.
        velocity = rb.linearVelocity;
        if (velocity.y < -maxFallSpeed)
        {
            velocity.y = -maxFallSpeed;
            rb.linearVelocity = velocity;
        }
    }

    // A short sphere cast down from the bottom of the capsule.
    // Only counts as ground if the slope is walkable.
    private bool CheckGrounded(out Vector3 normal)
    {
        normal = Vector3.up;

        float radius = capsule.radius * 0.9f;
        Vector3 bottomSphere = transform.position + capsule.center + Vector3.down * (capsule.height * 0.5f - capsule.radius);
        Vector3 origin = bottomSphere + Vector3.up * 0.05f;

        if (Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit,
                               groundCheckDistance + 0.05f, groundLayers, QueryTriggerInteraction.Ignore))
        {
            if (Vector3.Angle(hit.normal, Vector3.up) <= maxSlopeAngle)
            {
                normal = hit.normal;
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        CapsuleCollider c = capsule != null ? capsule : GetComponent<CapsuleCollider>();
        if (c == null) return;

        Vector3 bottomSphere = transform.position + c.center + Vector3.down * (c.height * 0.5f - c.radius);
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(bottomSphere + Vector3.down * groundCheckDistance, c.radius * 0.9f);
    }
}