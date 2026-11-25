using UnityEngine;
using UnityEngine.EventSystems;

public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverScale = 1.12f;
    [SerializeField] private float wobbleAngle = 6f;

    private bool hovering;
    private float scale = 1f;
    private float scaleVelocity;
    private float wobble;   // 1 сразу после наведения и затухает к 0

    void OnEnable()
    {
        hovering = false;
        scale = 1f;
        scaleVelocity = 0f;
        wobble = 0f;
        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
        wobble = 1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        wobble = 0.5f;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f);

        // пружина: тянет масштаб к цели и слегка перелетает
        float target = hovering ? hoverScale : 1f;
        scaleVelocity += ((target - scale) * 300f - scaleVelocity * 14f) * dt;
        scale += scaleVelocity * dt;
        transform.localScale = Vector3.one * scale;

        // покачивание затухает
        wobble *= Mathf.Exp(-5f * dt);
        float angle = Mathf.Sin(Time.unscaledTime * 20f) * wobbleAngle * wobble;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}