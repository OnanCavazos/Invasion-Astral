
using UnityEngine;

public class ProyectilJefe : MonoBehaviour
{
    private Vector3 direccion;
    private float velocidad;
    private float daño;
    private GameObject dueño;
    private bool inicializado;

    public void Inicializar(
        Vector3 nuevaDireccion,
        float nuevaVelocidad,
        float nuevoDaño,
        float duracion,
        GameObject nuevoDueño
    )
    {
        direccion = nuevaDireccion.normalized;
        velocidad = nuevaVelocidad;
        daño = nuevoDaño;
        dueño = nuevoDueño;
        inicializado = true;

        Destroy(gameObject, duracion);
    }

    private void Update()
    {
        if (!inicializado)
            return;

        transform.position +=
            direccion * velocidad * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (dueño != null &&
            otro.transform.IsChildOf(dueño.transform))
            return;

        VidaJugador jugador =
            otro.GetComponentInParent<VidaJugador>();

        if (jugador != null)
        {
            jugador.RecibirDaño(daño);
            Destroy(gameObject);
            return;
        }

        if (!otro.isTrigger)
            Destroy(gameObject);
    }
}

