using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public float damage = 5f;
    public float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Logic gây sát thương cho người chơi
    }
}