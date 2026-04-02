using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player Controller für Unity 6 + Cinemachine 3.x
/// Behavior: Send Messages  |  Default Map: Player
///
/// Third Person: Kamera dreht sich über ThirdPersonCamera.cs,
///               Spieler dreht sich zur Bewegungsrichtung
/// </summary>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed    = 5f;
    [SerializeField] private float jumpHeight   = 1.2f;
    [SerializeField] private float gravity      = -15f;
    [SerializeField] private float groundCheckDistance = 0.05f;
    [SerializeField] private LayerMask groundLayers    = ~0;

    [Header("Third Person")]
    [SerializeField] private float rotationSpeed    = 10f;
    [SerializeField] private Transform followCamera;         // Main Camera / CinemachineBrain
    [SerializeField] private ThirdPersonCamera thirdPersonCamera;

    // Components
    private CharacterController _controller;

    // Input state
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private bool    _jumpPressed;

    // Physics
    private float _verticalVelocity;
    private bool  _isGrounded;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();

        followCamera ??= Camera.main?.transform;
    }

    // ── Input Callbacks (Send Messages) ──────────────────────────────────────

    private void OnMove(InputValue value) => _moveInput = value.Get<Vector2>();
    private void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();

    private void OnJump(InputValue value)
    {
        if (value.isPressed) _jumpPressed = true;
    }

    private void OnAttack(InputValue value)
    {
        if (value.isPressed) Debug.Log("Attack!");
        // TODO: Angriffs-Logik
    }

    private void OnInteract(InputValue value)
    {
        if (value.isPressed) Debug.Log("Interact!");
        // TODO: Interaktions-Logik
    }

    // ── Update ───────────────────────────────────────────────────────────────

    private void Update()
    {
        GroundCheck();
        HandleGravity();
        HandleJump();
        HandleMovement();
        thirdPersonCamera?.UpdateLook(_lookInput);
    }

    private void GroundCheck()
    {
        _isGrounded = Physics.CheckSphere(
            transform.position + Vector3.up * groundCheckDistance,
            _controller.radius + 0.01f,
            groundLayers,
            QueryTriggerInteraction.Ignore);
    }

    private void HandleGravity()
    {
        if (_isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;

        _verticalVelocity += gravity * Time.deltaTime;
    }

    private void HandleJump()
    {
        if (_jumpPressed && _isGrounded)
            _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        _jumpPressed = false;
    }

    // Bewegung kamera-relativ, Spieler dreht zur Bewegungsrichtung
    private void HandleMovement()
    {
        Vector3 camForward = followCamera != null ? followCamera.forward : transform.forward;
        Vector3 camRight   = followCamera != null ? followCamera.right   : transform.right;
        camForward.y = 0f;
        camRight.y   = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camRight * _moveInput.x + camForward * _moveInput.y;
        _controller.Move((move * moveSpeed + Vector3.up * _verticalVelocity) * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation  = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!TryGetComponent<CharacterController>(out var cc)) return;
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(
            transform.position + Vector3.up * groundCheckDistance,
            cc.radius + 0.01f);
    }
}
