
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity = 5f;
    public float sprintAdittion = 3.5f;

    [Header("Salto")]
    public float jumpForce = 18f;
    public float jumpTime = 0.85f;
    public float gravity = 9.8f;
    public KeyCode teclaSalto = KeyCode.Space;

    [Header("Animaciones")]
    public Animator animator;
    public float suavizadoAnimacion = 0.1f;

    [Header("Controles tactiles")]
    public JoystickVirtual joystick;
    public BotonTactil botonSaltar;
    public BotonTactil botonCorrer;

    private CharacterController cc;

    private float jumpElapsedTime;
    private bool isJumping;
    private bool isSprinting;
    private bool isCrouching;

    private float inputHorizontal;
    private float inputVertical;

    private bool saltoSolicitado;

    public void SolicitarSalto()
    {
        if (Time.timeScale > 0f)
            saltoSolicitado = true;
    }

    public void ReiniciarEstadoMovimiento()
    {
        inputHorizontal = 0f;
        inputVertical = 0f;
        saltoSolicitado = false;

        isJumping = false;
        isSprinting = false;
        isCrouching = false;
        jumpElapsedTime = 0f;

        if (animator != null)
            animator.SetFloat("Velocidad", 0f);
    }

    void Start()
    {
        cc = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;
    }

    void Update()
    {
        bool saltoTactil =
            botonSaltar != null &&
            botonSaltar.ConsumirPulsacion();

        if (Time.timeScale == 0f ||
            cc == null || !cc.enabled)
        {
            saltoSolicitado = false;
            return;
        }

        // Teclado
        Vector2 entrada = new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        );

        // Joystick tactil
        if (joystick != null &&
            joystick.Direccion.sqrMagnitude > 0.01f)
        {
            entrada = joystick.Direccion;
        }

        entrada = Vector2.ClampMagnitude(entrada, 1f);

        inputHorizontal = entrada.x;
        inputVertical = entrada.y;

        bool inputJump =
            Input.GetKeyDown(teclaSalto) ||
            saltoSolicitado ||
            saltoTactil;

        saltoSolicitado = false;

        bool inputSprint =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetAxis("Fire3") > 0.5f ||
            (botonCorrer != null && botonCorrer.Presionado);

        bool inputCrouch =
            Input.GetKeyDown(KeyCode.LeftControl) ||
            Input.GetKeyDown(KeyCode.JoystickButton1);

        if (inputCrouch)
            isCrouching = !isCrouching;

        isSprinting =
            entrada.magnitude > 0.1f && inputSprint;

        // Animaciones
        if (animator != null)
        {
            animator.SetFloat(
                "Velocidad",
                entrada.magnitude,
                suavizadoAnimacion,
                Time.deltaTime
            );
        }

        // Salto
        if (inputJump && cc.isGrounded)
        {
            isJumping = true;
            jumpElapsedTime = 0f;
        }

        HeadHittingDetect();
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0f ||
            cc == null ||
            !cc.enabled ||
            !cc.gameObject.activeInHierarchy)
            return;

        float velocidadActual = velocity;

        if (isSprinting)
            velocidadActual += sprintAdittion;

        if (isCrouching)
            velocidadActual = velocity * 0.5f;

        float dt = Time.fixedDeltaTime;

        float directionX =
            inputHorizontal * velocidadActual * dt;

        float directionZ =
            inputVertical * velocidadActual * dt;

        float directionY = 0f;

        if (isJumping)
        {
            directionY = Mathf.SmoothStep(
                jumpForce,
                jumpForce * 0.30f,
                jumpElapsedTime / Mathf.Max(jumpTime, 0.01f)
            ) * dt;

            jumpElapsedTime += dt;

            if (jumpElapsedTime >= jumpTime)
            {
                isJumping = false;
                jumpElapsedTime = 0f;
            }
        }

        directionY -= gravity * dt;

        Camera camara = Camera.main;

        if (camara == null)
            return;

        Vector3 forward = camara.transform.forward;
        Vector3 right = camara.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 horizontalDirection =
            forward * directionZ +
            right * directionX;

        if (horizontalDirection.sqrMagnitude > 0.000001f)
        {
            Quaternion rotation =
                Quaternion.LookRotation(horizontalDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                0.15f
            );
        }

        Vector3 movement =
            horizontalDirection +
            Vector3.up * directionY;

        cc.Move(movement);
    }

    void HeadHittingDetect()
    {
        if (!isJumping)
            return;

        Vector3 ccCenter =
            transform.TransformPoint(cc.center);

        float distancia =
            cc.height * Mathf.Abs(transform.lossyScale.y)
            * 0.55f;

        if (Physics.Raycast(
            ccCenter,
            Vector3.up,
            distancia,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            jumpElapsedTime = 0f;
            isJumping = false;
        }
    }

    void OnDisable()
    {
        ReiniciarEstadoMovimiento();
    }
}
