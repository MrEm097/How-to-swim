using UnityEngine;

public class PearlMagnet : MonoBehaviour
{
    public static int total;                 // сколько жемчуга собрано

    [SerializeField] private float magnetRadius = 3f;     // с какого расстояния начинает тянуться
    [SerializeField] private float collectDistance = 0.4f; // когда считается собранным
    [SerializeField] private float startSpeed = 1f;
    [SerializeField] private float acceleration = 12f;     // насколько быстро разгоняется
    [SerializeField] private float startDelay = 1.2f;      // пауза, пока жемчужина прыгает и падает в воду

    private Transform boat;
    private BoatPerks perks;
    private bool magnetized;
    private float speed;
    private float timer;

    void Start()
    {
        boat = GameObject.FindGameObjectWithTag("Player").transform;
        speed = startSpeed;
    }

    void Update()
    {
        if (boat == null) return;

        timer += Time.deltaTime;
        if (timer < startDelay) return;

        // улучшение «Магнит» увеличивает радиус
        float radius = magnetRadius;
        if (perks == null) perks = boat.GetComponent<BoatPerks>();
        if (perks != null && perks.magnetRadius > radius) radius = perks.magnetRadius;

        float distance = Vector2.Distance(transform.position, boat.position);

        if (!magnetized && distance < radius)
            magnetized = true;

        if (!magnetized) return;

        speed += acceleration * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, boat.position, speed * Time.deltaTime);

        if (distance < collectDistance)
        {
            total++;
            Destroy(gameObject);
        }
    }
}