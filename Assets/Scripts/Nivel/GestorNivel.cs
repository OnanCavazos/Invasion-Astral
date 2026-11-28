
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorNivel : MonoBehaviour
{
    [Header("Enemigos que debes derrotar")]
    public VidaEnemigo[] enemigos;

    [Header("Jugador")]
    public VidaJugador jugador;

    [Header("Interfaz")]
    public TMP_Text textoResultado;
    public GameObject controlesAndroid;
    public GameObject botonReintentar;

    [Header("Camara")]
    public CameraController controlCamara;

    [Header("Progresion")]
    public string siguienteEscena;
    public float esperaVictoria = 3f;

    [Header("Reintentar")]
    public KeyCode teclaReintentar = KeyCode.R;

    private bool terminado;
    private bool perdio;
    private bool cargando;
    private int totalInicial;

    public bool Terminado => terminado;

    void Start()
    {
        Time.timeScale = 1f;

        if (textoResultado != null)
            textoResultado.text = "";

        if (botonReintentar != null)
            botonReintentar.SetActive(false);

        if (controlesAndroid != null)
            controlesAndroid.SetActive(true);

        if (jugador == null)
        {
            Debug.LogError(
                "Asigna VidaJugador en GestorNivel.",
                this
            );

            enabled = false;
            return;
        }

        if (enemigos != null)
        {
            foreach (VidaEnemigo enemigo in enemigos)
            {
                if (enemigo != null)
                    totalInicial++;
            }
        }

        if (totalInicial == 0)
        {
            Debug.LogError(
                "Asigna los enemigos de esta escena.",
                this
            );

            enabled = false;
        }
    }

    void Update()
    {
        if (perdio)
        {
            if (!cargando &&
                Input.GetKeyDown(teclaReintentar))
            {
                ReintentarNivel();
            }

            return;
        }

        if (terminado || Time.timeScale == 0f)
            return;

        if (jugador == null || jugador.EstaMuerto)
        {
            PerderNivel();
            return;
        }

        int restantes = 0;

        foreach (VidaEnemigo enemigo in enemigos)
        {
            if (enemigo != null && !enemigo.EstaMuerto)
                restantes++;
        }

        if (restantes == 0)
        {
            terminado = true;
            StartCoroutine(CompletarNivel());
        }
    }

    void PerderNivel()
    {
        terminado = true;
        perdio = true;

        bool tieneBoton = botonReintentar != null;

        MostrarResultado(
            Application.isMobilePlatform && tieneBoton
                ? "Has perdido"
                : $"Has perdido\nPresiona {teclaReintentar} para reintentar"
        );

        BloquearJugador();

        if (botonReintentar != null)
            botonReintentar.SetActive(true);

        Time.timeScale = 0f;
    }

    void BloquearJugador()
    {
        if (jugador != null)
        {
            ThirdPersonController movimiento =
                jugador.GetComponent<ThirdPersonController>();

            if (movimiento != null)
                movimiento.enabled = false;

            AtaquesJugador ataques =
                jugador.GetComponent<AtaquesJugador>();

            if (ataques != null)
                ataques.enabled = false;
        }

        if (controlCamara != null)
            controlCamara.enabled = false;

        if (controlesAndroid != null)
            controlesAndroid.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReintentarNivel()
    {
        if (!perdio || cargando)
            return;

        string rutaEscena =
            SceneManager.GetActiveScene().path;

        if (!Application.CanStreamedLevelBeLoaded(rutaEscena))
        {
            MostrarResultado(
                "No se pudo reiniciar.\n" +
                "Agrega esta escena a la Scene List."
            );

            return;
        }

        cargando = true;
        Time.timeScale = 1f;

        SceneManager.LoadSceneAsync(rutaEscena);
    }

    IEnumerator CompletarNivel()
    {
        bool ultimoNivel =
            string.IsNullOrWhiteSpace(siguienteEscena);

        MostrarResultado(
            ultimoNivel
                ? "¡Has completado el juego!"
                : "¡Nivel completado!"
        );

        BloquearJugador();

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(
            esperaVictoria
        );

        if (ultimoNivel)
            yield break;

        if (!Application.CanStreamedLevelBeLoaded(
            siguienteEscena))
        {
            Debug.LogError(
                $"No se puede cargar '{siguienteEscena}'.",
                this
            );

            MostrarResultado(
                "Nivel completado.\n" +
                "Revisa la siguiente escena en Build Profiles."
            );

            yield break;
        }

        cargando = true;
        Time.timeScale = 1f;

        SceneManager.LoadSceneAsync(siguienteEscena);
    }

    void MostrarResultado(string mensaje)
    {
        Debug.Log(mensaje);

        if (textoResultado != null)
            textoResultado.text = mensaje;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
