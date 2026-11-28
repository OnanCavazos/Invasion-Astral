using UnityEngine;

public class VidaEnemigo : MonoBehaviour
{
    public float vidaMaxima = 100f;

    public float VidaActual { get; private set; }
    public bool EstaMuerto { get; private set; }

    void Awake()
    {
        VidaActual = vidaMaxima;
        EstaMuerto = false;
    }

    public void RecibirDaño(float daño)
    {
        if (EstaMuerto)
            return;

        VidaActual = Mathf.Max(0f, VidaActual - daño);

        Debug.Log($"{name}: vida restante {VidaActual}");

        if (VidaActual <= 0f)
        {
            EstaMuerto = true;
            Destroy(gameObject);
        }
    }
}