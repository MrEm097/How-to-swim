using UnityEngine;

// Трясёт UI-полоску. Вешается на объект полоски здоровья. Силу (в пикселях) задаёт BossFight.
public class BarShake : MonoBehaviour
{
    [HideInInspector] public float Strength; // 0 = не трясётся

    RectTransform rt;
    Vector2 basePos;

    void Awake()
    {
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;
    }

    void LateUpdate()
    {
        rt.anchoredPosition = basePos + Random.insideUnitCircle * Strength;
    }
}
