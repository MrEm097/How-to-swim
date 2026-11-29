// ElectricFieldUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Electric Field")]
public class ElectricFieldUpgrade : UpgradeSO
{
    public float radius = 2.5f;
    public float damage = 1f;
    public float tick = 0.5f;

    public override void Apply(GameObject boat)
    {
        ElectricField f = boat.GetComponent<ElectricField>();
        if (f == null) f = boat.AddComponent<ElectricField>();
        f.radius = radius;
        f.damage = damage;
        f.tick = tick;
    }
}