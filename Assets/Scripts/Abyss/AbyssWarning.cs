using UnityEngine;

public class AbyssWarning : MonoBehaviour
{
    public UIJuice hpBar;              // сюда HPBar
    public float warnDistance = 6f;    // с какого расстояния до края начинается тревога
    public float maxGrow = 0.6f;       // на сколько вырастет полоска у самой кромки
    public float maxShake = 12f;       // сила тряски у кромки

    Abyss abyss;
    Transform boat;
    Health boatHealth;

    void Start()
    {
        abyss = GetComponent<Abyss>();
        GameObject b = GameObject.FindGameObjectWithTag("Player");
        boat = b.transform;
        boatHealth = b.GetComponent<Health>();
    }

    void Update()
    {
        float t = 0f;
        if (boatHealth.Current > 0)
        {
            float dist = Vector2.Distance(boat.position, abyss.Center);
            t = Mathf.InverseLerp(abyss.Radius - warnDistance, abyss.Radius - abyss.deathMargin, dist);
        }
        hpBar.baseScale = 1f + maxGrow * t;
        if (t > 0f) hpBar.Shake(maxShake * t, 0.1f);
    }
}