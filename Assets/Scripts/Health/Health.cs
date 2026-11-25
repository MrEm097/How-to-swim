using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Health : MonoBehaviour
{
    public float maxHealth = 3;
    public bool destroyOnDeath = true;
    public GameObject dropPrefab;   // что выпадает после смерти (жемчужина), можно оставить пустым
    public UnityEvent onDeath;      // сюда потом повесим экран проигрыша, звук и т.д.

    public float Current { get; private set; }

    bool dead;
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
        if (dead) return;
        Current -= amount;
        if (sprite) StartCoroutine(Flash());
        if (Current <= 0) Die();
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