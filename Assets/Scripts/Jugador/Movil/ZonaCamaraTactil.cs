
using UnityEngine;
using UnityEngine.EventSystems;

public class ZonaCamaraTactil : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IDragHandler
{
    [Header("Configuracion")]
    public float sensibilidad = 1f;

    private Vector2 movimiento;
    private int dedoActivo = int.MinValue;

    public void OnPointerDown(PointerEventData evento)
    {
        if (dedoActivo != int.MinValue)
            return;

        dedoActivo = evento.pointerId;
        movimiento = Vector2.zero;
    }

    public void OnDrag(PointerEventData evento)
    {
        if (evento.pointerId != dedoActivo)
            return;

        movimiento += evento.delta * sensibilidad;
    }

    public void OnPointerUp(PointerEventData evento)
    {
        if (evento.pointerId != dedoActivo)
            return;

        dedoActivo = int.MinValue;
    }

    public Vector2 ObtenerMovimiento()
    {
        Vector2 resultado = movimiento;
        movimiento = Vector2.zero;

        return resultado;
    }

    private void OnDisable()
    {
        dedoActivo = int.MinValue;
        movimiento = Vector2.zero;
    }
}

