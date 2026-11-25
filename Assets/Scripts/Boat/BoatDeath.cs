using UnityEngine;
using System.Collections;

public class BoatDeath : MonoBehaviour
{
    public GameObject gameOverPanel;        // панель, которая появится после гибели
    public MonoBehaviour[] disableOnDeath;  // скрипты, которые надо выключить (управление, стрельба)
    public float sinkTime = 2f;
    public float extraRotation = 70f;       // на сколько градусов лодка довернётся
    public float endScale = 0.5f;           // до какого размера уменьшится
    public Color endColor = new Color(0.2f, 0.4f, 0.6f, 0f);   // синеет и исчезает

    public void Sink() { StartCoroutine(SinkRoutine()); }

    IEnumerator SinkRoutine()
    {
        foreach (MonoBehaviour s in disableOnDeath) s.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb) rb.simulated = false;   // физика выключена: акулы больше не толкают и не кусают

        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
        Quaternion startRot = transform.rotation;
        Vector3 startScale = transform.localScale;
        Color startColor = sprite ? sprite.color : Color.white;

        for (float t = 0f; t < sinkTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / sinkTime);
            transform.rotation = startRot * Quaternion.Euler(0f, 0f, extraRotation * k);
            transform.localScale = startScale * Mathf.Lerp(1f, endScale, k);
            if (sprite) sprite.color = Color.Lerp(startColor, endColor, k);
            yield return null;
        }

        gameOverPanel.SetActive(true);
    }
}