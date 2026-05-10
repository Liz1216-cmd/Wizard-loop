using UnityEngine;

public class ChestEnemy : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 5;
    private int currentHealth;

    [Header("Detection & Movement")]
    public Transform player;
    public float detectionDelay = 3f;
    public float runSpeed = 5f;
    public float attackRange = 2f;

    [Header("Combat")]
    public int damageAmount = 1;
    private PlayerHealth playerHealth;

    [Header("Animation")]
    public Animator animator;

    private bool isDead = false;
    private bool isChasing = false;
    private bool isInvulnerable = true;
    private float detectionTimer = 0f;

    private float attackCooldown = 1f;
    private float lastAttackTime = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        isInvulnerable = true;

        if (animator != null)
            animator.SetBool("IsRunning", false);

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (isDead || player == null) return;

        detectionTimer += Time.deltaTime;

        if (!isChasing && detectionTimer >= detectionDelay)
        {
            isChasing = true;
            isInvulnerable = false;
            animator.SetBool("IsRunning", true);
        }

        if (isChasing)
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance > attackRange)
            {
                MoveTowardsPlayer();
                animator.ResetTrigger("Attack");
                animator.SetBool("IsRunning", true);
            }
            else
            {
                animator.SetBool("IsRunning", false);
                animator.SetTrigger("Attack");

                AttackPlayer();
            }
        }
    }

    void MoveTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
        transform.position += direction * runSpeed * Time.deltaTime;
    }

    void AttackPlayer()
    {
        if (Time.time - lastAttackTime >= attackCooldown && playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
            lastAttackTime = Time.time;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FireBall"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead || isInvulnerable)
            return;

        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (animator != null)
        {
            animator.SetBool("IsDead", true);
            animator.SetBool("IsRunning", false);
            animator.ResetTrigger("Attack");
        }

        // Let the EnemyManager know this enemy died
        EnemyManager manager = FindObjectOfType<EnemyManager>();
        if (manager != null)
            manager.EnemyDied();
        else
            Debug.LogWarning("EnemyManager not found in scene.");

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 0.8f);  // delay so death animation can play
    }

}
