using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    private PlayerInput playerInput;

    [SerializeField] private GameObject followCam;

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float gravity = -9.8f;

    [SerializeField] private float cameraRotateSpeed = 25f;
    [SerializeField] private bool shouldFaceMoveDirection = true;

    [Header("Speed Blending")]
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float deceleration = 12f;
    [SerializeField] private float animDampTime = 0.1f;


    private PlayerNoise noise;

    private float currentSpeed = 0f;
    private bool isRunning = false;
    private Animator anim;

    private CharacterController controller;
    private Vector3 moveInput;
    private Vector3 velocity;

    private readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        noise = GetComponent<PlayerNoise>();
        playerInput = GetComponent<PlayerInput>();
    }
    public override void OnNetworkSpawn()
    {

        base.OnNetworkSpawn();
        if (!IsOwner) return;

        playerInput.enabled = true;
        followCam.SetActive(true);
        cameraTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        Cursor.lockState = CursorLockMode.None;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;

        moveInput = context.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;

        if (context.performed)
        {
            isRunning = true;
        } else if (context.canceled)
        {
            isRunning = false;
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        float targetSpeed = 0f;

        if (moveInput.sqrMagnitude > 0.01f)
        {
            targetSpeed = isRunning ? runSpeed : walkSpeed;
        }

        float rate = targetSpeed > currentSpeed ? acceleration : deceleration;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.deltaTime);
        if (noise != null) noise.UpdateNoise(currentSpeed, walkSpeed);

        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;
        controller.Move(moveDirection * currentSpeed * Time.deltaTime);

        if(shouldFaceMoveDirection && moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, cameraRotateSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        anim.SetFloat(SpeedHash, currentSpeed, animDampTime, Time.deltaTime);
    }
}
