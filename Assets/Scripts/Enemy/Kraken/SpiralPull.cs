using UnityEngine;

// Водоворот "ведёт" лодку: подмешивает к её скорости кружение вокруг центра и сползание к пасти.
// Вешается на тот же объект Whirlpool. Силу задаёт BossFight.
// Чем ближе к центру и чем дольше бой, тем быстрее лодку крутит.
public class SpiralPull : MonoBehaviour
{
    [SerializeField] float orbitSpeed = 6f;    // базовая скорость кружения (минус = в другую сторону; знак как у Orbit Speed в Whirlpool)
    [SerializeField] float grip = 3f;          // насколько водоворот перебивает управление (больше = лодка менее управляема)
    [SerializeField] float spinBoost = 0.8f;   // насколько быстрее крутит у самого центра (0 = одинаково везде)

    [Header("У края барьера")]
    [SerializeField] float edgeGuard = 1.5f;   // за столько до кромки водоворот хватает крепче
    [SerializeField] float edgeInward = 5f;    // и тянет внутрь с этой скоростью

    [HideInInspector] public float Strength;     // множитель хватки (0 = выключено)
    [HideInInspector] public float InwardSpeed;  // скорость сползания к центру

    Rigidbody2D boatRb;
    Health boatHealth;
    Abyss abyss;

    void Start()
    {
        BoatMovement boat = FindFirstObjectByType<BoatMovement>();
        if (boat != null)
        {
            boatRb = boat.GetComponent<Rigidbody2D>();
            boatHealth = boat.GetComponent<Health>();
        }
        abyss = FindFirstObjectByType<Abyss>();
    }

    void FixedUpdate()
    {
        if (boatRb == null || Strength <= 0f) return;
        if (boatHealth != null && boatHealth.Current <= 0f) return; // лодка уже тонет

        Vector2 toCenter = (Vector2)transform.position - boatRb.position;
        float dist = toCenter.magnitude;
        if (dist < 0.1f) return;

        Vector2 dir = toCenter / dist;
        Vector2 tangent = new Vector2(dir.y, -dir.x); // перпендикуляр: по нему лодка кружит

        float inward = InwardSpeed;
        float g = grip * Strength;

        // 0 у кромки, 1 в центре: чем ближе к пасти, тем быстрее крутит
        float closeness = abyss != null ? 1f - Mathf.Clamp01(dist / abyss.Radius) : 0f;
        // со временем боя Strength растёт, и кружение ускоряется (максимум в 1.6 раза)
        float orbit = orbitSpeed * Mathf.Clamp(Strength, 1f, 1.6f) * (1f + closeness * spinBoost);

        // у самой кромки бездны хватка втрое сильнее и тянет внутрь, чтобы не вылететь за барьер
        if (abyss != null && dist > abyss.Radius - edgeGuard)
        {
            inward += edgeInward;
            g *= 3f;
        }

        Vector2 target = tangent * orbit + dir * inward;
        boatRb.linearVelocity = Vector2.Lerp(boatRb.linearVelocity, target, Mathf.Clamp01(g * Time.fixedDeltaTime));
    }
}