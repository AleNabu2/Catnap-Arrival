using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.5f;
    public float crouchSpeed = 1.8f;
    public float jumpHeight = 1.2f;
    public float gravity = -9.81f;
    public float groundedCheckOffset = 0.1f;

    [Header("Mouse Look")]
    public Transform cameraHolder;              // la cámara hija
    public float mouseSensitivity = 2.2f;
    public float verticalLookLimit = 85f;

    [Header("Crouch")]
    public float standingHeight = 1.8f;
    public float crouchHeight = 1.0f;
    public float crouchTransitionSpeed = 8f;
    public Vector3 cameraStandingLocalPos = new Vector3(0, 1.6f, 0);
    public Vector3 cameraCrouchLocalPos = new Vector3(0, 0.9f, 0);

    [Header("Head Bob")]
    public bool enableHeadBob = true;
    public float headBobFrequency = 10f;
    public float headBobHeight = 0.03f;
    public float headBobSway = 0.02f;

    CharacterController characterController;
    Vector3 velocity;
    float cameraPitch = 0f;
    bool isCrouching = false;
    float currentHeight;
    Vector3 cameraTargetLocalPos;
    float headBobTimer = 0f;
    Vector3 initialCameraLocalPos;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        currentHeight = characterController.height;
        if (cameraHolder == null)
        {
            Debug.LogError("PlayerMovement: asigna cameraHolder (la Main Camera) en el inspector.");
        }
        initialCameraLocalPos = cameraHolder.localPosition;
        cameraTargetLocalPos = cameraHolder.localPosition;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        HandleMouseLook();
        HandleMovement();
        HandleCrouch();
        ApplyGravityAndJump();
        ApplyHeadBob();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotar el cuerpo en Y
        transform.Rotate(Vector3.up * mouseX);

        // Rotar la cámara en X (pitch) y limitar
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -verticalLookLimit, verticalLookLimit);
        cameraHolder.localEulerAngles = new Vector3(cameraPitch, 0f, 0f);
    }

    void HandleMovement()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * inputX + transform.forward * inputZ;
        move.Normalize();

        bool isRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching && inputZ > 0.01f;
        float targetSpeed = isCrouching ? crouchSpeed : (isRunning ? runSpeed : walkSpeed);

        Vector3 horizontalVelocity = move * targetSpeed;
        // preserva la velocidad vertical (gravity/jump)
        Vector3 finalVelocity = horizontalVelocity + new Vector3(0, velocity.y, 0);

        // mueve con CharacterController
        characterController.Move(finalVelocity * Time.deltaTime);
    }

    void ApplyGravityAndJump()
    {
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // pequeño empuje para mantener grounded
        }

        if (Input.GetButtonDown("Jump") && characterController.isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // aplicar gravedad
        velocity.y += gravity * Time.deltaTime;
        // la componente vertical ya se aplica en HandleMovement (se suma a horizontal)
    }

    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            isCrouching = !isCrouching;
        }

        float targetHeight = isCrouching ? crouchHeight : standingHeight;
        // cambiar CharacterController.height suavemente
        currentHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        characterController.height = currentHeight;

        // ajustar center para evitar que se "baje" por el suelo
        Vector3 newCenter = characterController.center;
        newCenter.y = currentHeight / 2f;
        characterController.center = newCenter;

        // cámara local pos
        cameraTargetLocalPos = isCrouching ? cameraCrouchLocalPos : cameraStandingLocalPos;
        cameraHolder.localPosition = Vector3.Lerp(cameraHolder.localPosition, cameraTargetLocalPos, Time.deltaTime * crouchTransitionSpeed);
    }

    void ApplyHeadBob()
    {
        if (!enableHeadBob) return;

        Vector3 horizontalVel = new Vector3(characterController.velocity.x, 0, characterController.velocity.z);
        float speed = horizontalVel.magnitude;

        if (characterController.isGrounded && speed > 0.1f)
        {
            headBobTimer += Time.deltaTime * headBobFrequency;
            float bobOffsetY = Mathf.Sin(headBobTimer) * headBobHeight;
            float bobOffsetX = Mathf.Cos(headBobTimer * 0.5f) * headBobSway;
            Vector3 bobPos = cameraTargetLocalPos + new Vector3(bobOffsetX, bobOffsetY, 0);
            cameraHolder.localPosition = Vector3.Lerp(cameraHolder.localPosition, bobPos, Time.deltaTime * 10f);
        }
        else
        {
            // volver a posición sin bob
            headBobTimer = 0f;
            cameraHolder.localPosition = Vector3.Lerp(cameraHolder.localPosition, cameraTargetLocalPos, Time.deltaTime * 10f);
        }
    }

    // Opcional: en desarrollo puedes desbloquear cursor con Escape
    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
