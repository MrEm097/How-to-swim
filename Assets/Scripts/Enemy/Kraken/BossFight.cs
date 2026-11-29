using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Управляет всем боссфайтом. Вешается на пустой объект BossFight.
// LevelSystem -> On Boss Time -> StartBoss()
// Health кракена -> On Death -> OnKrakenDefeated()
public class BossFight : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] EnemySpawner enemySpawner;
    [SerializeField] MineSpawner mineSpawner;
    [SerializeField] WaterTint waterTint;
    [SerializeField] KrakenBoss kraken;
    [SerializeField] Whirlpool whirlpool;
    [SerializeField] SpiralPull spiralPull;
    [SerializeField] Slider bossBar;        // полоска здоровья кракена, можно оставить пустой
    [SerializeField] GameObject winPanel;   // копия GameOverPanel с текстом победы (выключена)
    [SerializeField] BarShake hpBarShake;   // BarShake на полоске здоровья игрока, можно оставить пустым

    [Header("Время")]
    [SerializeField] float clearTime = 2.5f;      // сколько кракен «съедает» мобов и мины
    [SerializeField] float restoreTime = 4f;      // за сколько вода возвращает цвет
    [SerializeField] float abyssRetreatTime = 4f; // сколько ждём, пока барьер уйдёт (не меньше Retreat Time у Abyss)

    [Header("Водоворот")]
    [SerializeField] float rampTime = 3f;         // за сколько хватка водоворота набирается с нуля
    [SerializeField] float timeLimit = 45f;       // за это время сползание к центру и хватка нарастают до максимума
    [SerializeField] float startInward = 0.05f;   // скорость сползания к пасти в начале боя
    [SerializeField] float endInward = 1f;        // и через timeLimit секунд
    [SerializeField] float eatDistance = 2.5f;    // ближе этого к центру кракен съедает лодку (≈ радиус коллайдера кракена + 0.5)

    [Header("Здоровье и тряска")]
    [SerializeField] float drainRate = 0.04f;     // доля текущего ХП, которая уходит за секунду (0.04 = 4%/с)
    [SerializeField] float minHealth = 0.3f;      // ниже этого убывание не опускает (не убивает)
    [SerializeField] float shakeMin = 1f;         // тряска полоски (пиксели) вдали от пасти
    [SerializeField] float shakeMax = 12f;        // и у самой пасти

    public UnityEvent onAbyssRetreat; // сюда повесим Abyss.Retreat

    bool started;
    bool defeated;

    void Start()
    {
        if (kraken != null) kraken.gameObject.SetActive(false); // до босса кракена не видно
    }

    // Повесь на LevelSystem -> On Boss Time
    public void StartBoss()
    {
        if (started) return;
        started = true;
        StartCoroutine(BossRoutine());
    }

    // Повесь на Health кракена -> On Death
    public void OnKrakenDefeated()
    {
        defeated = true;
    }

    void Shake(float s)
    {
        if (hpBarShake != null) hpBarShake.Strength = s;
    }

    IEnumerator BossRoutine()
    {
        // на последнем уровне ещё открыто меню апгрейдов: ждём, пока игрок выберет
        yield return new WaitUntil(() => Time.timeScale > 0f);

        BoatMovement boat = FindFirstObjectByType<BoatMovement>();
        Health boatHealth = boat != null ? boat.GetComponent<Health>() : null;

        // НОВОЕ: во время боя реген отключён
        Regen regen = boat != null ? boat.GetComponent<Regen>() : null;
        if (regen != null) regen.enabled = false;

        // 1. спавн прекращается, мобов «съедает» кракен
        if (enemySpawner != null) enemySpawner.enabled = false;
        if (mineSpawner != null) mineSpawner.enabled = false;
        SinkEverything();
        yield return new WaitForSeconds(clearTime);

        // 2. водоворот и кракен всплывает
        whirlpool.Appear();
        kraken.gameObject.SetActive(true);
        yield return StartCoroutine(kraken.Appear());

        Health krakenHealth = kraken.GetComponent<Health>();
        kraken.tag = "Enemy"; // теперь лодка может в него стрелять
        float startHp = krakenHealth.Current;
        if (bossBar != null) bossBar.gameObject.SetActive(true);

        // бой начался: бездна больше не топит лодку (у кромки её держит SpiralPull)
        Abyss abyss = FindFirstObjectByType<Abyss>();
        if (abyss != null) abyss.BossMode();
        float arena = abyss != null ? abyss.Radius : 6f;

        // 3. бой: водоворот затягивает лодку по спирали к пасти, с каждой секундой крепче
        float t = 0f;
        while (!defeated)
        {
            if (boatHealth != null && boatHealth.Current <= 0f)
            {
                spiralPull.Strength = 0f; // лодка уже утонула
                Shake(0f);
                yield break;
            }

            t += Time.deltaTime;
            spiralPull.Strength = Mathf.Clamp01(t / rampTime) * (1f + t / timeLimit * 2f); // после timeLimit хватка растёт и дальше
            spiralPull.InwardSpeed = Mathf.Lerp(startInward, endInward, t / timeLimit);
            if (bossBar != null) bossBar.value = krakenHealth.Current / startHp;

            float dist = boat != null ? Vector2.Distance(boat.transform.position, kraken.transform.position) : arena;

            // ХП плавно утекает: процент от текущего, поэтому чем меньше ХП, тем медленнее; со временем боя чуть быстрее
            if (boatHealth != null)
                boatHealth.Drain(boatHealth.Current * drainRate * (1f + t / timeLimit) * Time.deltaTime, minHealth);

            // полоска трясётся весь бой, у пасти сильнее
            float closeness = 1f - Mathf.Clamp01((dist - eatDistance) / Mathf.Max(arena - eatDistance, 0.1f));
            Shake(Mathf.Lerp(shakeMin, shakeMax, closeness));

            // доплыла до пасти: кракен съедает лодку (Health.onDeath -> BoatDeath.Sink)
            if (boat != null && boatHealth != null && dist < eatDistance)
            {
                boatHealth.TakeDamage(9999f);

                // НОВОЕ: если лодка воскресла (или неуязвима), бой продолжается, водоворот тянет дальше
                if (boatHealth.Current <= 0f)
                {
                    spiralPull.Strength = 0f;
                    Shake(0f);
                    yield break;
                }
            }

            yield return null;
        }

        // 4. победа: кракен уходит под воду, потом вода и барьер, потом панель
        kraken.tag = "Untagged";
        spiralPull.Strength = 0f;
        Shake(0f);
        if (bossBar != null) bossBar.gameObject.SetActive(false);

        yield return StartCoroutine(kraken.Dive());

        whirlpool.Vanish();
        waterTint.Restore(restoreTime);
        onAbyssRetreat.Invoke();
        yield return new WaitForSeconds(Mathf.Max(restoreTime, abyssRetreatTime));

        winPanel.SetActive(true);
    }

    // Все враги и мины уходят под воду, без дропа и без взрывов
    void SinkEverything()
    {
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            e.tag = "Untagged"; // чтобы лодка по ним больше не стреляла и жемчуг не выпадал
            EnemyDeath death = e.GetComponent<EnemyDeath>();
            if (death != null) death.Sink();
            else Destroy(e);
        }

        foreach (Mine m in FindObjectsByType<Mine>(FindObjectsSortMode.None))
            StartCoroutine(SinkMine(m));
    }

    IEnumerator SinkMine(Mine m)
    {
        m.GetComponent<Collider2D>().enabled = false; // не взрывается
        m.enabled = false;                            // останавливает дрейф и всплытие

        SpriteRenderer sr = m.GetComponent<SpriteRenderer>();
        Vector3 startScale = m.transform.localScale;
        Color startColor = sr.color;
        Color underwater = new Color(0.45f, 0.65f, 0.9f, 0f);

        float t = 0f;
        while (t < 1f && m != null)
        {
            t += Time.deltaTime / 1.5f;
            m.transform.localScale = startScale * Mathf.Lerp(1f, 0.5f, t);
            sr.color = Color.Lerp(startColor, underwater, t);
            yield return null;
        }

        if (m != null) Destroy(m.gameObject);
    }
}