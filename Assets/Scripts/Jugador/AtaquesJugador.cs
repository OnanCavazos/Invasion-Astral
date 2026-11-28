
using System.Collections.Generic;
using UnityEngine;

public class AtaquesJugador : MonoBehaviour
{
    [Header("Controles")]
    public KeyCode teclaProyectil = KeyCode.Q;
    public KeyCode teclaEspadazo = KeyCode.E;

    [Header("Controles tactiles")]
    public BotonTactil botonDisparar;
    public BotonTactil botonEspada;

    [Header("Animaciones")]
    public Animator animator;

    [Header("Punto de ataque")]
    public Transform puntoAtaque;

    [Header("Material visual")]
    public Material materialRojo;

    [Header("Proyectil")]
    public float dañoProyectil = 25f;
    public float velocidadProyectil = 20f;
    public float radioProyectil = 0.2f;
    public float separacionSalida = 0.6f;
    public float esperaProyectil = 0.4f;
    public LayerMask capasImpacto = ~0;

    [Header("Espadazo")]
    public float dañoEspadazo = 40f;
    public float alcanceEspadazo = 2.5f;

    [Range(1f, 180f)]
    public float anguloEspadazo = 120f;

    public float esperaEspadazo = 0.7f;
    public float duracionEstela = 0.2f;
    public float grosorEstela = 0.15f;
    public LayerMask capasEnemigos = ~0;

    private float siguienteProyectil;
    private float siguienteEspadazo;

    private SonidosCombate sonidos;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        sonidos = GetComponent<SonidosCombate>();

        if (puntoAtaque == null || materialRojo == null)
        {
            Debug.LogError(
                "Asigna Punto Ataque y Material Rojo.",
                this
            );

            enabled = false;
        }
    }

    void Update()
    {
        bool disparoTactil =
            botonDisparar != null &&
            botonDisparar.ConsumirPulsacion();

        bool espadaTactil =
            botonEspada != null &&
            botonEspada.ConsumirPulsacion();

        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(teclaProyectil) ||
            disparoTactil)
        {
            SolicitarProyectil();
        }

        if (Input.GetKeyDown(teclaEspadazo) ||
            espadaTactil)
        {
            SolicitarEspadazo();
        }
    }

    public void SolicitarProyectil()
    {
        if (!isActiveAndEnabled ||
            Time.timeScale == 0f ||
            Time.time < siguienteProyectil)
            return;

        siguienteProyectil =
            Time.time + esperaProyectil;

        if (animator != null)
        {
            animator.ResetTrigger("Espadazo");
            animator.SetTrigger("Proyectil");
        }

        LanzarProyectil();
    }

    public void SolicitarEspadazo()
    {
        if (!isActiveAndEnabled ||
            Time.timeScale == 0f ||
            Time.time < siguienteEspadazo)
            return;

        siguienteEspadazo =
            Time.time + esperaEspadazo;

        if (animator != null)
        {
            animator.ResetTrigger("Proyectil");
            animator.SetTrigger("Espadazo");
        }

        DarEspadazo();
    }

    
void LanzarProyectil()
{
    if (puntoAtaque == null || materialRojo == null)
        return;

    Vector3 direccion = transform.forward.normalized;

    float radioSeguro =
        Mathf.Max(0.01f, radioProyectil);

    float velocidadSegura =
        velocidadProyectil > 0f
            ? velocidadProyectil
            : 20f;

    Vector3 salida =
        puntoAtaque.position +
        direccion * separacionSalida;

    GameObject esfera =
        GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

    esfera.name = "Proyectil del jugador";

    esfera.transform.position = salida;

    esfera.transform.localScale =
        Vector3.one * radioSeguro * 2f;

    Collider colliderEsfera =
        esfera.GetComponent<Collider>();

    if (colliderEsfera != null)
    {
        colliderEsfera.enabled = false;
        Destroy(colliderEsfera);
    }

    esfera.GetComponent<Renderer>().sharedMaterial =
        materialRojo;

    ProyectilEsfera proyectil =
        esfera.AddComponent<ProyectilEsfera>();

    proyectil.Inicializar(
        transform,
        direccion,
        velocidadSegura,
        dañoProyectil,
        radioSeguro,
        capasImpacto
    );

    sonidos?.ReproducirProyectil();
}


    void DarEspadazo()
    {
        sonidos?.ReproducirEspadazo();

        Vector3 origen = puntoAtaque.position;
        Vector3 frente = transform.forward;

        HashSet<VidaEnemigo> golpeados =
            new HashSet<VidaEnemigo>();

        Collider[] encontrados = Physics.OverlapSphere(
            origen,
            alcanceEspadazo,
            capasEnemigos,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider col in encontrados)
        {
            if (col.transform.IsChildOf(transform))
                continue;

            VidaEnemigo enemigo =
                col.GetComponentInParent<VidaEnemigo>();

            if (enemigo == null ||
                golpeados.Contains(enemigo))
                continue;

            Vector3 haciaEnemigo =
                col.bounds.center - origen;

            haciaEnemigo.y = 0f;

            if (haciaEnemigo.sqrMagnitude > 0.001f &&
                Vector3.Angle(frente, haciaEnemigo) >
                anguloEspadazo * 0.5f)
            {
                continue;
            }

            golpeados.Add(enemigo);
            enemigo.RecibirDaño(dañoEspadazo);
        }

        MostrarEstela(origen, frente);
    }

    void MostrarEstela(Vector3 origen, Vector3 frente)
    {
        GameObject efecto =
            new GameObject("Estela roja");

        LineRenderer linea =
            efecto.AddComponent<LineRenderer>();

        linea.sharedMaterial = materialRojo;
        linea.useWorldSpace = true;
        linea.widthMultiplier = grosorEstela;
        linea.numCapVertices = 4;
        linea.startColor = Color.white;
        linea.endColor = Color.white;

        const int puntos = 25;

        Vector3[] posiciones =
            new Vector3[puntos];

        for (int i = 0; i < puntos; i++)
        {
            float progreso =
                i / (float)(puntos - 1);

            float angulo = Mathf.Lerp(
                -anguloEspadazo * 0.5f,
                anguloEspadazo * 0.5f,
                progreso
            );

            Vector3 direccion =
                Quaternion.AngleAxis(
                    angulo,
                    Vector3.up
                ) * frente;

            posiciones[i] =
                origen + direccion * alcanceEspadazo;
        }

        linea.positionCount = puntos;
        linea.SetPositions(posiciones);

        Destroy(efecto, duracionEstela);
    }
}
