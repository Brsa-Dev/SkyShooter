using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Appelée par D'AUTRES scripts : elle doit être visible de l'extérieur
    public void TakeDamage(int amount)   // (1)
    {
        currentHealth -= amount;   // (2)
        Debug.Log(name + " : " + currentHealth + "/" + maxHealth + " PV");

        if (currentHealth <= 0)
        {
           Die();   // (3)
        }
    }

    private void Die()
    {
        Destroy(gameObject);
        // Plus tard : explosion, score, Game Over...
    }
}