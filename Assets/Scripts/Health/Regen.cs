using UnityEngine;

public class Regen : MonoBehaviour
{
    public float interval = 8f; // раз в сколько секунд лечим
    public float amount = 1f;   // сколько HP за раз

    Health hp;
    float timer;

    void Start() { hp = GetComponent<Health>(); }

    void Update()
    {
        if (hp == null || hp.Current <= 0 || hp.Current >= hp.maxHealth) { timer = 0f; return; }

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            hp.Heal(amount);
        }
    }
}