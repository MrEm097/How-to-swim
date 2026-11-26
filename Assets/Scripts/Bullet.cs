using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float damage = 1f;
    public float lifetime = 2f;
    public GameObject hitEffect;   // НОВОЕ: префаб частиц при попадании
    public AudioClip hitSound;     // НОВОЕ
    public float knockback = 2f;   // НОВОЕ: толчок акулы

    Vector3 startScale;            // НОВОЕ

    void Start()
    {
        Destroy(gameObject, lifetime);
        startScale = transform.localScale;   // НОВОЕ
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, startScale, 15f * Time.deltaTime); // НОВОЕ: плавно вырастает
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;
        Health hp = other.GetComponentInParent<Health>();
        if (hp && hp.Current <= 0) return;
        if (hp) hp.TakeDamage(damage);

        Rigidbody2D rb = other.GetComponentInParent<Rigidbody2D>();                     // НОВОЕ
        if (rb) rb.AddForce(transform.up * knockback, ForceMode2D.Impulse);
        if (hitEffect) Destroy(Instantiate(hitEffect, transform.position, Quaternion.identity), 1f);
        if (hitSound) AudioSource.PlayClipAtPoint(hitSound, transform.position);

        Destroy(gameObject);
    }
}