using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Max Health")]
public class MaxHealthUpgrade : UpgradeSO
{
    public float amount = 2f; // сколько HP добавить

    public override void Apply(GameObject boat)
    {
        Health hp = boat.GetComponent<Health>();
        if (hp) hp.AddMaxHealth(amount);
    }
}