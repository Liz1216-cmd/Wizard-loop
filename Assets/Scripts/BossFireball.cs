using UnityEngine;

public class BossFireball : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public float lifeTime = 6f;

    [Header("Homing Settings")]
    [Tooltip("Higher values = stronger homing toward the player")]
    [Range(0.1f, 20f)]
    public float homingStrength = 5f;

    private int damage = 10;
    private string playerTag = "Player";

    private Rigidbody rb;
    private Transform target;
    private bool isHoming = false;
    private Vector3 straightDirection;

    private float homingTime = 0f;
    public float maxHomingTime = 0.5f; // homing only lasts 0.5s

    public float minY = 2f; // minimum Y position

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    
    public void Initialize(int damageAmount, string playerTagName, Transform targetTransform = null, Vector3? direction = null)
    {
        damage = damageAmount;
        playerTag = playerTagName;

        if (targetTransform != null)
        {
            isHoming = true;
            target = targetTransform;
        }
        else if (direction.HasValue)
        {
            isHoming = false;
            straightDirection = direction.Value.normalized;
        }
        else
        {
            // Default aim at player if exists
            GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
            if (playerObj != null)
            {
                isHoming = true;
                target = playerObj.transform;
            }
            else
            {
                isHoming = false;
                straightDirection = transform.forward;
            }
        }

       
        rb.velocity = (isHoming && target != null ? (target.position - transform.position).normalized : straightDirection) * speed;

        Destroy(gameObject, lifeTime);
    }




    void FixedUpdate()
    {
        if (rb == null) return;

        if (isHoming && target != null && homingTime < maxHomingTime)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            rb.velocity = Vector3.Lerp(rb.velocity, dir * speed, homingStrength * Time.fixedDeltaTime);

            if (rb.velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(rb.velocity.normalized);

            homingTime += Time.fixedDeltaTime;
        }
        else
        {
            // Continue straight after homing stops
            rb.velocity = rb.velocity.normalized * speed;
            if (rb.velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(rb.velocity.normalized);
        }

        // Clamp Y so bullet doesn’t go below minY
        Vector3 pos = transform.position;
        if (pos.y < minY) pos.y = minY;
        transform.position = pos;
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignore boss itself
        if (other.CompareTag("Boss")) return;

        // Damage player
        if (other.CompareTag(playerTag))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        
        if (other.CompareTag("Obstacle") || other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

}
