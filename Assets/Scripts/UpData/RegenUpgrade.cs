// RegenUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Regen")]
public class RegenUpgrade : UpgradeSO
{
    public float interval = 8f;
    public float amount = 1f;

    public override void Apply(GameObject boat)
    {
        Regen r = boat.GetComponent<Regen>();
        if (r == null) r = boat.AddComponent<Regen>();
        r.interval = interval;
        r.amount = amount;
    }
}