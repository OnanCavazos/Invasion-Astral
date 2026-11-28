
using UnityEngine;

public class AnimacionesJugador : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void ActualizarMovimiento(float velocidad)
    {
        if (animator == null) return;

        animator.SetFloat("Velocidad", velocidad);
    }

    public void AnimarEspadazo()
    {
        if (animator == null) return;

        animator.SetTrigger("AtacarEspada");
    }

    public void AnimarProyectil()
    {
        if (animator == null) return;

        animator.SetTrigger("AtacarDistancia");
    }
}

