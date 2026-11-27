using UnityEngine;

public class SquidAnimator : MonoBehaviour
{
    [Header("Кости щупалец (от основания к кончику)")]
    [SerializeField] Transform[] leftTentacle;
    [SerializeField] Transform[] rightTentacle;

    [Header("Спокойное плавание")]
    [SerializeField] float idleAngle = 6f;     // размах каждой кости, градусы
    [SerializeField] float idleSpeed = 2.5f;

    [Header("Рывок")]
    [SerializeField] float jetAngle = 18f;     // размах сразу после рывка
    [SerializeField] float jetSpeed = 9f;
    [SerializeField] float jetFade = 0.6f;     // за сколько секунд после рывка всё успокаивается

    [Header("Волна")]
    [SerializeField] float delay = 0.6f;       // сдвиг фазы между соседними костями
    [SerializeField] float rightOffset = 1f;   // сдвиг правого щупальца относительно левого

    Quaternion[] leftBase;
    Quaternion[] rightBase;
    float phase;
    float energy;                              // 1 сразу после рывка, потом падает до 0

    void Start()
    {
        leftBase = GetBase(leftTentacle);
        rightBase = GetBase(rightTentacle);
        phase = Random.value * 6.28f;          // чтобы кальмары двигались не синхронно
    }

    Quaternion[] GetBase(Transform[] bones)
    {
        Quaternion[] result = new Quaternion[bones.Length];
        for (int i = 0; i < bones.Length; i++) result[i] = bones[i].localRotation;
        return result;
    }

    void Update()
    {
        energy = Mathf.MoveTowards(energy, 0f, Time.deltaTime / jetFade);
        float angle = Mathf.Lerp(idleAngle, jetAngle, energy);
        float speed = Mathf.Lerp(idleSpeed, jetSpeed, energy);
        phase += speed * Time.deltaTime;

        Wave(leftTentacle, leftBase, phase, angle, 1f);
        Wave(rightTentacle, rightBase, phase + rightOffset, angle, -1f);   // -1 = зеркально
    }

    void Wave(Transform[] bones, Quaternion[] bases, float ph, float angle, float side)
    {
        for (int i = 0; i < bones.Length; i++)
        {
            float a = Mathf.Sin(ph - i * delay) * angle * side;
            bones[i].localRotation = bases[i] * Quaternion.Euler(0f, 0f, a);
        }
    }

    // вызывается из SquidAI.onJet на каждом рывке
    public void Jet()
    {
        energy = 1f;
    }
}