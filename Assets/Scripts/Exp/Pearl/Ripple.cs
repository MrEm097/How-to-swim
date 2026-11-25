using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class Ripple : MonoBehaviour
{
    public float startRadius = 0.1f;
    public float endRadius = 0.6f;
    public float lifeTime = 0.9f;
    public int points = 40;          // из скольких отрезков состоит окружность

    IEnumerator Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        line.loop = true;
        line.useWorldSpace = false;
        line.positionCount = points;
        Color c = line.startColor;

        for (float t = 0f; t < lifeTime; t += Time.deltaTime)
        {
            float k = t / lifeTime;
            float radius = Mathf.Lerp(startRadius, endRadius, 1f - (1f - k) * (1f - k));   // быстро в начале, потом замедляется

            for (int i = 0; i < points; i++)
            {
                float a = i * Mathf.PI * 2f / points;
                line.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * radius);
            }

            Color faded = new Color(c.r, c.g, c.b, c.a * (1f - k));
            line.startColor = faded;
            line.endColor = faded;
            yield return null;
        }
        Destroy(gameObject);
    }
}