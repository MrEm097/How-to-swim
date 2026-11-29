// ReviveUpgrade.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Revive")]
public class ReviveUpgrade : UpgradeSO
{
    public override void Apply(GameObject boat)
    {
        Health hp = boat.GetComponent<Health>();
        if (hp) hp.extraLives += 1;
    }
}