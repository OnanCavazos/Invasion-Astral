

using UnityEngine;
using UnityEngine.SceneManagement;

public class AdministradorMenu : MonoBehaviour
{
    [Header("Paneles del menú")]
    public GameObject panelPrincipal;
    public GameObject panelNiveles;
    public GameObject panelCreditos;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarMenuPrincipal();
    }

    public void MostrarMenuPrincipal()
    {
        CambiarPanel(panelPrincipal);
    }

    public void MostrarSelectorNiveles()
    {
        CambiarPanel(panelNiveles);
    }

    public void MostrarCreditos()
    {
        CambiarPanel(panelCreditos);
    }

    public void OcultarCreditos()
    {
        MostrarMenuPrincipal();
    }

    private void CambiarPanel(GameObject panel)
    {
        if (panelPrincipal != null)
            panelPrincipal.SetActive(panel == panelPrincipal);

        if (panelNiveles != null)
            panelNiveles.SetActive(panel == panelNiveles);

        if (panelCreditos != null)
            panelCreditos.SetActive(panel == panelCreditos);
    }

    public void Jugar()
    {
        MostrarSelectorNiveles();
    }

    public void CargarNivel(int numeroNivel)
    {
        if (numeroNivel < 1 || numeroNivel > 5)
        {
            Debug.LogWarning("Nivel no válido");
            return;
        }

        string escena = "Nivel " + numeroNivel + " AR";

        if (!Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError("No existe la escena: " + escena);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(escena);
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
