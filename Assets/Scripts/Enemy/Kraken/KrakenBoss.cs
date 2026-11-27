using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Кракен-босс: машет щупальцами, всплывает из-под воды (голубой цвет -> обычный) и уходит обратно.
// Вешается на объект со спрайтом кракена (у него в иерархии дети bone_1, bone_2 ...).
public class KrakenBoss : MonoBehaviour
{
    [Header("Щупальца")]
    [SerializeField] Transform skeleton;      // объект, у которого дети bone_*; пусто = этот же объект
    [SerializeField] float amplitude = 12f;   // размах каждой кости в градусах (к кончику растёт)
    [SerializeField] float speed = 1.6f;      // скорость махания
    [SerializeField] float delay = 0.5f;      // сдвиг волны от кости к кости

    [Header("Всплытие и погружение")]
    [SerializeField] float appearTime = 3f;
    [SerializeField] float diveTime = 2.5f;
    [SerializeField] Color underwaterColor = new Color(0.45f, 0.65f, 0.9f, 0f); // цвет «под водой»

    List<Transform[]> chains = new List<Transform[]>();
    List<Quaternion[]> baseRot = new List<Quaternion[]>();
    SpriteRenderer[] renderers;
    Color[] normalColors;
    float strength; // 0..1, насколько сильно машет щупальцами
    float animTime;

    void Awake()
    {
        if (skeleton == null) skeleton = transform;

        // каждая кость-корень, у которой есть дети, = одно щупальце; идём по цепочке вниз
        foreach (Transform child in skeleton)
        {
            if (!child.name.StartsWith("bone") || child.childCount == 0) continue;

            List<Transform> chain = new List<Transform>();
            for (Transform b = child; b != null; b = b.childCount > 0 ? b.GetChild(0) : null)
                chain.Add(b);

            Quaternion[] rots = new Quaternion[chain.Count];
            for (int i = 0; i < chain.Count; i++) rots[i] = chain[i].localRotation;

            chains.Add(chain.ToArray());
            baseRot.Add(rots);
        }

        if (chains.Count == 0)
            Debug.LogWarning("KrakenBoss: щупальца не найдены. Перетащи в поле Skeleton объект со спрайтом, у которого дети bone_*");

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        normalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) normalColors[i] = renderers[i].color;
    }

    void Update()
    {
        animTime += Time.deltaTime * speed;

        for (int i = 0; i < chains.Count; i++)
        {
            Transform[] chain = chains[i];
            for (int j = 0; j < chain.Length; j++)
            {
                float k = (j + 1f) / chain.Length; // у кончика размах больше
                float a = Mathf.Sin(animTime - j * delay + i * 1.7f) * amplitude * k * strength;
                chain[j].localRotation = baseRot[i][j] * Quaternion.Euler(0f, 0f, a);
            }
        }
    }

    // k = 0: «под водой» (голубой, прозрачный), k = 1: обычный цвет
    void SetTint(float k)
    {
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].color = Color.Lerp(underwaterColor, normalColors[i], k);
    }

    // Запускается из BossFight: кракен сразу большой и всплывает, меняя цвет
    public IEnumerator Appear()
    {
        // чуть-чуть прячемся, чтобы Health успел запомнить нормальный цвет (для красной вспышки)
        foreach (SpriteRenderer r in renderers) r.enabled = false;
        yield return new WaitForSeconds(0.1f);
        SetTint(0f);
        foreach (SpriteRenderer r in renderers) r.enabled = true;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / appearTime;
            float e = 1f - (1f - t) * (1f - t); // быстро в начале, плавно в конце
            SetTint(e);
            strength = e;
            yield return null;
        }
        SetTint(1f);
        strength = 1f;
    }

    // Кракен уходит под воду: снова голубеет и растворяется
    public IEnumerator Dive()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / diveTime;
            float e = Mathf.SmoothStep(0f, 1f, t);
            SetTint(1f - e);
            strength = 1f - e * 0.5f;
            yield return null;
        }
        gameObject.SetActive(false);
    }
}