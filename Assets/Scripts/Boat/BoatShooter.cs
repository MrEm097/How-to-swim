using UnityEngine;

public class BoatShooter : MonoBehaviour
{
    public Bullet bulletPrefab; // префаб пули, который будет вылетать из лодки
    public Transform firePoint; // место, откуда вылетают пули
    public float fireRate = 2f;   // выстрелов в секунду
    public float range = 8f; // Это радиус, в котором лодка видит врагов и стреляет в них

    float nextShot;

    void Update()
    {
        if (Time.time < nextShot) return;

        Transform target = FindNearestEnemy();
        if (!target) return;

        nextShot = Time.time + 1f / fireRate;
        Vector2 dir = target.position - firePoint.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
    }

    Transform FindNearestEnemy()
    {
        Transform best = null;
        float bestDist = range;
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < bestDist) { bestDist = d; best = e.transform; }
        }
        return best;
    }
}