using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Health : MonoBehaviour
{
    public float maxHealth = 3;
    public bool destroyOnDeath = true;
    public GameObject dropPrefab;   // что выпадает после смерти (жемчужина), можно оставить пустым
    public UnityEvent onDeath;      // сюда потом повесим экран проигрыша, звук и т.д.

    [Header("Воскрешение (улучшение «Вторая жизнь»)")]
    public int extraLives = 0;                 // сколько раз можно воскреснуть
    public float reviveHealthPercent = 0.5f;   // с какой долей HP воскресаем
    public float reviveInvulnTime = 2.5f;      // неуязвимость (и мигание) после смерти от акул, мин и т.п.
    public float lethalReviveInvulnTime = 1f;  // то же после смерти от бездны/кракена (короче: бой продолжается)
    public float safeRadiusPercent = 0.5f;     // после бездны/кракена: на какой доле радиуса бездны появляемся
    public GameObject reviveEffect;            // префаб с частицами, можно оставить пустым

    public float Current { get; private set; }

    bool dead;
    bool invulnerable;
    SpriteRenderer sprite;
    Color startColor;

    void Awake()
    {
        Current = maxHealth;
        sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite) startColor = sprite.color;
    }

    public void TakeDamage(float amount)
    {
        if (dead || invulnerable) return;

        bool lethal = amount >= 9999f;   // так убивают бездна и кракен

        Current -= amount;
        if (sprite) StartCoroutine(Flash());
        if (Current <= 0)
        {
            if (extraLives > 0) Revive(lethal);
            else Die();
        }
    }

    public void Heal(float amount)
    {
        if (dead) return;
        Current = Mathf.Min(maxHealth, Current + amount);
    }

    public void AddMaxHealth(float amount)
    {
        if (dead) return;
        maxHealth += amount;
        Current += amount;
    }

    // Тихая потеря здоровья (без вспышки), которая не опускает ХП ниже floor и не убивает
    public void Drain(float amount, float floor)
    {
        if (dead) return;
        Current = Mathf.Max(Mathf.Min(Current, floor), Current - amount);
    }

    void Revive(bool lethal)
    {
        extraLives--;
        Current = Mathf.Max(1f, maxHealth * reviveHealthPercent);
        if (lethal) MoveToSafePlace();
        StartCoroutine(ReviveRoutine(lethal ? lethalReviveInvulnTime : reviveInvulnTime));
    }

    // После смерти от бездны/кракена переносим лодку в безопасное место
    void MoveToSafePlace()
    {
        Abyss abyss = FindFirstObjectByType<Abyss>();
        if (abyss == null) return;

        Vector2 center = abyss.Center;
        Vector2 dir = (Vector2)transform.position - center;
        dir = dir.sqrMagnitude < 0.01f ? Random.insideUnitCircle.normalized : dir.normalized;
        Vector2 target = center + dir * abyss.Radius * safeRadiusPercent;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.position = target;
        }
        transform.position = new Vector3(target.x, target.y, transform.position.z);
    }

    IEnumerator ReviveRoutine(float duration)
    {
        invulnerable = true;
        if (reviveEffect) Destroy(Instantiate(reviveEffect, transform.position, Quaternion.identity), 3f);

        float end = Time.time + duration;
        while (Time.time < end)
        {
            if (sprite) { Color c = startColor; c.a = 0.3f; sprite.color = c; }   // мигаем
            yield return new WaitForSeconds(0.12f);
            if (sprite) sprite.color = startColor;
            yield return new WaitForSeconds(0.12f);
        }
        invulnerable = false;
    }

    IEnumerator Flash()
    {
        sprite.color = Color.red;
        yield return new WaitForSeconds(0.08f);
        if (sprite) sprite.color = startColor;
    }

    void Die()
    {
        dead = true;
        onDeath.Invoke();
        if (dropPrefab) Instantiate(dropPrefab, transform.position, Quaternion.identity);
        if (destroyOnDeath) Destroy(gameObject);
    }
}