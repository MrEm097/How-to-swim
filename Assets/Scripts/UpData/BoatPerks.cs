using UnityEngine;

public class BoatPerks : MonoBehaviour
{
    public float magnetRadius = 0f;   // радиус притяжения жемчуга (0 = обычный)
    public bool mineImmunity = false; // мины не взрываются от лодки

    public static BoatPerks Get(GameObject boat)
    {
        BoatPerks p = boat.GetComponent<BoatPerks>();
        if (p == null) p = boat.AddComponent<BoatPerks>();
        return p;
    }
}