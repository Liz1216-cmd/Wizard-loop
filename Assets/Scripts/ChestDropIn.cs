using UnityEngine;

public class ChestDropIn : MonoBehaviour
{
    public GameObject chest;                  
    public float fallSpeed = 30f;             
    public float groundY = 0f;                
    public ParticleSystem slamEffect;       
    public AudioSource slamSound;            
    public float delayBeforeDrop = 1f;        
    public float delayBeforeActivate = 1f;    

    private bool hasLanded = false;
    private bool hasStartedDropping = false;

    void Start()
    {
        // Disable chest AI initially
        if (chest.TryGetComponent(out ChestEnemy enemyScript))
        {
            enemyScript.enabled = false;
        }

        // Start delayed for drop
        Invoke(nameof(StartDrop), delayBeforeDrop);
    }

    void StartDrop()
    {
        hasStartedDropping = true;
    }

    void Update()
    {
        if (!hasStartedDropping || hasLanded) return;

        Vector3 pos = transform.position;
        pos.y = Mathf.MoveTowards(pos.y, groundY, fallSpeed * Time.deltaTime);
        transform.position = pos;

        if (pos.y <= groundY + 0.05f)
        {
            Land();
        }
    }

    void Land()
    {
        hasLanded = true;

        if (slamEffect != null) slamEffect.Play();
        if (slamSound != null) slamSound.Play();

        Invoke(nameof(ActivateAI), delayBeforeActivate);
    }

    void ActivateAI()
    {
        if (chest.TryGetComponent(out ChestEnemy enemyScript))
        {
            enemyScript.enabled = true;
        }
        else
        {
            Debug.LogWarning("ChestEnemy script not found on chest!");
        }
    }
}
