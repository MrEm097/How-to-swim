using UnityEngine;

public class BoatShooter : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float range = 8f;
    public float bulletSpeed = 6f;   // НОВОЕ: скорость пули, её будут менять апгрейды
    public bool leadTarget = true;   // НОВОЕ: стрелять с упреждением

    float nextShot;

    void Update()
    {
        if (Time.time < nextShot) return;

        Transform target = FindNearestEnemy();
        if (!target) return;

        nextShot = Time.time + 1f / fireRate;

        Vector2 aim = target.position;                                   // НОВОЕ
        if (leadTarget)
        {
            Rigidbody2D rb = target.GetComponentInParent<Rigidbody2D>();
            float travelTime = Vector2.Distance(firePoint.position, aim) / bulletSpeed;
            if (rb) aim += rb.linearVelocity * travelTime;                     // куда акула приплывёт
        }

        Vector2 dir = aim - (Vector2)firePoint.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Bullet b = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        b.speed = bulletSpeed;                                           // НОВОЕ
    }

    Transform FindNearestEnemy()
    {
        Transform best = null;
        float bestDist = range;
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Health h = e.GetComponentInParent<Health>();                 // НОВОЕ
            if (h && h.Current <= 0) continue;                           // мёртвых пропускаем

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < bestDist) { bestDist = d; best = e.transform; }
        }
        return best;
    }
}