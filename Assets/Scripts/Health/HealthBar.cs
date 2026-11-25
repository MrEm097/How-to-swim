using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Health target;   // сюда перетащим лодку
    Slider slider;

    void Awake() { slider = GetComponent<Slider>(); }

    void Update()
    {
        slider.value = target ? target.Current / target.maxHealth : 0;
    }
}