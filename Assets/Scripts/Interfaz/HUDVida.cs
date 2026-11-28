using UnityEngine;
using TMPro;

public class HUDVida : MonoBehaviour
{
    [Header("Referencias")]
    public VidaJugador vidaJugador;
    public TMP_Text textoVida;

    void Start()
    {
        if (vidaJugador == null || textoVida == null)
        {
            Debug.LogError(
                "HUDVida: asigna Vida Jugador y Texto Vida en el Inspector.",
                this
            );

            enabled = false;
            return;
        }

        ActualizarTexto();
    }

    void Update()
    {
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        if (vidaJugador == null)
            return;

        int actual = Mathf.CeilToInt(vidaJugador.VidaActual);
        int maxima = Mathf.CeilToInt(vidaJugador.vidaMaxima);

        textoVida.text = $"Vida: {actual} / {maxima}";
    }
}