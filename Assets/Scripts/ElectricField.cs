using System.Collections.Generic;
using UnityEngine;

public class ElectricField : MonoBehaviour
{
    public float radius = 2.5f;
    public float damage = 1f;
    public float tick = 0.5f;                                   // как часто бьёт током
    public Color color = new Color(0.4f, 0.9f, 1f, 1f);

    const int Points = 48;
    LineRenderer[] rings;
    float[,] jitter;
    Health myHealth;
    float damageTimer, jitterTimer;

    void Start()
    {
        myHealth = GetComponent<Health>();
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        Material mat = new Material(Shader.Find("Sprites/Default"));

        rings = new LineRenderer[2];
        jitter = new float[rings.Length, Points];
        for (int i = 0; i < rings.Length; i++)
        {
            GameObject go = new GameObject("ElectricRing" + i);
            go.transform.SetParent(transform, false);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.material = mat;
            lr.loop = true;
            lr.useWorldSpace = true;
            lr.positionCount = Points;
            lr.startWidth = lr.endWidth = (i == 0) ? 0.08f : 0.04f;
            if (sr) { lr.sortingLayerID = sr.sortingLayerID; lr.sortingOrder = sr.sortingOrder + 1; }
            rings[i] = lr;
        }
    }

    void Update()
    {
        bool alive = myHealth == null || myHealth.Current > 0;
        foreach (LineRenderer lr in rings) lr.enabled = alive;
        if (!alive) return;

        // --- урон ---
        damageTimer += Time.deltaTime;
        if (damageTimer >= tick) { damageTimer = 0f; Zap(); }

        // --- картинка: кольцо «трещит», разряды перескакивают ~16 раз в секунду ---
        jitterTimer -= Time.deltaTime;
        bool refresh = jitterTimer <= 0f;
        if (refresh) jitterTimer = 0.06f;

        float r0 = radius * (1f + 0.04f * Mathf.Sin(Time.time * 8f));
        Vector3 c = transform.position;

        for (int i = 0; i < rings.Length; i++)
        {
            if (refresh)
            {
                for (int k = 0; k < Points; k++) jitter[i, k] = Random.Range(-0.18f, 0.18f);
                Color col = Color.Lerp(color, Color.white, Random.value * 0.7f);
                col.a = Random.Range(0.6f, 1f);
                rings[i].startColor = rings[i].endColor = col;
            }
            for (int k = 0; k < Points; k++)
            {
                float a = k / (float)Points * Mathf.PI * 2f;
                float r = r0 + jitter[i, k];
                rings[i].SetPosition(k, c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r);
            }
        }
    }

    void Zap()
    {
        HashSet<Health> hit = new HashSet<Health>();
        foreach (Collider2D col in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            if (!col.CompareTag("Enemy")) continue;
            Health h = col.GetComponentInParent<Health>();
            if (h == null || h.Current <= 0 || !hit.Add(h)) continue;
            h.TakeDamage(damage);
        }
    }
}