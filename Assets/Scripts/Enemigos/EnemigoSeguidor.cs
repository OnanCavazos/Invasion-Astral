using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemigoSeguidor : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform jugador;

    [Header("Movimiento")]
    public float velocidad = 3f;
    public float velocidadGiro = 180f;
    public float distanciaDetenerse = 1.5f;
    public float gravedad = 20f;

    [Header("Ataque")]
    public float alcanceAtaque = 2f;
    public float daño = 10f;
    public float tiempoEntreAtaques = 1f;

    private CharacterController controlador;
    private VidaJugador vidaJugador;
    private float velocidadVertical;
    private float siguienteAtaque;

    void Start()
    {
        controlador = GetComponent<CharacterController>();

        if (jugador == null)
        {
            GameObject objetivo = GameObject.FindGameObjectWithTag("Player");

            if (objetivo != null)
                jugador = objetivo.transform;
        }

        if (jugador == null)
        {
            Debug.LogError("El enemigo no encontró al jugador.", this);
            enabled = false;
            return;
        }

        vidaJugador = jugador.GetComponentInParent<VidaJugador>();

        if (vidaJugador == null)
        {
            Debug.LogError(
                "El objetivo necesita el componente VidaJugador.",
                this
            );

            enabled = false;
        }
    }

    void Update()
    {
        Vector3 movimiento = Vector3.zero;

        if (jugador != null &&
            vidaJugador != null &&
            !vidaJugador.EstaMuerto)
        {
            Vector3 diferencia = jugador.position - transform.position;
            diferencia.y = 0f;

            float distancia = diferencia.magnitude;

            if (distancia > 0.01f)
            {
                Vector3 direccion = diferencia / distancia;

                Quaternion giroObjetivo = Quaternion.LookRotation(direccion);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    giroObjetivo,
                    velocidadGiro * Time.deltaTime
                );

                float distanciaDisponible = Mathf.Max(
                    0f,
                    distancia - distanciaDetenerse
                );

                float paso = Mathf.Min(
                    velocidad * Time.deltaTime,
                    distanciaDisponible
                );

                movimiento = direccion * paso;
            }
        }

        if (controlador.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -2f;

        velocidadVertical -= gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical * Time.deltaTime;

        controlador.Move(movimiento);

        IntentarAtacar();
    }

    void IntentarAtacar()
    {
        if (jugador == null ||
            vidaJugador == null ||
            vidaJugador.EstaMuerto)
        {
            return;
        }

        float distancia = Vector3.Distance(
            transform.position,
            jugador.position
        );

        if (distancia <= alcanceAtaque &&
            Time.time >= siguienteAtaque)
        {
            siguienteAtaque = Time.time + tiempoEntreAtaques;

            vidaJugador.RecibirDaño(daño);
            GetComponent<SonidosCombate>()?.ReproducirGolpe();
        }
    }
    public void ReiniciarCaida()
    {
        velocidadVertical = 0f;
    }
}
