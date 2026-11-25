using UnityEngine;

[RequireComponent(typeof(UIJuice))]
public class BarFeedback : MonoBehaviour
{
    public enum Mode { Health, Pearls }

    [SerializeField] private Mode mode;
    [SerializeField] private Health boatHealth;      // нужен только в режиме Health
    [SerializeField] private float shakeStrength = 12f;
    [SerializeField] private float popAmount = 0f;

    private UIJuice juice;
    private float last;

    void Start()
    {
        juice = GetComponent<UIJuice>();
        last = Read();
    }

    float Read()
    {
        if (mode == Mode.Health)
            return boatHealth != null ? boatHealth.Current : 0f;

        return PearlMagnet.total;
    }

    void Update()
    {
        float now = Read();

        // HP упало или жемчуга стало больше
        bool trigger = (mode == Mode.Health) ? now < last : now > last;

        if (trigger)
        {
            juice.Shake(shakeStrength);
            juice.Pop(popAmount);
        }

        last = now;
    }
}