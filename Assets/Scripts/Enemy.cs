using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    public int maxHealth = 3;          // takes 2–3 hits to die
    private int currentHealth;

    [Header("References")]
    private EnemyManager manager;      // reference to the manager

    void Start()
    {
        currentHealth = maxHealth;
        manager = FindObjectOfType<EnemyManager>();
    }

    // Detect collision with a FireBall
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FireBall"))
        {
            TakeDamage(1);
        }
        // destroy the fireball on impact
        Destroy(other.gameObject);
    }



  
    void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

   
    void Die()
    {
        if (manager != null)
        {
            manager.EnemyDied();
        }

        Destroy(gameObject); 
    }
}
