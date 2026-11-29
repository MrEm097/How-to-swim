// MagnetUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Magnet")]
public class MagnetUpgrade : UpgradeSO
{
    public float radius = 999f; // «с любого места карты»

    public override void Apply(GameObject boat)
    {
        BoatPerks.Get(boat).magnetRadius = radius;
    }
}