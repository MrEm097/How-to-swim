using UnityEngine;

public class SharkAI : MonoBehaviour
{
    public float moveForce = 8f;
    public float turnSpeed = 150f;   // градусов в секунду, чем меньше, тем «тяжелее» акула
    public float angleOffset = -90f; // -90: нос нарисован вверх, 0: нос нарисован вправо
    public float damage = 1f;
    public float biteCooldown = 1f;
    public float knockback = 5f;

    Rigidbody2D rb;
    Transform target;
    float nextBiteTime;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player) target = player.transform;
    }

    void FixedUpdate()
    {
        if (!target) return;

        Vector2 dir = (Vector2)target.position - rb.position;
        float wanted = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + angleOffset;
        float angle = Mathf.MoveTowardsAngle(rb.rotation, wanted, turnSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(angle);

        float h = (angle - angleOffset) * Mathf.Deg2Rad;   // куда сейчас смотрит нос
        Vector2 forward = new Vector2(Mathf.Cos(h), Mathf.Sin(h));
        rb.AddForce(forward * moveForce);
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player") || Time.time < nextBiteTime) return;
        nextBiteTime = Time.time + biteCooldown;

        Health hp = col.gameObject.GetComponentInParent<Health>();
        if (hp) hp.TakeDamage(damage);

        Vector2 away = (rb.position - (Vector2)col.transform.position).normalized;
        rb.AddForce(away * knockback, ForceMode2D.Impulse);
    }
}