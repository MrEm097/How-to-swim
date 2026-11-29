// TripleShotUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Triple Shot")]
public class TripleShotUpgrade : UpgradeSO
{
    public override void Apply(GameObject boat)
    {
        BoatShooter s = boat.GetComponent<BoatShooter>();
        if (s) s.tripleShot = true;
    }
}