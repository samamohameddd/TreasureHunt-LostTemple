using UnityEngine;

/// <summary>
/// Third-person character movement using a CharacterController.
/// ATTACH TO: Player (needs CharacterController). Reference: cameraTransform (Main Camera).
/// WASD moves relative to the camera, Space jumps, the model smoothly turns to face the movement direction.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float turnSmoothTime = 0.1f;
    public float jumpHeight = 1.6f;
    public float gravity = -20f;
    public Transform cameraTransform;

    [Header("Safety")]
    public float fallResetHeight = -15f;   // If the player somehow falls out of the world, respawn

    public bool IsMoving { get; private set; }
    public bool IsGrounded { get { return controller.isGrounded; } }

    private CharacterController controller;
    private float verticalVelocity;
    private float turnVelocity;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;
        startRotation = transform.rotation;
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        bool canControl = GameManager.Instance == null || GameManager.Instance.IsPlaying;

        // 1) Read keyboard input (W/S = vertical axis, A/D = horizontal axis)
        Vector3 input = Vector3.zero;
        if (canControl)
        {
            input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (input.sqrMagnitude > 1f) input.Normalize();
        }
        IsMoving = input.sqrMagnitude > 0.01f;

        // 2) Convert input to a world direction relative to the camera, and turn the model smoothly
        Vector3 horizontalMove = Vector3.zero;
        if (IsMoving && cameraTransform != null)
        {
            float targetAngle = Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            horizontalMove = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward * moveSpeed;
        }

        // 3) Gravity and jumping
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (canControl && controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalVelocity += gravity * Time.deltaTime;

        // 4) Move (CharacterController handles collisions with walls and ground)
        Vector3 velocity = horizontalMove;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (transform.position.y < fallResetHeight) Respawn();
    }

    private void Respawn()
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(startPosition, startRotation);
        controller.enabled = true;
        verticalVelocity = 0f;
    }
}
