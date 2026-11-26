using UnityEngine;

// Спавнит мины вокруг лодки: не вплотную и никогда по курсу. С каждым уровнем мин больше.
// Вешается на пустой объект MineSpawner.
public class MineSpawner : MonoBehaviour
{
    [SerializeField] GameObject minePrefab;
    [SerializeField] float spawnInterval = 2f;  // как часто пробуем добавить мину
    [SerializeField] int startMaxMines = 3;     // сколько мин на старте
    [SerializeField] int minesPerLevel = 2;     // +мин за каждый уровень

    [Header("Где спавнить")]
    [SerializeField] float minDistance = 8f;     // ближе этого к лодке не спавним
    [SerializeField] float maxDistance = 14f;
    [SerializeField] float noSpawnAngle = 45f;   // в конусе ±45° перед носом лодки не спавним вообще
    [SerializeField] float edgeMargin = 2f;      // отступ от края бездны
    [SerializeField] float despawnDistance = 30f; // мины, оставшиеся далеко позади, убираем

    BoatMovement boat;
    Abyss abyss;
    int level;
    float timer;

    void Start()
    {
        boat = FindFirstObjectByType<BoatMovement>();
        abyss = FindFirstObjectByType<Abyss>();
    }

    // Повесь на LevelSystem -> On Level Up
    public void LevelUp()
    {
        level++;
    }

    void Update()
    {
        if (boat == null) return;

        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0f;

        // считаем живые мины и убираем те, что остались далеко позади
        int count = 0;
        foreach (Mine m in FindObjectsByType<Mine>(FindObjectsSortMode.None))
        {
            if (Vector2.Distance(m.transform.position, boat.transform.position) > despawnDistance)
                Destroy(m.gameObject);
            else
                count++;
        }

        if (count >= startMaxMines + level * minesPerLevel) return;

        if (TryGetPoint(out Vector2 point))
            Instantiate(minePrefab, point, Quaternion.identity);
    }

    bool TryGetPoint(out Vector2 point)
    {
        Vector2 boatPos = boat.transform.position;

        for (int i = 0; i < 20; i++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;

            // не по курсу лодки
            if (Vector2.Angle(boat.transform.up, dir) < noSpawnAngle) continue;

            point = boatPos + dir * Random.Range(minDistance, maxDistance);

            // только внутри моря, не у самой бездны
            if (abyss != null && Vector2.Distance(point, abyss.Center) > abyss.Radius - edgeMargin) continue;

            return true;
        }

        point = Vector2.zero;
        return false;
    }
}