using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Speed")]
public class SpeedUpgrade : UpgradeSO
{
    public float multiplier = 1.25f; // +25% к тяге

    public override void Apply(GameObject boat)
    {
        BoatMovement move = boat.GetComponent<BoatMovement>();
        if (move) move.thrust *= multiplier;
    }
}