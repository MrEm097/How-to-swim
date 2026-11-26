using UnityEngine;

public class AbyssVisual : MonoBehaviour
{
    public Transform darkSprite;
    public ParticleSystem foam;
    public float foamInset = 1.5f;
    public float foamDensity = 12f;   // частиц в секунду на единицу радиуса



    Abyss abyss;

    void Start() { abyss = GetComponent<Abyss>(); }

    void LateUpdate()
    {
        darkSprite.localScale = Vector3.one * abyss.Radius;

        var shape = foam.shape;
        shape.radius = abyss.Radius - foamInset;

        var emission = foam.emission;                       // НОВОЕ: плотность не падает,
        emission.rateOverTime = abyss.Radius * foamDensity; // когда круг сужается
    }
}