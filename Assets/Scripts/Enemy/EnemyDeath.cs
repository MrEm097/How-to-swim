using UnityEngine;
using System.Collections;

public class EnemyDeath : MonoBehaviour
{
    public GameObject bloodPrefab;
    public MonoBehaviour[] disableOnDeath;   // сюда SharkAI
    public float sinkTime = 1.5f;
    public float endScale = 0.4f;
    public float spin = 90f;                 // немного проворачивается, пока тонет
    public Color endColor = new Color(0.1f, 0.2f, 0.4f, 0f);

    public void Sink() { StartCoroutine(SinkRoutine()); }

    IEnumerator SinkRoutine()
    {
        foreach (MonoBehaviour s in disableOnDeath) s.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb) rb.simulated = false;   // не кусает, не толкает, в неё не попадают

        if (bloodPrefab) Instantiate(bloodPrefab, transform.position, Quaternion.identity);

        SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();
        Color[] startColors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) startColors[i] = sprites[i].color;

        Quaternion startRot = transform.rotation;
        Vector3 startScale = transform.localScale;

        for (float t = 0f; t < sinkTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / sinkTime);
            transform.rotation = startRot * Quaternion.Euler(0f, 0f, spin * k);
            transform.localScale = startScale * Mathf.Lerp(1f, endScale, k);
            for (int i = 0; i < sprites.Length; i++)
                sprites[i].color = Color.Lerp(startColors[i], endColor, k);
            yield return null;
        }
        Destroy(gameObject);
    }
}