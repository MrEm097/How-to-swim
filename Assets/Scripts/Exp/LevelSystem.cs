using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LevelSystem : MonoBehaviour
{
    [SerializeField] private int pearlsForFirstLevel = 3;
    [SerializeField] private int extraPearlsPerLevel = 2;
    [SerializeField] private int maxLevel = 4;       // сколько повышений до кракена
    [SerializeField] private Slider xpBar;
    [SerializeField] private UpgradeMenu upgradeMenu;

    public UnityEvent onLevelUp;   // сюда позже повесим сужение барьера
    public UnityEvent onBossTime;  // сюда позже повесим кракена

    private int level = 0;         // сколько раз уже повышали уровень

    void Start()
    {
        PearlMagnet.total = 0;     // static не сбрасывается при рестарте сцены
        UpdateBar();
    }

    int Needed()
    {
        return pearlsForFirstLevel + level * extraPearlsPerLevel;
    }

    void Update()
    {
        if (level >= maxLevel) return;

        UpdateBar();

        if (PearlMagnet.total >= Needed())
            LevelUp();
    }

    void UpdateBar()
    {
        xpBar.value = (float)PearlMagnet.total / Needed();
    }

    void LevelUp()
    {
        PearlMagnet.total -= Needed();
        level++;
        onLevelUp.Invoke();
        upgradeMenu.Show();

        if (level >= maxLevel)
            onBossTime.Invoke();
    }
}