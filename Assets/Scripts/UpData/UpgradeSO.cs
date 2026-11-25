using UnityEngine;

public abstract class UpgradeSO : ScriptableObject
{
    public string title;
    [TextArea] public string description;
    public Sprite icon;

    public abstract void Apply(GameObject boat);
}