
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemigoDisparador : MonoBehaviour
{
    [Header("Referencias")]
    public VidaJugador jugador;
    public Transform puntoDisparo;
    public Transform objetivoDisparo;
    public Material materialBola;

    [Header("Deteccion")]
    public float distanciaDisparo = 15f;
    public float velocidadGiro = 180f;

    [Header("Proyectiles")]
    public float velocidadBola = 6f;
    public float radioBola = 0.2f;
    public float dañoBola = 10f;
    public float intervaloDisparo = 1.5f;
    public float duracionBola = 8f;
    public LayerMask capasImpacto = ~0;

    [Header("Protecciones")]
    [Min(0.5f)]
    public float intervaloMinimo = 1f;

    [Min(1)]
    public int maximoProyectiles = 6;

    public bool mostrarDiagnostico = false;

    private double siguienteDisparo;
    private int ultimoFrameDisparo = -1;

    private CharacterController controladorJugador;
    private VidaEnemigo vidaEnemigo;
    private SonidosCombate sonidos;

    private readonly List<GameObject> proyectilesActivos =
        new List<GameObject>();

    private float IntervaloSeguro =>
        Mathf.Max(0.5f, intervaloMinimo, intervaloDisparo);

    void Start()
    {
        if (jugador == null)
        {
            GameObject objetivo =
                GameObject.FindGameObjectWithTag("Player");

            if (objetivo != null)
                jugador = objetivo.GetComponent<VidaJugador>();
        }

        if (jugador == null ||
            puntoDisparo == null ||
            materialBola == null)
        {
            Debug.LogError(
                "EnemigoDisparador: faltan referencias.",
                this
            );

            enabled = false;
            return;
        }

        controladorJugador =
            jugador.GetComponent<CharacterController>();

        vidaEnemigo =
            GetComponentInParent<VidaEnemigo>();

        sonidos = GetComponent<SonidosCombate>();

        siguienteDisparo =
            Time.timeAsDouble + IntervaloSeguro;
    }

    void Update()
    {
        // No disparar durante la pausa.
        if (Time.timeScale <= 0f)
            return;

        // No disparar si el jugador ha muerto.
        if (jugador == null || jugador.EstaMuerto)
            return;

        // No disparar si el enemigo ha muerto.
        if (vidaEnemigo != null && vidaEnemigo.EstaMuerto)
            return;

        Vector3 objetivo = ObtenerPuntoObjetivo();

        float distancia = Vector3.Distance(
            puntoDisparo.position,
            objetivo
        );

        if (distancia > distanciaDisparo)
            return;

        // Girar hacia el jugador.
        Vector3 haciaJugador =
            objetivo - transform.position;

        haciaJugador.y = 0f;

        if (haciaJugador.sqrMagnitude > 0.001f)
        {
            Quaternion rotacion =
                Quaternion.LookRotation(haciaJugador);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                rotacion,
                velocidadGiro * Time.deltaTime
            );
        }

        // Comprobar el intervalo.
        if (Time.timeAsDouble < siguienteDisparo)
            return;

        // Actualizar el temporizador antes de disparar.
        siguienteDisparo =
            Time.timeAsDouble + IntervaloSeguro;

        // Impedir varios disparos en el mismo fotograma.
        if (ultimoFrameDisparo == Time.frameCount)
            return;

        // Eliminar referencias de proyectiles destruidos.
        LimpiarProyectiles();

        // Limitar la cantidad de proyectiles simultaneos.
        if (proyectilesActivos.Count >=
            Mathf.Max(1, maximoProyectiles))
        {
            return;
        }

        ultimoFrameDisparo = Time.frameCount;

        Disparar(objetivo);
    }

    Vector3 ObtenerPuntoObjetivo()
    {
        if (objetivoDisparo != null)
            return objetivoDisparo.position;

        if (controladorJugador != null)
            return controladorJugador.bounds.center;

        return jugador.transform.position;
    }

    void LimpiarProyectiles()
    {
        for (int i = proyectilesActivos.Count - 1;
             i >= 0;
             i--)
        {
            if (proyectilesActivos[i] == null)
                proyectilesActivos.RemoveAt(i);
        }
    }

    void Disparar(Vector3 objetivo)
    {
        Vector3 direccion =
            objetivo - puntoDisparo.position;

        if (direccion.sqrMagnitude < 0.001f)
            return;

        direccion.Normalize();

        float radioSeguro =
            Mathf.Max(0.01f, radioBola);

        GameObject bola =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

        bola.name = "Bola enemiga - " + gameObject.name;

        bola.transform.position = puntoDisparo.position;

        bola.transform.localScale =
            Vector3.one * radioSeguro * 2f;

        Collider colliderBola =
            bola.GetComponent<Collider>();

        if (colliderBola != null)
        {
            colliderBola.enabled = false;
            Destroy(colliderBola);
        }

        bola.GetComponent<Renderer>().sharedMaterial =
            materialBola;

        ProyectilEnemigo proyectil =
            bola.AddComponent<ProyectilEnemigo>();

        proyectil.Inicializar(
            transform,
            direccion,
            Mathf.Max(0.1f, velocidadBola),
            dañoBola,
            radioSeguro,
            Mathf.Max(0.1f, duracionBola),
            capasImpacto
        );

        proyectilesActivos.Add(bola);

        // Reproducir sonido solamente al crear un disparo.
        sonidos?.ReproducirProyectil();

        if (mostrarDiagnostico)
        {
            Debug.Log(
                $"{gameObject.name} | " +
                $"Proyectiles: {proyectilesActivos.Count} | " +
                $"Intervalo: {IntervaloSeguro} | " +
                $"Tiempo: {Time.timeAsDouble:F2}",
                this
            );
        }
    }
}
