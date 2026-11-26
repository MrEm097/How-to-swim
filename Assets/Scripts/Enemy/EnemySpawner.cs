using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;   // сюда потом добавим осьминога
    public Transform player;
    public float spawnInterval = 3f;
    public float spawnRadius = 12f;     // расстояние от лодки, должно быть за краем экрана
    public int maxEnemies = 5;

    public float minSpawnDistance = 4f;  // НОВОЕ: ближе этого к лодке не спавним
    public float edgeMargin = 1.5f;      // НОВОЕ: не ближе этого к краю пропасти
    Abyss abyss;                         // НОВОЕ

    void Start() { abyss = FindFirstObjectByType<Abyss>(); }   // НОВОЕ

    float timer;

    void Update()
    {
        if (!player) return;

        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0;

        if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxEnemies) return;

        Vector2 dir = Random.insideUnitCircle.normalized;
        Vector2 pos;
        if (!TryGetSpawnPoint(out pos)) return;
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(prefab, pos, Quaternion.identity);
    }
    bool TryGetSpawnPoint(out Vector2 pos)   // НОВОЕ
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