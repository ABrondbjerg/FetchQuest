using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float turnSpeed = 180f;

    [Header("Jump")]
    [SerializeField] private float jumpSpeed = 6.5f;
    [SerializeField] private float groundCheckRadius = 0.22f;
    [SerializeField] private Transform groundCheck;              // empty child at feet
    [SerializeField] private LayerMask groundLayers = ~0;        // set to "Ground" layer if you want

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;          // auto-uses Camera.main if empty

    private Rigidbody rb;
    private Vector3 input;
    private bool jumpQueued;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        // Movement input (WASD + arrows)
        if (Keyboard.current == null)
        {
            input = Vector3.zero;
            return;
        }

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z -= 1f;

        input = new Vector3(x, 0f, z).normalized;

        // Jump input (Space)
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpQueued = true;
    }

    private void FixedUpdate()
    {
        Vector3 moveDir = GetCameraRelativeMove(input);

        // Move
        Vector3 vel = rb.linearVelocity;
        Vector3 planar = moveDir * moveSpeed;
        rb.linearVelocity = new Vector3(planar.x, vel.y, planar.z);

        // Turn to face movement direction
        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));
        }

        // Jump (only if grounded)
        if (jumpQueued)
        {
            jumpQueued = false;
            if (IsGrounded())
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpSpeed, rb.linearVelocity.z);
            }
        }
    }

    private Vector3 GetCameraRelativeMove(Vector3 rawInput)
    {
        if (cameraTransform == null) return rawInput;

        Vector3 fwd = cameraTransform.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 right = cameraTransform.right; right.y = 0f; right.Normalize();

        Vector3 dir = right * rawInput.x + fwd * rawInput.z;
        if (dir.sqrMagnitude > 1f) dir.Normalize();
        return dir;
    }

    private bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayers, QueryTriggerInteraction.Ignore);
    }
}
