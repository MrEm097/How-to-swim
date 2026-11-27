using UnityEngine;

public class InkShot : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float damage = 1f;
    [SerializeField] float lifetime = 4f;
    [SerializeField] GameObject splashPrefab;   // необязательно: брызги при попадании

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        BoatMovement boat = other.GetComponentInParent<BoatMovement>();
        if (!boat) return;

        Health health = boat.GetComponent<Health>();
        if (health) health.TakeDamage(damage);

        if (splashPrefab)
        {
            GameObject s = Instantiate(splashPrefab, transform.position, Quaternion.identity);
            Destroy(s, 2f);
        }
        Destroy(gameObject);
    }
}