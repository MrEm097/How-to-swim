using UnityEngine;

// Водоворот «ведёт» лодку: подмешивает к её скорости кружение вокруг центра и сползание к пасти.
// Вешается на тот же объект Whirlpool. Силу задаёт BossFight.
public class SpiralPull : MonoBehaviour
{
    [SerializeField] float orbitSpeed = 3.5f;  // скорость кружения (минус = в другую сторону; знак как у rotateSpeed в Whirlpool)
    [SerializeField] float grip = 4f;          // насколько водоворот перебивает управление (больше = лодка менее управляема)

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

        // у самой кромки бездны хватка втрое сильнее и тянет внутрь, чтобы не вылететь за барьер
        if (abyss != null && dist > abyss.Radius - edgeGuard)
        {
            inward += edgeInward;
            g *= 3f;
        }

        Vector2 target = tangent * orbitSpeed + dir * inward;
        boatRb.linearVelocity = Vector2.Lerp(boatRb.linearVelocity, target, Mathf.Clamp01(g * Time.fixedDeltaTime));
    }
}