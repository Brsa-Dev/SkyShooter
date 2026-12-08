using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 2f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Monter à chaque image
        transform.position += Vector3.up * speed * Time.deltaTime;   // (2)
    }
}