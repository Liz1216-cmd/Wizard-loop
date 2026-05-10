using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public int damage = 10;
    public float lifetime = 5f;
    private GameObject owner;

    void Start()
    {
        Destroy(gameObject, lifetime); // auto destroy after time
    }

    public void SetOwner(GameObject shooter)
    {
        owner = shooter;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore collisions with shooter and enemies
        if (other.gameObject == owner || other.CompareTag("Enemy"))
            return;

        // Damage player
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);

            Destroy(gameObject); // destroy when hitting player
            return;
        }

        // Destroy on anything else walls, props, terrain
        Destroy(gameObject);
    }
}
