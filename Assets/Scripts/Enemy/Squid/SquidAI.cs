using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SquidAI : MonoBehaviour
{
    [Header("Движение рывками")]
    [SerializeField] float keepDistance = 5f;    // на каком расстоянии держится от лодки
    [SerializeField] float tolerance = 1.2f;     // в этой зоне он не сближается, а качается вбок
    [SerializeField] float jetSpeed = 5f;        // скорость, которую даёт один рывок (от массы не зависит)
    [SerializeField] float jetInterval = 0.9f;   // пауза между рывками
    [SerializeField] float turnSpeed = 200f;
    [SerializeField] float angleOffset = -90f;   // «перед» спрайта (щупальца) смотрит вверх

    [Header("Чернила")]
    [SerializeField] GameObject inkPrefab;
    [SerializeField] Transform shootPoint;       // пустой объект на «морде», можно оставить пустым
    [SerializeField] float shootInterval = 2.5f;
    [SerializeField] float shootRange = 8f;
    [SerializeField] float windupTime = 0.5f;    // время «надувания» перед выстрелом
    [SerializeField] float maxAimError = 25f;    // стреляет, только если развернулся к лодке

    [Header("Крючок для анимации")]
    public UnityEvent onJet;

    Rigidbody2D rb;
    Transform player;
    Health playerHealth;
    float jetTimer;
    float shootTimer;
    float aimError = 180f;
    float strafeSign = 1f;
    bool shooting;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        shootTimer = Random.Range(0.5f, shootInterval);   // чтобы кальмары не стреляли синхронно
    }

    bool BoatAlive()
    {
        return player && (!playerHealth || playerHealth.Current > 0);
    }

    void FixedUpdate()
    {
        if (!BoatAlive()) return;

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float dist = toPlayer.magnitude;

        // поворот «мордой» к лодке
        float target = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg + angleOffset;
        rb.rotation = Mathf.MoveTowardsAngle(rb.rotation, target, turnSpeed * Time.fixedDeltaTime);
        aimError = Mathf.Abs(Mathf.DeltaAngle(rb.rotation, target));

        // рывок (во время «надувания» стоит на месте)
        jetTimer -= Time.fixedDeltaTime;
        if (jetTimer > 0f || shooting) return;
        jetTimer = jetInterval;

        Vector2 dir = toPlayer.normalized;
        if (dist < keepDistance - tolerance)
        {
            dir = -dir;                                   // слишком близко: отплыть
        }
        else if (dist <= keepDistance + tolerance)
        {
            if (Random.value < 0.3f) strafeSign = -strafeSign;
            dir = new Vector2(-dir.y, dir.x) * strafeSign;   // на своей дистанции: качнуться вбок
        }
        rb.AddForce(dir * jetSpeed * rb.mass, ForceMode2D.Impulse);
        onJet.Invoke();
    }

    void Update()
    {
        if (!BoatAlive() || shooting) return;

        shootTimer -= Time.deltaTime;
        if (shootTimer > 0f) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= shootRange && aimError < maxAimError)
        {
            shootTimer = shootInterval;
            StartCoroutine(ShootRoutine());
        }
    }

    IEnumerator ShootRoutine()
    {
        shooting = true;

        // надувается только перед выстрелом
        Vector3 baseScale = transform.localScale;
        float t = 0f;
        while (t < windupTime && enabled)
        {
            t += Time.deltaTime;
            float k = Mathf.Sin(t / windupTime * Mathf.PI);   // 0 → 1 → 0
            transform.localScale = baseScale * (1f + 0.25f * k);
            yield return null;
        }
        transform.localScale = baseScale;

        // если кальмара убили во время «надувания» (EnemyDeath выключил скрипт), не стреляем
        if (enabled && inkPrefab)
        {
            Vector3 pos = shootPoint ? shootPoint.position : transform.position + transform.up * 0.6f;
            Instantiate(inkPrefab, pos, transform.rotation);
        }
        shooting = false;
    }
}