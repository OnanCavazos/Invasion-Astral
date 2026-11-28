
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Controles de PC")]
    public bool clickToMoveCamera = false;
    public bool canZoom = true;
    public float sensitivity = 5f;

    [Header("Limites de camara")]
    public Vector2 cameraLimit =
        new Vector2(-45f, 40f);

    [Header("Referencias")]
    public Transform player;
    public Camera camara;

    [Header("Configuracion AR")]
    public bool modoAR = false;

    [Header("Distancia y altura")]
    public float distanciaCamara = 50f;
    public float alturaCamara = 20f;
    public float inclinacionInicial = 10f;
    public float suavizadoSeguimiento = 12f;

    [Header("Controles tactiles")]
    public ZonaCamaraTactil zonaCamara;
    public float sensibilidadTactil = 0.15f;

    private float rotacionHorizontal;
    private float rotacionVertical;

    void Start()
    {
        if (player == null)
        {
            GameObject jugador =
                GameObject.FindWithTag("Player");

            if (jugador != null)
                player = jugador.transform;
        }

        if (camara == null)
            camara = GetComponentInChildren<Camera>();

        if (player == null || camara == null)
        {
            Debug.LogError(
                "Asigna el jugador y la camara.",
                this
            );

            enabled = false;
            return;
        }

        rotacionHorizontal = transform.eulerAngles.y;
        rotacionVertical = -inclinacionInicial;

        if (modoAR)
        {
            Transform padreCamara =
                camara.transform.parent;

            if (padreCamara != null &&
                padreCamara != transform)
            {
                padreCamara.localPosition =
                    Vector3.zero;

                padreCamara.localRotation =
                    Quaternion.identity;
            }

            camara.transform.localRotation =
                Quaternion.identity;

            camara.transform.localPosition =
                new Vector3(0f, 0f, -distanciaCamara);
        }

        transform.position =
            player.position +
            Vector3.up * alturaCamara;

        transform.rotation = Quaternion.Euler(
            -rotacionVertical,
            rotacionHorizontal,
            0f
        );

        if (!Application.isMobilePlatform &&
            zonaCamara == null &&
            !clickToMoveCamera)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void LateUpdate()
    {
        Vector2 movimientoTactil = Vector2.zero;

        if (zonaCamara != null)
        {
            movimientoTactil =
                zonaCamara.ObtenerMovimiento();
        }

        if (Time.timeScale == 0f ||
            player == null ||
            camara == null)
            return;

        // Movimiento tactil
        rotacionHorizontal +=
            movimientoTactil.x * sensibilidadTactil;

        rotacionVertical +=
            movimientoTactil.y * sensibilidadTactil;

        // Movimiento con raton
        if (!Application.isMobilePlatform &&
            zonaCamara == null)
        {
            if (!clickToMoveCamera ||
                Input.GetMouseButton(1))
            {
                rotacionHorizontal +=
                    Input.GetAxis("Mouse X")
                    * sensitivity;

                rotacionVertical +=
                    Input.GetAxis("Mouse Y")
                    * sensitivity;
            }

            if (canZoom && !modoAR)
            {
                camara.fieldOfView = Mathf.Clamp(
                    camara.fieldOfView -
                    Input.GetAxis("Mouse ScrollWheel")
                    * sensitivity * 2f,
                    25f,
                    90f
                );
            }
        }

        // Limitar rotacion vertical
        rotacionVertical = Mathf.Clamp(
            rotacionVertical,
            cameraLimit.x,
            cameraLimit.y
        );

        // Seguir al jugador
        Vector3 posicionObjetivo =
            player.position +
            Vector3.up * alturaCamara;

        float suavizado =
            1f - Mathf.Exp(
                -suavizadoSeguimiento * Time.deltaTime
            );

        transform.position = Vector3.Lerp(
            transform.position,
            posicionObjetivo,
            suavizado
        );

        // Rotar alrededor del jugador
        transform.rotation = Quaternion.Euler(
            -rotacionVertical,
            rotacionHorizontal,
            0f
        );

        // Mantener distancia fija en AR
        if (modoAR)
        {
            Transform padreCamara =
                camara.transform.parent;

            if (padreCamara != null &&
                padreCamara != transform)
            {
                padreCamara.localPosition =
                    Vector3.zero;

                padreCamara.localRotation =
                    Quaternion.identity;
            }

            camara.transform.localPosition =
                new Vector3(0f, 0f, -distanciaCamara);

            camara.transform.localRotation =
                Quaternion.identity;
        }
    }
}
