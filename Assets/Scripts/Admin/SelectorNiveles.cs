
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectorNiveles : MonoBehaviour
{
    public void CargarNivel(int numeroNivel)
    {
        if (numeroNivel < 1 || numeroNivel > 5)
        {
            Debug.LogWarning("Nivel no válido");
            return;
        }

        string nombreEscena = "Nivel " + numeroNivel + " AR";

        if (Application.CanStreamedLevelBeLoaded(nombreEscena))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nombreEscena);
        }
        else
        {
            Debug.LogError("No se encontró: " + nombreEscena);
        }
    }

    public void VolverMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu Principal");
    }
}

