using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenu : MonoBehaviour
{
    [SerializeField] private List<UpgradeSO> allUpgrades;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] buttons;       // 3 кнопки
    [SerializeField] private TMP_Text[] buttonTexts; // текст на каждой кнопке
    [SerializeField] private Image[] buttonIcons;    // Image-иконка на каждой кнопке

    private List<UpgradeSO> pool;
    private GameObject boat;

    void Awake()
    {
        pool = new List<UpgradeSO>(allUpgrades);
        boat = GameObject.FindGameObjectWithTag("Player");
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Show()
    {
        List<UpgradeSO> options = new List<UpgradeSO>(pool);

        for (int i = 0; i < buttons.Length; i++)
        {
            if (options.Count == 0)
            {
                buttons[i].gameObject.SetActive(false);
                continue;
            }

            int index = Random.Range(0, options.Count);
            UpgradeSO upgrade = options[index];
            options.RemoveAt(index);

            buttons[i].gameObject.SetActive(true);
            buttonTexts[i].text = upgrade.title + "\n" + upgrade.description;
            buttonIcons[i].sprite = upgrade.icon;
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => Choose(upgrade));
        }

        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    void Choose(UpgradeSO upgrade)
    {
        upgrade.Apply(boat);
        pool.Remove(upgrade);
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}