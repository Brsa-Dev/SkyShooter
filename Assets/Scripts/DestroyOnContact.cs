using UnityEngine;

public class DestroyOnContact : MonoBehaviour
{
    [SerializeField] private string targetTag = "Enemy";
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}