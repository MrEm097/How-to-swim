using UnityEngine;

// Один тип врага в списке спавна
[System.Serializable]
public class SpawnEntry
{
    public GameObject prefab;
    public int unlockLevel = 0; // с какого уровня враг начинает появляться (0 = с самого начала)
    public int weight = 1;      // чем больше, тем чаще встречается
}

public class EnemySpawner : MonoBehaviour
{
    public SpawnEntry[] enemies;
    public Transform player;
    public float spawnInterval = 3f;
    public float spawnRadius = 12f;     // расстояние от лодки, должно быть за краем экрана
    public int maxEnemies = 5;

    [Header("Рост сложности")]
    public int extraEnemiesPerLevel = 2;       // +врагов в лимит за каждый уровень
    public float intervalPerLevel = 0.85f;     // интервал каждый уровень умножается на это (меньше = чаще)

    public float minSpawnDistance = 4f;  // ближе этого к лодке не спавним
    public float edgeMargin = 1.5f;      // не ближе этого к краю пропасти
    Abyss abyss;

    float timer;
    int level;

    void Start() { abyss = FindFirstObjectByType<Abyss>(); }

    // Повесь на LevelSystem -> On Level Up
    public void LevelUp()
    {
        level++;
    }

    void Update()
    {
        if (!player) return;

        timer += Time.deltaTime;
        if (timer < spawnInterval * Mathf.Pow(intervalPerLevel, level)) return;
        timer = 0;

        if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxEnemies + level * extraEnemiesPerLevel) return;

        GameObject prefab = PickEnemy();
        if (prefab == null) return;

        Vector2 pos;
        if (!TryGetSpawnPoint(out pos)) return;
        Instantiate(prefab, pos, Quaternion.identity);
    }

    // выбирает врага по весам среди тех, кто уже открылся на этом уровне
    GameObject PickEnemy()
    {
        int total = 0;
        foreach (SpawnEntry e in enemies)
            if (e.prefab != null && level >= e.unlockLevel) total += e.weight;
        if (total <= 0) return null;

        int roll = Random.Range(0, total);
        foreach (SpawnEntry e in enemies)
        {
            if (e.prefab == null || level < e.unlockLevel) continue;
            roll -= e.weight;
            if (roll < 0) return e.prefab;
        }
        return null;
    }

    bool TryGetSpawnPoint(out Vector2 pos)
    {
        for (int i = 0; i < 20; i++)
        {
            // первая попытка на полном spawnRadius, дальше всё ближе к лодке
            float dist = Mathf.Lerp(spawnRadius, minSpawnDistance, i / 19f);
            pos = (Vector2)player.position + Random.insideUnitCircle.normalized * dist;
            if (!abyss || Vector2.Distance(pos, abyss.Center) < abyss.Radius - edgeMargin) return true;
        }
        pos = Vector2.zero;
        return false;
    }
}