using UnityEngine;

public class ChestAI : MonoBehaviour
{
    public float detectionDelay = 3f;
    public float moveSpeed = 3f;
    public float attackRange = 2f;
    public float maxHealth = 100f;
    public Transform player;

    private Animator animator;
    private float health;
    private float timer = 0f;
    private bool isDead = false;
    private bool isMoving = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        health = maxHealth;

        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsDead", false);

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        timer += Time.deltaTime;

        // After delay, start moving toward player
        if (!isMoving && timer >= detectionDelay)
        {
            isMoving = true;
            animator.SetBool("IsRunning", true);
        }

        if (isMoving)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0f; // Ignore vertical difference
            transform.LookAt(player.position);

            float distance = Vector3.Distance(transform.position, player.position);

            if (distance > attackRange)
            {
                animator.SetBool("IsAttacking", false);
                transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
            }
            else
            {
                // Stop to attack
                animator.SetBool("IsAttacking", true);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        animator.SetBool("IsDead", true);
        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", false);
       
        Destroy(gameObject, 5f);
    }
}
