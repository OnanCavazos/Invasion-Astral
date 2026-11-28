using UnityEngine;

public class ReaparecerEnInicio : MonoBehaviour
{
    [Tooltip("Opcional. Si está vacío, usa la posición inicial del objeto.")]
    public Transform puntoReaparicion;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private CharacterController controlador;

    void Awake()
    {
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
        controlador = GetComponent<CharacterController>();
    }

    public void Reaparecer()
    {
        VidaJugador vida = GetComponent<VidaJugador>();

        // Caer al vacío no revive a un jugador que ya murió.
        if (vida != null && vida.EstaMuerto)
            return;

        Vector3 destino = puntoReaparicion != null
            ? puntoReaparicion.position
            : posicionInicial;

        Quaternion giro = puntoReaparicion != null
            ? puntoReaparicion.rotation
            : rotacionInicial;

        bool estabaHabilitado =
            controlador != null && controlador.enabled;

        if (controlador != null)
            controlador.enabled = false;

        transform.SetPositionAndRotation(destino, giro);

        ThirdPersonController jugador =
            GetComponent<ThirdPersonController>();

        if (jugador != null)
            jugador.ReiniciarEstadoMovimiento();

        EnemigoSeguidor enemigo =
            GetComponent<EnemigoSeguidor>();

        if (enemigo != null)
            enemigo.ReiniciarCaida();

        if (controlador != null)
            controlador.enabled = estabaHabilitado;
    }
}
