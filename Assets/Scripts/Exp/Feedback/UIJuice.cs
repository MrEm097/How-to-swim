using System.Collections;
using UnityEngine;

public class UIJuice : MonoBehaviour
{
    private RectTransform rt;
    private Vector2 basePos;
    private Coroutine shakeRoutine;
    private Coroutine popRoutine;

    public float baseScale = 1f;   // НОВОЕ (рядом с полями)

    void Update()                  // НОВОЕ
    {
        if (popRoutine == null) rt.localScale = Vector3.one * baseScale;
    }

    void Awake()
    {
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;   // запоминаем, куда вернуться
    }

    // Тряска: случайное смещение + покачивание, затухает
    public void Shake(float strength = 15f, float duration = 0.35f)
    {
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine(strength, duration));
    }

    IEnumerator ShakeRoutine(float strength, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float fade = 1f - t / duration;   // 1 -> 0

            rt.anchoredPosition = basePos + Random.insideUnitCircle * strength * fade;
            float angle = Mathf.Sin(t * 50f) * strength * 0.3f * fade;
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }
        rt.anchoredPosition = basePos;
        rt.localRotation = Quaternion.identity;
    }

    // Подпрыгивание: увеличивается, потом пружинит туда-обратно
    public void Pop(float amount = 0.2f, float duration = 0.35f)
    {
        if (popRoutine != null) StopCoroutine(popRoutine);
        popRoutine = StartCoroutine(PopRoutine(amount, duration));
    }

    IEnumerator PopRoutine(float amount, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = t / duration;   // 0 -> 1
            float scale = baseScale * (1f + amount * Mathf.Sin(k * Mathf.PI * 3f) * (1f - k));
            rt.localScale = Vector3.one * scale;
            yield return null;
        }
        rt.localScale = Vector3.one * baseScale;
        popRoutine = null;
    }
}