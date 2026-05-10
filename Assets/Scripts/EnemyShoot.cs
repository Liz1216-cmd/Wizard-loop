using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public float projectileSpeed = 15f;
    public float fireRate = 2f;
    [Header("Timing")]
    public float startDelay = 3f; 

    [Header("Animation")]
    public Animator animator;

    private Transform player;
    private float nextFireTime = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;

        // Smoothly rotate enemy toward the player
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

      
     
        if (Time.time < startDelay) return;

        // Fire when ready
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        
        if (animator != null)
            animator.SetTrigger("Shoot");

        // shoot point faces the player directly
        if (shootPoint != null && player != null)
        {
            shootPoint.LookAt(player.position + Vector3.up * 1.5f); // aim at chest/head height
        }

        
        Vector3 spawnPos = shootPoint.position + shootPoint.forward * 0.2f;

       
        GameObject proj = Instantiate(projectilePrefab, spawnPos, shootPoint.rotation);

        // Ignore collision with the enemy that fired it
        Collider myCollider = GetComponent<Collider>();
        Collider projCollider = proj.GetComponent<Collider>();
        if (myCollider != null && projCollider != null)
            Physics.IgnoreCollision(projCollider, myCollider);

        // Assign owner reference 
        EnemyProjectile projectileScript = proj.GetComponent<EnemyProjectile>();
        if (projectileScript != null)
            projectileScript.SetOwner(gameObject);

        
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.velocity = shootPoint.forward * projectileSpeed;
    }
}
