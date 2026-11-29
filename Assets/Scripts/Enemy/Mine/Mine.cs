using UnityEngine;

// Морская мина: всплывает, покачивается на воде и взрывается.
// Висит на самом объекте мины (спрайт + коллайдер + Rigidbody2D Kinematic + Health).
public class Mine : MonoBehaviour
{
    [Header("Всплытие")]
    [SerializeField] float surfaceTime = 1.5f; // сколько мина всплывает; пока всплывает, она безопасна
    [SerializeField] Color underwaterColor = new Color(0.45f, 0.65f, 0.9f, 0f); // цвет «под водой» (синеватый, прозрачный)

    [Header("Дрейф")]
    [SerializeField] float driftRadius = 0.15f; // насколько мину «носит» по воде
    [SerializeField] float driftSpeed = 0.8f;   // скорость покачивания
    [SerializeField] float breathe = 0.05f;     // «дыхание» размера: будто мина то всплывает, то тонет
    [SerializeField] float tilt = 0f;           // покачивание в градусах (0 = угол не меняется)

    [Header("Круги на воде")]
    [SerializeField] GameObject ripplePrefab;   // префаб Ripple (LineRenderer + скрипт Ripple)
    [SerializeField] float rippleInterval = 0.7f; // как часто появляется новое кольцо

    [Header("Взрыв")]
    [SerializeField] GameObject explosionPrefab; // префаб с партиклами
    [SerializeField] float blastRadius = 2f;     // в этом радиусе лодка получает урон
    [SerializeField] float damage = 1f;          // урон лодке

    SpriteRenderer sr;
    Collider2D col;
    Vector3 lastOffset;
    Vector3 baseScale;
    Quaternion baseRotation;
    float phase;
    float age;
    float rippleTimer;
    bool armed;    // мина уже всплыла и может взорваться от удара
    bool exploded;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        col.enabled = false; // пока мина всплывает, об неё можно не бояться удариться

        baseScale = transform.localScale;
        baseRotation = transform.rotation;
        phase = Random.value * 100f; // чтобы все мины качались по-разному
        rippleTimer = Random.value * rippleInterval; // чтобы кольца у разных мин не шли синхронно
    }

    void Update()
    {
        // --- всплытие: из синей прозрачной и маленькой в обычную ---
        age += Time.deltaTime;
        float k = Mathf.Clamp01(age / surfaceTime);
        float ease = 1f - (1f - k) * (1f - k); // быстро в начале, плавно в конце
        sr.color = Color.Lerp(underwaterColor, Color.white, ease);
        float surfaceScale = Mathf.Lerp(0.6f, 1f, ease);

        if (!armed && k >= 1f)
        {
            armed = true;
            col.enabled = true;
        }

        // --- дрейф ---
        float t = Time.time * driftSpeed + phase;

        // две волны с разной частотой дают плавную «восьмёрку», а не скучный круг
        Vector3 offset = new Vector3(Mathf.Sin(t), Mathf.Sin(t * 1.3f + 1f)) * driftRadius;
        transform.position += offset - lastOffset; // двигаем только на разницу, чтобы не мешать другим скриптам
        lastOffset = offset;

        transform.localScale = baseScale * surfaceScale * (1f + Mathf.Sin(t * 1.7f) * breathe);
        transform.rotation = baseRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.9f) * tilt);

        // --- круги на воде ---
        if (!exploded && ripplePrefab != null)
        {
            rippleTimer -= Time.deltaTime;
            if (rippleTimer <= 0f)
            {
                SpawnRipple();
                rippleTimer = rippleInterval * Random.Range(0.8f, 1.2f); // небольшой разброс, чтобы не было «метронома»
            }
        }
    }

    void SpawnRipple()
    {
        // без родителя: кольцо остаётся в воде, а мину сносит дальше
        Instantiate(ripplePrefab, transform.position, Quaternion.identity);
    }

    // Лодка врезалась в мину: мина «умирает», срабатывает Health.onDeath -> Explode()
    void OnCollisionEnter2D(Collision2D collision)
    {
        BoatMovement boat = collision.collider.GetComponentInParent<BoatMovement>();
        if (boat == null) return;

        // улучшение «Отмычка»: не взрываемся, но остаёмся твёрдым предметом
        BoatPerks perks = boat.GetComponent<BoatPerks>();
        if (perks != null && perks.mineImmunity) return;

        GetComponent<Health>().TakeDamage(9999f);
    }

    // Вызывается из Health.onDeath
    public void Explode()
    {
        if (exploded) return;
        exploded = true;

        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 3f);
        }

        // если лодка рядом со взрывом, ей достаётся
        BoatMovement boat = FindFirstObjectByType<BoatMovement>();
        if (boat != null && Vector2.Distance(boat.transform.position, transform.position) < blastRadius)
        {
            boat.GetComponent<Health>().TakeDamage(damage);
        }
    }
}