
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class BotonTactil : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Eventos")]
    public UnityEvent alPresionar;
    public UnityEvent alSoltar;

    public bool Presionado { get; private set; }

    private bool pulsacionPendiente;
    private int dedoActivo = int.MinValue;

    public void OnPointerDown(PointerEventData evento)
    {
        if (dedoActivo != int.MinValue)
            return;

        dedoActivo = evento.pointerId;
        Presionado = true;
        pulsacionPendiente = true;

        alPresionar?.Invoke();
    }

    public void OnPointerUp(PointerEventData evento)
    {
        if (evento.pointerId != dedoActivo)
            return;

        dedoActivo = int.MinValue;
        Presionado = false;

        alSoltar?.Invoke();
    }

    public bool ConsumirPulsacion()
    {
        bool resultado = pulsacionPendiente;
        pulsacionPendiente = false;

        return resultado;
    }

    private void OnDisable()
    {
        dedoActivo = int.MinValue;
        Presionado = false;
        pulsacionPendiente = false;
    }
}
