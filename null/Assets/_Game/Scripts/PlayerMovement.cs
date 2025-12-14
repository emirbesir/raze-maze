using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private Transform cameraTransform;

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float minVerticalAngle = -90f;
    [SerializeField] private float maxVerticalAngle = 90f;

    [SerializeField] private AudioClip walkSound;
    [SerializeField] private Animator handAnimator;

    private bool currentlyWalkingSoundPlaying = false;
    private CharacterController controller;
    private Vector3 velocity;
    private bool movementEnabled = true;
    private bool cameraEnabled = true;
    private float verticalRotation = 0f;

    public float MoveSpeed => moveSpeed;
    public float JumpHeight => jumpHeight;

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        GameEvents.OnPauseStateChanged += HandlePauseStateChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnPauseStateChanged -= HandlePauseStateChanged;
    }

    private void HandlePauseStateChanged(object sender, bool isPaused)
    {
        SetMovementEnabled(!isPaused);
        cameraEnabled = !isPaused;
        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        if (cameraTransform == null) return;

        HandleCamera();
        HandleMovement();
        HandleGravity();
        HandleJump();
    }

    private void HandleCamera()
    {
        if (!cameraEnabled) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Horizontal rotation - rotate the player body
        transform.Rotate(Vector3.up * mouseX);

        // Vertical rotation - rotate the camera
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, minVerticalAngle, maxVerticalAngle);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    private void HandleMovement()
    {
        if (!movementEnabled) return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = (forward * vertical + right * horizontal).normalized * moveSpeed;
        controller.Move(move * Time.deltaTime);

        if (move.magnitude > 0.1f)
        {
            if (!currentlyWalkingSoundPlaying && walkSound != null)
            {
                AudioManager.Instance.PlayLoopingSFX(walkSound, transform);
                currentlyWalkingSoundPlaying = true;
                handAnimator.SetBool("IsWalking", true);
            }
        }
        else
        {
            if (currentlyWalkingSoundPlaying)
            {
                AudioManager.Instance.StopLoopingSFX(walkSound, transform);
                currentlyWalkingSoundPlaying = false;
                handAnimator.SetBool("IsWalking", false);
            }
        }
    }

    private void HandleGravity()
    {
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleJump()
    {
        if (!movementEnabled) return;

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    public void SetJumpHeight(float newJumpHeight)
    {
        jumpHeight = newJumpHeight;
    }
}
