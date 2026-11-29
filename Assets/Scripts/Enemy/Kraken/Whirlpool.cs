using UnityEngine;

// Водоворот на частицах: частицы стартуют по кругу у внешнего радиуса и по спирали едут к центру,
// за каждой тянется хвост (Trails): из хвостов получаются закрученные "руки".
// Вешается на пустой объект Whirlpool в центре (Position Z = 0!). Систему частиц создаёт сам.
// При Appear() радиус берётся у Abyss, так что водоворот всегда совпадает с красным кругом.
public class Whirlpool : MonoBehaviour
{
    [SerializeField] float outerRadius = 6f;     // запасной радиус, если Abyss не найден
    [SerializeField] float edgeMargin = 0.3f;    // на сколько меньше радиуса Abyss (чтобы не вылезать за кромку)
    [SerializeField] float innerRadius = 1.5f;   // докуда доезжают (у пасти кракена)
    [SerializeField] float orbitSpeed = 2f;      // скорость кружения; минус = в другую сторону
    [SerializeField] float lifetime = 2f;        // сколько секунд частица едет до центра
    [SerializeField] float particlesPerSecond = 40f;
    [SerializeField] float width = 0.25f;        // толщина хвоста
    [SerializeField] float trailLength = 0.4f;   // длина хвоста (доля жизни частицы, 0..1)
    [SerializeField] Color color = new Color(1f, 0.47f, 0.47f, 0.55f);
    [SerializeField] float fadeTime = 2f;
    [SerializeField] int sortingOrder = -6;
    [SerializeField] Material material;          // Sprites-Default (если пусто, создастся сам)

    ParticleSystem ps;
    float k;       // 0..1, текущая "сила" водоворота
    float target;

    void Awake()
    {
        Material mat = material != null ? material : new Material(Shader.Find("Sprites/Default"));

        GameObject go = new GameObject("Swirl");
        go.transform.SetParent(transform, false);
        ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // настраивать можно только остановленную

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 600;

        var emission = ps.emission;
        emission.rateOverTime = 0f; // включается в Update через Appear()

        // старт: по окружности внешнего радиуса (только по краю, не внутри)
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radiusThickness = 0f;

        // движение: кружим вокруг центра + едем к центру
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.Local;
        vel.x = 0f;
        vel.y = 0f;
        vel.z = 0f;
        vel.orbitalZ = orbitSpeed;

        SetRadius(outerRadius);

        // плавно появляется и тает, чтобы хвосты не вспыхивали
        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        // хвосты: они и есть "руки" спирали
        var trails = ps.trails;
        trails.enabled = true;
        trails.mode = ParticleSystemTrailMode.PerParticle;
        trails.ratio = 1f;
        trails.lifetime = trailLength;
        trails.minVertexDistance = 0.1f;
        trails.dieWithParticles = false;
        trails.sizeAffectsWidth = false;
        trails.inheritParticleColor = true;
        trails.widthOverTrail = new ParticleSystem.MinMaxCurve(width, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.None; // сами частицы не рисуем, только хвосты
        r.trailMaterial = mat;
        r.material = mat;
        r.sortingOrder = sortingOrder;

        ps.Play();
    }

    // радиус старта + скорость к центру, чтобы частица доезжала до innerRadius ровно за lifetime
    void SetRadius(float r)
    {
        var shape = ps.shape;
        shape.radius = r;
        var vel = ps.velocityOverLifetime;
        vel.radial = -(r - innerRadius) / lifetime;
    }

    public void Appear()
    {
        Abyss abyss = FindFirstObjectByType<Abyss>();
        float r = abyss != null ? abyss.Radius - edgeMargin : outerRadius;
        SetRadius(Mathf.Max(r, innerRadius + 1f));
        target = 1f;
    }

    public void Vanish() { target = 0f; }

    // Для проверки: в Play Mode ПКМ по заголовку компонента Whirlpool -> Test Appear
    [ContextMenu("Test Appear")]
    void TestAppear() { Appear(); }

    void Update()
    {
        k = Mathf.MoveTowards(k, target, Time.deltaTime / fadeTime);
        var emission = ps.emission;
        emission.rateOverTime = particlesPerSecond * k;
    }
}