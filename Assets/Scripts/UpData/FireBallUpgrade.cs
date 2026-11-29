// FireballUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Fireball")]
public class FireballUpgrade : UpgradeSO
{
    public override void Apply(GameObject boat)
    {
        BoatShooter s = boat.GetComponent<BoatShooter>();
        if (s) s.fireShots = true;
    }
}