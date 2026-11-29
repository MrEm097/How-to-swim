using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float damage = 1f;
    public float lifetime = 2f;
    public GameObject hitEffect;   // префаб частиц при попадании
    public AudioClip hitSound;
    public float knockback = 2f;   // толчок акулы
    public int pierce = 0;         // сколько врагов можно пролететь насквозь

    Vector3 startScale;

    void Start()
    {
        Destroy(gameObject, lifetime);
        startScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, startScale, 15f * Time.deltaTime); // плавно вырастает
    }

    // Огненный шар: красит спрайты и след, добавляет огонь (частицы) как дочерний объект
    public void MakeFiery(Color color, GameObject vfx)
    {
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>()) sr.color = color;

        TrailRenderer tr = GetComponentInChildren<TrailRenderer>();
        if (tr)
        {
            Color end = color; end.a = 0f;
            tr.startColor = color;
            tr.endColor = end;
        }

        if (vfx) Instantiate(vfx, transform.position, transform.rotation, transform);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;
        Health hp = other.GetComponentInParent<Health>();
        if (hp && hp.Current <= 0) return;
        if (hp) hp.TakeDamage(damage);

        Rigidbody2D rb = other.GetComponentInParent<Rigidbody2D>();
        if (rb) rb.AddForce(transform.up * knockback, ForceMode2D.Impulse);
        if (hitEffect) Destroy(Instantiate(hitEffect, transform.position, Quaternion.identity), 1f);
        if (hitSound) AudioSource.PlayClipAtPoint(hitSound, transform.position);

        if (pierce > 0) { pierce--; return; }   // пролетаем насквозь
        Destroy(gameObject);
    }
}