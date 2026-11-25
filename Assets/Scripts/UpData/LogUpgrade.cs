using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Log Upgrade")]
public class LogUpgrade : UpgradeSO
{
    public override void Apply(GameObject boat)
    {
        Debug.Log("Взято улучшение: " + title);
    }
}