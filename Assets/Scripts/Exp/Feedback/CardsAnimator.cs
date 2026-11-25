using System.Collections;
using UnityEngine;

public class CardsAnimator : MonoBehaviour
{
    [SerializeField] private RectTransform[] cards;                       // 3 карты слева направо
    [SerializeField] private Vector2 cardSize = new Vector2(300, 450);   // размер карты
    [SerializeField] private float spacing = 40f;                         // расстояние между картами
    [SerializeField] private float startOffset = 900f;                    // на сколько ниже центра они стартуют
    [SerializeField] private float duration = 0.4f;                       // сколько едет одна карта
    [SerializeField] private float delayBetween = 0.1f;                   // пауза между картами

    void OnEnable()
    {
        StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        // сколько карт сейчас показано (в пуле может остаться меньше 3)
        int count = 0;
        foreach (RectTransform c in cards)
            if (c.gameObject.activeSelf) count++;

        Vector2[] targets = new Vector2[cards.Length];
        int shown = 0;

        // 1. ставим размер и прячем карты внизу
        for (int i = 0; i < cards.Length; i++)
        {
            if (!cards[i].gameObject.activeSelf) continue;

            float x = (shown - (count - 1) / 2f) * (cardSize.x + spacing);
            targets[i] = new Vector2(x, 0f);
            shown++;

            cards[i].anchorMin = new Vector2(0.5f, 0.5f);
            cards[i].anchorMax = new Vector2(0.5f, 0.5f);
            cards[i].pivot = new Vector2(0.5f, 0.5f);
            cards[i].sizeDelta = cardSize;
            cards[i].anchoredPosition = targets[i] + Vector2.down * startOffset;
        }

        // 2. по очереди выдвигаем
        for (int i = 0; i < cards.Length; i++)
        {
            if (!cards[i].gameObject.activeSelf) continue;

            StartCoroutine(Slide(cards[i], targets[i]));
            yield return new WaitForSecondsRealtime(delayBetween);
        }
    }

    IEnumerator Slide(RectTransform card, Vector2 target)
    {
        Vector2 start = target + Vector2.down * startOffset;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float k = Mathf.Clamp01(t);
            float eased = 1f - Mathf.Pow(1f - k, 3f);   // быстро в начале, плавно тормозит у центра
            card.anchoredPosition = Vector2.LerpUnclamped(start, target, eased);
            yield return null;
        }

        card.anchoredPosition = target;
    }
}