using UnityEngine;

public class DeathEffect : MonoBehaviour
{
    [SerializeField] private GameObject effectPrefab;

    public void Play()
    {
        // Indice : c'est exactement ce que fait ton Player quand il tire une balle.
        // Où doit apparaître l'explosion ?
        Instantiate(effectPrefab, transform.position, Quaternion.identity);
    }
}