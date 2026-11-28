
using UnityEngine;

public class ProyectilEnemigo : MonoBehaviour
{
    private Transform dueño;
    private Vector3 direccion;
    private float velocidad;
    private float daño;
    private float radio;
    private LayerMask capasImpacto;
    private bool iniciado;

    private readonly RaycastHit[] impactos =
        new RaycastHit[32];

    public void Inicializar(
        Transform propietario,
        Vector3 rumbo,
        float rapidez,
        float dañoAtaque,
        float radioBola,
        float duracion,
        LayerMask capas)
    {
        if (rumbo.sqrMagnitude < 0.000001f ||
            rapidez <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        dueño = propietario;
        direccion = rumbo.normalized;
        velocidad = rapidez;
        daño = dañoAtaque;
        radio = Mathf.Max(0.01f, radioBola);
        capasImpacto = capas;

        iniciado = true;

        Destroy(gameObject, Mathf.Max(0.1f, duracion));
    }

    void Update()
    {
        if (!iniciado || Time.timeScale == 0f)
            return;

        float paso = velocidad * Time.deltaTime;

        if (paso <= 0f)
            return;

        int cantidad = Physics.SphereCastNonAlloc(
            transform.position,
            radio,
            direccion,
            impactos,
            paso,
            capasImpacto,
            QueryTriggerInteraction.Ignore
        );

        RaycastHit[] resultados = impactos;

        if (cantidad == impactos.Length)
        {
            resultados = Physics.SphereCastAll(
                transform.position,
                radio,
                direccion,
                paso,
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

            if (dueño != null &&
                impacto.collider.transform.IsChildOf(dueño))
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
            VidaJugador jugador =
                cercano.collider
                .GetComponentInParent<VidaJugador>();

            if (jugador != null)
                jugador.RecibirDaño(daño);

            iniciado = false;

            Destroy(gameObject);
            return;
        }

        transform.position += direccion * paso;
    }
}
