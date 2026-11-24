using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;   // сюда потом добавим осьминога
    public Transform player;
    public float spawnInterval = 3f;
    public float spawnRadius = 12f;     // расстояние от лодки, должно быть за краем экрана
    public int maxEnemies = 5;

    float timer;

    void Update()
    {
        if (!player) return;

        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0;

        if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxEnemies) return;

        Vector2 dir = Random.insideUnitCircle.normalized;
        Vector2 pos = (Vector2)player.position + dir * spawnRadius;
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(prefab, pos, Quaternion.identity);
    }
}