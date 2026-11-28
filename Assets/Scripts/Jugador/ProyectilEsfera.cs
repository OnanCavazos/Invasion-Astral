
using UnityEngine;

[DisallowMultipleComponent]
public class ProyectilEsfera : MonoBehaviour
{
    private Transform dueño;
    private Vector3 direccion;
    private float velocidad;
    private float daño;
    private float radio;
    private LayerMask capasImpacto;

    private bool iniciado;
    private float tiempoVida = 5f;

    private readonly RaycastHit[] impactos =
        new RaycastHit[32];

    public bool mostrarDiagnostico = false;

    public void Inicializar(
        Transform propietario,
        Vector3 rumbo,
        float rapidez,
        float dañoAtaque,
        float radioEsfera,
        LayerMask capas)
    {
        dueño = propietario;

        // Garantizar una direccion valida.
        if (rumbo.sqrMagnitude < 0.0001f)
        {
            rumbo = dueño != null
                ? dueño.forward
                : Vector3.forward;
        }

        direccion = rumbo.normalized;

        // Evitar velocidades invalidas.
        velocidad = rapidez > 0f ? rapidez : 20f;

        daño = dañoAtaque;
        radio = Mathf.Max(0.01f, radioEsfera);
        capasImpacto = capas;

        iniciado = true;
        enabled = true;

        tiempoVida = 5f;

        Destroy(gameObject, tiempoVida);

        if (mostrarDiagnostico)
        {
            Debug.Log(
                $"Proyectil iniciado | " +
                $"Velocidad: {velocidad} | " +
                $"Direccion: {direccion}"
            );
        }
    }

    void Update()
    {
        if (!iniciado)
            return;

        if (Time.timeScale <= 0f)
            return;

        float distancia =
            velocidad * Time.deltaTime;

        if (distancia <= 0f)
            return;

        Vector3 origen = transform.position;

        int cantidad = Physics.SphereCastNonAlloc(
            origen,
            radio,
            direccion,
            impactos,
            distancia,
            capasImpacto,
            QueryTriggerInteraction.Ignore
        );

        RaycastHit[] resultados = impactos;

        if (cantidad == impactos.Length)
        {
            resultados = Physics.SphereCastAll(
                origen,
                radio,
                direccion,
                distancia,
                capasImpacto,
                QueryTriggerInteraction.Ignore
            );

            cantidad = resultados.Length;
        }

        bool encontrado = false;
        RaycastHit cercano = default;

        for (int i = 0; i < cantidad; i++)
        {
            RaycastHit impacto = resultados[i];

            if (impacto.collider == null)
                continue;

            // Ignorar al propietario.
            if (dueño != null &&
                impacto.collider.transform.IsChildOf(dueño))
            {
                continue;
            }

            // Ignorar otros proyectiles.
            if (impacto.collider
                .GetComponentInParent<ProyectilEsfera>() != null)
            {
                continue;
            }

            if (impacto.collider
                .GetComponentInParent<ProyectilEnemigo>() != null)
            {
                continue;
            }

            if (!encontrado ||
                impacto.distance < cercano.distance)
            {
                cercano = impacto;
                encontrado = true;
            }
        }

        if (encontrado)
        {
            VidaEnemigo enemigo =
                cercano.collider
                .GetComponentInParent<VidaEnemigo>();

            if (mostrarDiagnostico)
            {
                Debug.Log(
                    "Proyectil impacto con: " +
                    cercano.collider.name
                );
            }

            if (enemigo != null)
                enemigo.RecibirDaño(daño);

            iniciado = false;

            Destroy(gameObject);
            return;
        }

        // Desplazamiento del proyectil.
        transform.position =
            origen + direccion * distancia;
    }
}

