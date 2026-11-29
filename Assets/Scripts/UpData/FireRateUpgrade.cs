// FireRateUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Fire Rate")]
public class FireRateUpgrade : UpgradeSO
{
    public float multiplier = 1.3f;

    public override void Apply(GameObject boat)
    {
        BoatShooter s = boat.GetComponent<BoatShooter>();
        if (s) s.fireRate *= multiplier;
    }
}