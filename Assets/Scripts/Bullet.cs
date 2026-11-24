using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float damage = 1f;
    public float lifetime = 2f;

    void Start() { Destroy(gameObject, lifetime); }

    void Update() { transform.Translate(Vector3.up * speed * Time.deltaTime); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;
        Health hp = other.GetComponentInParent<Health>();
        if (hp) hp.TakeDamage(damage);
        Destroy(gameObject);
    }
}