// LockpickUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Mine Lockpick")]
public class LockpickUpgrade : UpgradeSO
{
    public override void Apply(GameObject boat)
    {
        BoatPerks.Get(boat).mineImmunity = true;
    }
}