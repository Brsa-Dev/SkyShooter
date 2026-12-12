using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // L'objet touché a-t-il un composant Health ?
        Health health = other.GetComponent<Health>();   // (4)
        if (health == null) return;   // (5) pas de Health : on ignore

        health.TakeDamage(damage);   // (6)
        Destroy(gameObject);         // le projectile, ou l'ennemi kamikaze, disparaît
    }
}