using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    public float vidaMaxima = 100f;

    public float VidaActual { get; private set; }
    public bool EstaMuerto => VidaActual <= 0f;

    void Awake()
    {
        VidaActual = vidaMaxima;
    }

    public void RecibirDaño(float daño)
    {
        if (EstaMuerto)
            return;

        VidaActual = Mathf.Max(0f, VidaActual - daño);

        Debug.Log($"Vida del jugador: {VidaActual}");

        if (EstaMuerto)
        {
            Debug.Log("Game Over");

            ThirdPersonController movimiento =
                GetComponent<ThirdPersonController>();

            if (movimiento != null)
                movimiento.enabled = false;

            AtaquesJugador ataques = GetComponent<AtaquesJugador>();

            if (ataques != null)
                ataques.enabled = false;
        }
    }
}