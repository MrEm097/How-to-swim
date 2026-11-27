using UnityEngine;

// Вода краснеет с каждым уровнем: 1 уровень - как есть, на боссе - тёмно-красная.
// После победы Restore() плавно возвращает цвет.
public class WaterTint : MonoBehaviour
{
    [SerializeField] int levelsToBoss = 4;          // столько повышений до босса (как maxLevel в LevelSystem)
    [SerializeField] float transitionTime = 2.5f;   // за сколько секунд вода меняет цвет на один уровень

    [Header("Цвета на боссе")]
    [SerializeField] Color bossWaterColor = new Color(0.30f, 0.02f, 0.04f); // фон воды (тёмно-красный)
    [SerializeField] Color bossWaveColor = new Color(0.75f, 0.12f, 0.12f);  // спрайты волн (ярче фона)

    [Header("Что красить")]
    [SerializeField] Camera cam;                    // если вода = фон камеры (пусто = Main Camera)
    [SerializeField] SpriteRenderer[] waveSprites;  // спрайты воды/волн, если они есть

    Color camStart;
    Color[] spriteStart;
    int level;
    float shown;          // сколько красноты показано сейчас: 0..1
    bool restoring;
    float restoreTime = 3f;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        camStart = cam.backgroundColor;

        spriteStart = new Color[waveSprites.Length];
        for (int i = 0; i < waveSprites.Length; i++)
            spriteStart[i] = waveSprites[i].color;
    }

    // Повесь на LevelSystem -> On Level Up
    public void LevelUp()
    {
        level++;
    }

    // Вызывается из BossFight после победы: вода плавно возвращает цвет за time секунд
    public void Restore(float time)
    {
        level = 0;
        restoring = true;
        restoreTime = Mathf.Max(0.1f, time);
    }

    void Update()
    {
        float target = Mathf.Clamp01((float)level / levelsToBoss);
        float speed = restoring ? 1f / restoreTime : (1f / levelsToBoss) / transitionTime;
        shown = Mathf.MoveTowards(shown, target, speed * Time.unscaledDeltaTime);

        cam.backgroundColor = Color.Lerp(camStart, bossWaterColor, shown);

        for (int i = 0; i < waveSprites.Length; i++)
        {
            Color c = Color.Lerp(spriteStart[i], bossWaveColor, shown);
            c.a = spriteStart[i].a; // прозрачность волн не трогаем
            waveSprites[i].color = c;
        }
    }
}