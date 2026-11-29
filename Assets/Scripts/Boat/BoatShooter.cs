using UnityEngine;

public class BoatShooter : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float range = 8f;
    public float bulletSpeed = 6f;   // скорость пули, её будут менять апгрейды
    public bool leadTarget = true;   // стрелять с упреждением

    [Header("Меняется улучшениями")]
    public float damageMultiplier = 1f;
    public bool tripleShot = false;
    public float forkAngle = 20f;               // угол «вилки» для двух боковых шаров
    public bool fireShots = false;
    public float fireDamageMultiplier = 2f;
    public Color fireColor = new Color(1f, 0.35f, 0.1f, 1f);
    public GameObject fireVfxPrefab;            // огонь на шаре (частицы), можно оставить пустым
    public int pierce = 0;                      // сколько врагов шар пролетает насквозь

    float nextShot;

    void Update()
    {
        if (Time.time < nextShot) return;

        Transform target = FindNearestEnemy();
        if (!target) return;

        nextShot = Time.time + 1f / fireRate;

        Vector2 aim = target.position;
        if (leadTarget)
        {
            Rigidbody2D rb = target.GetComponentInParent<Rigidbody2D>();
            float travelTime = Vector2.Distance(firePoint.position, aim) / bulletSpeed;
            if (rb) aim += rb.linearVelocity * travelTime;                     // куда акула приплывёт
        }

        Vector2 dir = aim - (Vector2)firePoint.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

        Fire(angle);
        if (tripleShot)
        {
            Fire(angle + forkAngle);
            Fire(angle - forkAngle);
        }
    }

    void Fire(float angle)
    {
        Bullet b = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        b.speed = bulletSpeed;
        b.damage = bulletPrefab.damage * damageMultiplier;
        b.pierce = pierce;

        if (fireShots)
        {
            b.damage *= fireDamageMultiplier;
            b.MakeFiery(fireColor, fireVfxPrefab);
        }
    }

    Transform FindNearestEnemy()
    {
        Transform best = null;
        float bestDist = range;
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Health h = e.GetComponentInParent<Health>();
            if (h && h.Current <= 0) continue;                           // мёртвых пропускаем

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < bestDist) { bestDist = d; best = e.transform; }
        }
        return best;
    }
}