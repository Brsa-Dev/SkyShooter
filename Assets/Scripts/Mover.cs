using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private Vector3 direction = Vector3.up;
    [SerializeField] private float speed = 12f;

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
}