using UnityEngine;
using System.Collections;

public class Abyss : MonoBehaviour
{
    public float startRadius = 20f;   // радиус безопасного моря
    public float shrinkBy = 3.5f;     // на сколько сужается за уровень
    public float shrinkTime = 2f;
    public float pullZone = 3f;       // с какого расстояния до края начинает тянуть
    public float pullForce = 5f;      // сила притяжения у самого края (тяга лодки = 12)
    public float deathMargin = 0.4f;  // как близко к кромке лодка тонет

    [Header("Уход барьера после победы")]
    public float retreatRadius = 45f; // до какого радиуса барьер расширяется (должен уйти за экран)
    public float retreatTime = 4f;    // за сколько секунд

    public float Radius { get; private set; }
    public Vector2 Center => transform.position;

    Rigidbody2D boatRb;
    Health boatHealth;

    float checkTimer;
    bool retreating;   // барьер уходит: притяжение и гибель выключены
    bool bossMode;     // идёт бой с боссом: бездна лодку не топит (держит её SpiralPull)

    void Update()
    {
        if (retreating) return;

        checkTimer -= Time.deltaTime;
        if (checkTimer > 0) return;
        checkTimer = 0.2f;
        SinkEnemies();
    }

    void SinkEnemies()
    {
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Health h = e.GetComponentInParent<Health>();
            if (h == null || h.Current <= 0) continue;
            if (Vector2.Distance(h.transform.position, Center) > Radius - deathMargin)
            {
                h.dropPrefab = null;      // жемчужина не падает в пропасть, её было бы не достать
                h.TakeDamage(9999f);      // дальше сработает твой EnemyDeath, акула тонет
            }
        }
    }

    void Start()
    {
        Radius = startRadius;
        GameObject boat = GameObject.FindGameObjectWithTag("Player");
        boatRb = boat.GetComponent<Rigidbody2D>();
        boatHealth = boat.GetComponent<Health>();
    }

    public void Shrink() { StartCoroutine(ShrinkRoutine()); }

    IEnumerator ShrinkRoutine()
    {
        float from = Radius, to = Radius - shrinkBy;
        for (float t = 0; t < shrinkTime; t += Time.deltaTime)
        {
            Radius = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t / shrinkTime));
            yield return null;
        }
        Radius = to;
    }

    // Вызывает BossFight, когда начинается бой: бездна больше не топит лодку
    public void BossMode()
    {
        bossMode = true;
    }

    // Повесь на BossFight -> On Abyss Retreat
    public void Retreat()
    {
        if (retreating) return;
        retreating = true;
        StopAllCoroutines(); // на случай, если ещё шло сужение
        StartCoroutine(RetreatRoutine());
    }

    IEnumerator RetreatRoutine()
    {
        float from = Radius;
        for (float t = 0; t < retreatTime; t += Time.deltaTime)
        {
            Radius = Mathf.Lerp(from, retreatRadius, Mathf.SmoothStep(0, 1, t / retreatTime));
            yield return null;
        }
        Radius = retreatRadius;
    }

    void FixedUpdate()
    {
        if (retreating || bossMode) return;    // барьер уходит или идёт босс: лодку не тянет и не топит
        if (boatHealth.Current <= 0) return;   // лодка уже тонет

        Vector2 fromCenter = boatRb.position - Center;
        float dist = fromCenter.magnitude;
        float edge = Radius - pullZone;

        if (dist > edge)   // слабое притяжение, растёт к краю
        {
            float t = Mathf.Clamp01((dist - edge) / pullZone);
            boatRb.AddForce(fromCenter.normalized * pullForce * t * t);
        }

        if (dist > Radius - deathMargin)   // дошла до кромки: тонет
            boatHealth.TakeDamage(9999f);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Application.isPlaying ? Radius : startRadius);
    }
}