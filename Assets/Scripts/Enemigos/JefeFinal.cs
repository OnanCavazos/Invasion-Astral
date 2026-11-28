
using System.Collections;
using UnityEngine;

public class JefeFinal : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public Transform puntoDisparo;
    public Material materialProyectil;
    public Material materialLaser;

    [Header("Ataque circular")]
    public int cantidadProyectiles = 12;
    public float intervaloCircular = 3f;
    public float velocidadProyectil = 8f;
    public float dañoProyectil = 10f;
    public float tamañoProyectil = 0.35f;
    public float duracionProyectil = 8f;

    [Header("Láser especial")]
    public float intervaloLaser = 10f;
    public float tiempoAdvertencia = 2f;
    public float duracionLaser = 0.6f;
    public float dañoLaser = 35f;
    public float alcanceLaser = 60f;
    public float grosorAdvertencia = 0.08f;
    public float grosorLaser = 0.8f;
    public LayerMask capasLaser = ~0;

    [Header("Sonidos")]
    public AudioClip sonidoAdvertencia;
    public AudioClip sonidoDisparoLaser;
    public AudioClip sonidoCircular;

    private AudioSource audioSource;
    private bool atacandoLaser;
    private bool jefeActivo = true;

    private void Start()
    {
        if (jugador == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null)
                jugador = obj.transform;
        }

        if (puntoDisparo == null)
            puntoDisparo = transform;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        StartCoroutine(RutinaCircular());
        StartCoroutine(RutinaLaser());
    }

    private IEnumerator RutinaCircular()
    {
        while (jefeActivo)
        {
            yield return new WaitForSeconds(intervaloCircular);

            if (!jefeActivo || atacandoLaser || jugador == null)
                continue;

            DispararCircular();
        }
    }

    private void DispararCircular()
    {
        if (sonidoCircular != null)
            audioSource.PlayOneShot(sonidoCircular);

        int cantidad = Mathf.Max(1, cantidadProyectiles);

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = i * 360f / cantidad;

            Vector3 direccion =
                Quaternion.Euler(0f, angulo, 0f) * Vector3.forward;

            GameObject esfera =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            esfera.name = "Proyectil Jefe";

            esfera.transform.position =
                puntoDisparo.position + direccion * 1.5f;

            esfera.transform.localScale =
                Vector3.one * tamañoProyectil;

            if (materialProyectil != null)
                esfera.GetComponent<Renderer>().sharedMaterial =
                    materialProyectil;

            Collider col = esfera.GetComponent<Collider>();
            col.isTrigger = true;

            Rigidbody rb = esfera.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            ProyectilJefe proyectil =
                esfera.AddComponent<ProyectilJefe>();

            proyectil.Inicializar(
                direccion,
                velocidadProyectil,
                dañoProyectil,
                duracionProyectil,
                gameObject
            );
        }
    }

    private IEnumerator RutinaLaser()
    {
        while (jefeActivo)
        {
            yield return new WaitForSeconds(intervaloLaser);

            if (!jefeActivo || jugador == null)
                continue;

            atacandoLaser = true;

            Vector3 origen = puntoDisparo.position;

            // Apunta una vez y fija la dirección.
            Vector3 direccion =
                (jugador.position + Vector3.up - origen).normalized;

            GameObject aviso = CrearLinea(
                "Advertencia Laser",
                grosorAdvertencia,
                Color.yellow
            );

            LineRenderer lineaAviso =
                aviso.GetComponent<LineRenderer>();

            lineaAviso.SetPosition(0, origen);
            lineaAviso.SetPosition(
                1, origen + direccion * alcanceLaser
            );

            if (sonidoAdvertencia != null)
                audioSource.PlayOneShot(sonidoAdvertencia);

            yield return new WaitForSeconds(tiempoAdvertencia);

            Destroy(aviso);

            if (!jefeActivo)
                yield break;

            if (sonidoDisparoLaser != null)
                audioSource.PlayOneShot(sonidoDisparoLaser);

            GameObject laser = CrearLinea(
                "Laser Jefe",
                grosorLaser,
                Color.red
            );

            LineRenderer lineaLaser =
                laser.GetComponent<LineRenderer>();

            float distancia = alcanceLaser;

            RaycastHit[] impactos = Physics.SphereCastAll(
                origen,
                grosorLaser * 0.5f,
                direccion,
                alcanceLaser,
                capasLaser,
                QueryTriggerInteraction.Ignore
            );

            VidaJugador vidaJugador = null;

            foreach (RaycastHit impacto in impactos)
            {
                if (impacto.collider.transform.IsChildOf(transform))
                    continue;

                VidaJugador vida =
                    impacto.collider.GetComponentInParent<VidaJugador>();

                if (vida != null)
                {
                    if (impacto.distance <= distancia)
                    {
                        vidaJugador = vida;
                        distancia = impacto.distance;
                    }
                }
                else if (impacto.distance < distancia)
                {
                    distancia = impacto.distance;
                    vidaJugador = null;
                }
            }

            lineaLaser.SetPosition(0, origen);
            lineaLaser.SetPosition(
                1, origen + direccion * distancia
            );

            if (vidaJugador != null)
            {
                // Ajustar al nombre real del método
                // de daño en VidaJugador.
                vidaJugador.RecibirDaño(dañoLaser);
            }

            yield return new WaitForSeconds(duracionLaser);

            Destroy(laser);

            atacandoLaser = false;
        }
    }

    private GameObject CrearLinea(
        string nombre,
        float grosor,
        Color color
    )
    {
        GameObject objeto = new GameObject(nombre);

        LineRenderer linea = objeto.AddComponent<LineRenderer>();

        linea.positionCount = 2;
        linea.startWidth = grosor;
        linea.endWidth = grosor;
        linea.useWorldSpace = true;

        linea.startColor = color;
        linea.endColor = color;

        if (materialLaser != null)
            linea.sharedMaterial = materialLaser;
        else
            linea.material = new Material(
                Shader.Find("Sprites/Default")
            );

        return objeto;
    }

    public void DetenerAtaques()
    {
        jefeActivo = false;
        StopAllCoroutines();
        atacandoLaser = false;
    }
}
