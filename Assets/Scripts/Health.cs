using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int scoreValue = 0;
    [SerializeField] private UnityEvent onDeath;
    [SerializeField] private UnityEvent<int, int> onHealthChanged;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        onHealthChanged.Invoke(currentHealth, maxHealth);
    }

    // Appelée par D'AUTRES scripts : elle doit être visible de l'extérieur
    public void TakeDamage(int amount)   // (1)
    {
        currentHealth -= amount;   // (2)
        onHealthChanged.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
           Die();   // (3)
        }
    }

    private void Die()
    {
        if (scoreValue > 0)
        {
            GameManager.Instance.AddScore(scoreValue);   // (4)
        }

        onDeath.Invoke();   // == notify()

        Destroy(gameObject);
    }
}