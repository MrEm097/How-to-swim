using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BoatMovement : MonoBehaviour
{
    [Header("Движение")]
    public float thrust = 12f;       // сила толчка в спину (от неё зависит скорость)
    [Range(0f, 1f)]
    public float minThrustWhileTurning = 0.3f; // тяга, пока нос ещё не развернулся

    [Header("Поворот")]
    public float turnSpeed = 150f;      // максимальная скорость поворота, градусов в секунду
    public float turnSmoothTime = 0.25f; // больше = плавнее и "тяжелее" лодка

    Rigidbody2D rb;
    Vector2 input;
    float turnVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f);
    }

    void FixedUpdate()
    {
        if (input.sqrMagnitude < 0.01f) return;

        // 1. Плавно поворачиваем нос к направлению ввода
        float targetAngle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = Mathf.SmoothDampAngle(rb.rotation, targetAngle, ref turnVelocity,
                                            turnSmoothTime, turnSpeed, Time.fixedDeltaTime);

        // 2. Чем лучше нос смотрит куда надо, тем сильнее толчок
        float alignment = Vector2.Dot(transform.up, input.normalized);
        float power = Mathf.Max(minThrustWhileTurning, alignment);

        // 3. Толкаем лодку вперёд по носу, как будто в спину
        rb.AddForce(transform.up * thrust * power);
    }
}