using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float gravity = 20f;

    [Header("Camera & Look")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float lookSensitivity = 0.1f;

    private CharacterController characterController;
    private float rotationX;
    private Vector3 moveDirection = Vector3.zero;
    private float verticalVelocity;
    private int cursorLockedFrame = -1;

    public Transform AimSource => cameraTransform;

    // Lets the weapon ignore the click that re-focuses the game view.
    public bool CursorJustLocked => Time.frameCount == cursorLockedFrame;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
        {
            Debug.LogError("PlayerMovement requires a CharacterController on the same GameObject.");
        }

        if (cameraTransform == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>();
            if (childCamera != null)
            {
                cameraTransform = childCamera.transform;
            }
        }

        LockCursor(true);
    }

    void Update()
    {
        if (characterController == null || cameraTransform == null)
        {
            return;
        }

        HandleCursorToggle();
        HandleLook();

        if (MovementAllowed())
        {
            HandleMovementInput();
        }
        else
        {
            moveDirection = Vector3.zero;
        }

        ApplyGravityAndMove();
    }

    private void HandleCursorToggle()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            LockCursor(false);
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor(true);
        }
    }

    private void HandleLook()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        Vector2 lookDelta = mouse.delta.ReadValue() * lookSensitivity;

        rotationX = Mathf.Clamp(rotationX - lookDelta.y, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.Rotate(Vector3.up * lookDelta.x);
    }

    private void HandleMovementInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            moveDirection = Vector3.zero;
            return;
        }

        float moveX = 0f;
        float moveZ = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveX -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveX += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveZ -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveZ += 1f;

        Vector3 move = (transform.right * moveX + transform.forward * moveZ).normalized;
        float currentSpeed = keyboard.leftShiftKey.isPressed ? sprintSpeed : moveSpeed;
        moveDirection = move * currentSpeed;
    }

    private void ApplyGravityAndMove()
    {
        Keyboard keyboard = Keyboard.current;
        bool jumpPressed = keyboard != null && keyboard.spaceKey.wasPressedThisFrame;

        if (characterController.isGrounded)
        {
            verticalVelocity = -1f;

            if (jumpPressed)
            {
                verticalVelocity = jumpForce;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        Vector3 velocity = new Vector3(moveDirection.x, verticalVelocity, moveDirection.z);
        characterController.Move(velocity * Time.deltaTime);
    }

    private void LockCursor(bool locked)
    {
        if (locked && Cursor.lockState != CursorLockMode.Locked)
        {
            cursorLockedFrame = Time.frameCount;
        }

        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private bool MovementAllowed()
    {
        DuelManager duel = DuelManager.Instance;
        return duel == null || duel.AllowsMovement;
    }
}
