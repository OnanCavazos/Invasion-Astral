using UnityEngine;

public class ZonaVacio : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        ReaparecerEnInicio personaje =
            other.GetComponentInParent<ReaparecerEnInicio>();

        if (personaje != null)
            personaje.Reaparecer();
    }
}
