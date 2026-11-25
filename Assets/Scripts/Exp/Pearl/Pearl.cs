using UnityEngine;
using System.Collections;

public class Pearl : MonoBehaviour
{
    public float jumpTime = 0.5f;
    public float jumpScale = 1.6f;       // насколько «подпрыгивает»
    public GameObject ripplePrefab;      // кольцо на воде, можно оставить пустым
    public int rippleCount = 3;
    public float rippleDelay = 0.25f;    // пауза между волнами
    public float bobSpeed = 2f;
    public float bobAmount = 0.08f;      // покачивание размера
    public float wobbleAngle = 10f;      // покачивание поворота

    Vector3 baseScale;
    bool landed;
    float offset;

    IEnumerator Start()
    {
        baseScale = transform.localScale;
        offset = Random.value * 10f;     // чтобы несколько жемчужин качались не синхронно

        for (float t = 0f; t < jumpTime; t += Time.deltaTime)
        {
            float arc = Mathf.Sin(t / jumpTime * Mathf.PI);   // 0 → 1 → 0
            transform.localScale = baseScale * (1f + (jumpScale - 1f) * arc);
            yield return null;
        }

        transform.localScale = baseScale;
        landed = true;

        if (ripplePrefab)
        {
            for (int i = 0; i < rippleCount; i++)
            {
                Instantiate(ripplePrefab, transform.position, Quaternion.identity);
                yield return new WaitForSeconds(rippleDelay);
            }
        }
    }

    void Update()
    {
        if (!landed) return;
        float time = Time.time + offset;
        transform.localScale = baseScale * (1f + Mathf.Sin(time * bobSpeed) * bobAmount);
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * bobSpeed * 0.7f) * wobbleAngle);
    }
}