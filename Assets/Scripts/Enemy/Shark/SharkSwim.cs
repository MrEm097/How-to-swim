using UnityEngine;

public class SharkSwim : MonoBehaviour
{
    public Transform[] bones;       // bone_1, bone_2, bone_3 по порядку
    public float speed = 6f;        // как быстро машет
    public float amplitude = 10f;   // насколько сильно (градусы)
    public float delay = 0.6f;      // сдвиг волны между костями

    Quaternion[] start;
    float offset;

    void Awake()
    {
        start = new Quaternion[bones.Length];
        for (int i = 0; i < bones.Length; i++)
            start[i] = bones[i].localRotation;

        offset = Random.value * 10f;   // чтобы акулы не махали синхронно
    }

    void LateUpdate()
    {
        for (int i = 0; i < bones.Length; i++)
        {
            float angle = Mathf.Sin(Time.time * speed + offset - i * delay) * amplitude;
            bones[i].localRotation = start[i] * Quaternion.Euler(0, 0, angle);
        }
    }
}