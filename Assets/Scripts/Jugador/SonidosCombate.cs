using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonidosCombate : MonoBehaviour
{
    [Header("Sonidos")]
    public AudioClip sonidoProyectil;
    public AudioClip sonidoEspadazo;
    public AudioClip sonidoGolpe;

    [Range(0f, 1f)]
    public float volumen = 0.7f;

    private AudioSource fuente;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();

        if (fuente == null)
            fuente = gameObject.AddComponent<AudioSource>();

        fuente.playOnAwake = false;
        fuente.loop = false;
        fuente.spatialBlend = 0f;
        fuente.priority = 128;
        fuente.pitch = 1f;
    }

    public void ReproducirProyectil()
    {
        Reproducir(sonidoProyectil);
    }

    public void ReproducirEspadazo()
    {
        Reproducir(sonidoEspadazo);
    }

    public void ReproducirGolpe()
    {
        Reproducir(sonidoGolpe);
    }

    private void Reproducir(AudioClip clip)
    {
        if (clip == null ||
            fuente == null ||
            Time.timeScale == 0f)
        {
            return;
        }

        fuente.PlayOneShot(clip, volumen);
    }
}
