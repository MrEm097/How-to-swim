// PierceUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Pierce")]
public class PierceUpgrade : UpgradeSO
{
    public int extraTargets = 2;

    public override void Apply(GameObject boat)
    {
        BoatShooter s = boat.GetComponent<BoatShooter>();
        if (s) s.pierce += extraTargets;
    }
}