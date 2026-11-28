
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Interfaz")]
    public GameObject panelPausa;
    public GameObject controlesAndroid;

    [Header("Estado del nivel")]
    public GestorNivel gestorNivel;

    private bool pausado;

    void Start()
    {
        Time.timeScale = 1f;
        pausado = false;

        if (gestorNivel == null)
            gestorNivel = FindFirstObjectByType<GestorNivel>();

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (controlesAndroid != null)
            controlesAndroid.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            AlternarPausa();
    }

    public void AlternarPausa()
    {
        if (pausado)
            Continuar();
        else
            Pausar();
    }

    public void Pausar()
    {
        if (pausado || Time.timeScale == 0f)
            return;

        if (gestorNivel != null && gestorNivel.Terminado)
            return;

        pausado = true;
        Time.timeScale = 0f;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        if (controlesAndroid != null)
            controlesAndroid.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continuar()
    {
        if (!pausado)
            return;

        if (gestorNivel != null && gestorNivel.Terminado)
            return;

        pausado = false;
        Time.timeScale = 1f;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (controlesAndroid != null)
            controlesAndroid.SetActive(true);

        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void VolverMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu Principal");
    }
}
