using UnityEngine;

// Водоворот: несколько вращающихся спиральных «рук» из LineRenderer. Строятся кодом.
// Вешается на пустой объект Whirlpool в центре. Дочерний Swirl с частицами можно удалить.
public class Whirlpool : MonoBehaviour
{
    [SerializeField] int arms = 4;               // сколько рук у спирали
    [SerializeField] float outerRadius = 6f;     // внешний радиус (примерно радиус арены на боссе)
    [SerializeField] float innerRadius = 1.5f;   // где руки заканчиваются у кракена
    [SerializeField] float turns = 0.9f;         // сколько оборотов делает каждая рука
    [SerializeField] float width = 0.25f;        // толщина линии
    [SerializeField] Color color = new Color(0.85f, 0.95f, 1f, 0.55f);
    [SerializeField] float rotateSpeed = 40f;    // градусов в секунду; минус = в другую сторону
    [SerializeField] float fadeTime = 2f;
    [SerializeField] int sortingOrder = 5;       // выше воды, ниже кракена
    [SerializeField] int points = 40;
    [SerializeField] Material material;          // сюда Sprites-Default (если пусто, создастся сам)

    LineRenderer[] lines;
    float k;      // 0..1, текущая «сила» водоворота
    float target;

    void Awake()
    {
        Material mat = material != null ? material : new Material(Shader.Find("Sprites/Default"));
        float sign = Mathf.Sign(rotateSpeed);
        lines = new LineRenderer[arms];

        for (int a = 0; a < arms; a++)
        {
            GameObject go = new GameObject("Arm" + a);
            go.transform.SetParent(transform, false);

            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.material = mat;
            lr.sortingOrder = sortingOrder;
            lr.widthMultiplier = width;
            lr.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.15f)); // снаружи толще
            lr.numCapVertices = 4;
            lr.positionCount = points;

            float startAngle = a * 2f * Mathf.PI / arms;
            for (int i = 0; i < points; i++)
            {
                float u = i / (points - 1f);
                // закрутка против направления вращения: так вода будто утекает к центру
                float ang = startAngle - sign * u * turns * 2f * Mathf.PI;
                float r = Mathf.Lerp(outerRadius, innerRadius, u);
                lr.SetPosition(i, new Vector3(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, 0f));
            }
            lines[a] = lr;
        }
        Apply();
    }

    public void Appear() { target = 1f; }
    public void Vanish() { target = 0f; }

    void Update()
    {
        k = Mathf.MoveTowards(k, target, Time.deltaTime / fadeTime);
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
        Apply();
    }

    void Apply()
    {
        Color head = new Color(color.r, color.g, color.b, color.a * k);        // внешний конец
        Color tail = new Color(color.r, color.g, color.b, color.a * k * 0.2f); // у центра бледнее
        foreach (LineRenderer lr in lines)
        {
            lr.startColor = head;
            lr.endColor = tail;
        }
    }
}