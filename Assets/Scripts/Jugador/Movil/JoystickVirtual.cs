using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickVirtual : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IDragHandler
{
    [Header("Referencias")]
    public RectTransform fondo;
    public RectTransform palanca;

    [Header("Configuracion")]
    [Range(0.1f, 1f)]
    public float rangoMovimiento = 0.8f;

    private Vector2 entrada;
    private int dedoActivo = int.MinValue;

    public float Horizontal => entrada.x;
    public float Vertical => entrada.y;
    public Vector2 Direccion => entrada;

    private void Awake()
    {
        if (fondo == null)
            fondo = GetComponent<RectTransform>();

        ReiniciarJoystick();
    }

    public void OnPointerDown(PointerEventData evento)
    {
        if (dedoActivo != int.MinValue)
            return;

        dedoActivo = evento.pointerId;
        OnDrag(evento);
    }

    public void OnDrag(PointerEventData evento)
    {
        if (evento.pointerId != dedoActivo)
            return;

        if (fondo == null || palanca == null)
            return;

        Vector2 posicion;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            fondo,
            evento.position,
            evento.pressEventCamera,
            out posicion))
        {
            posicion -= fondo.rect.center;

            float radio = Mathf.Min(
                fondo.rect.width,
                fondo.rect.height
            ) * 0.5f;

            if (radio <= 0f)
                return;

            entrada = Vector2.ClampMagnitude(
                posicion / radio, 1f
            );

            palanca.anchoredPosition =
                entrada * radio * rangoMovimiento;
        }
    }

    public void OnPointerUp(PointerEventData evento)
    {
        if (evento.pointerId != dedoActivo)
            return;

        ReiniciarJoystick();
    }

    private void OnDisable()
    {
        ReiniciarJoystick();
    }

    private void ReiniciarJoystick()
    {
        entrada = Vector2.zero;
        dedoActivo = int.MinValue;

        if (palanca != null)
            palanca.anchoredPosition = Vector2.zero;
    }
}
