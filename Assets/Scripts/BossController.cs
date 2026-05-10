using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 200;
    public int currentHealth;

    public BossHealthUI bossHealthUI;

    [Header("Attack / Timing")]
    public GameObject bossProjectilePrefab;
    public Transform firePoint;
    public float attackCooldownMin = 2f;
    public float attackCooldownMax = 5f;
    public int attackDamage = 10;

    [Header("Attack animation lengths")]
    public float attack01Duration = 1.2f;
    public float attack02Duration = 1.6f;

    [Header("Chained Attack Settings")]
    public int minChainCount = 3;
    public int maxChainCount = 5;
    public float chainDelay = 0.3f;

    [Header("Dizzy / Vulnerability")]
    public int hitsToDizzy = 5;
    public string playerTag = "Player";
    public float recoverDuration = 1.0f;

    [Header("Screen Shake")]
    public Camera mainCamera;
    public float baseShakeIntensity = 0.2f;
    public float midShakeIntensity = 0.35f;
    public float rageShakeIntensity = 0.6f;
    public float shakeDuration = 0.15f;

    [Header("Debug / Settings")]
    public bool startOnAwake = true;

    private Animator animator;
    private bool isAlive = true;
    private bool isBusy = false;
    private int fireballHitCount = 0;
    private bool isVulnerable = false;
    private Coroutine attackLoopCoroutine;
    private Coroutine dizzyCoroutine;
    private float baseAttackCooldownMin;
    private float baseAttackCooldownMax;
    private Transform player;

    void Awake()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;

        baseAttackCooldownMin = attackCooldownMin;
        baseAttackCooldownMax = attackCooldownMax;

        if (mainCamera == null)
            mainCamera = Camera.main;

        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Start()
    {
        if (startOnAwake)
            StartBehavior();
    }

    public void StartBehavior()
    {
        if (!isAlive) return;
        if (attackLoopCoroutine != null) StopCoroutine(attackLoopCoroutine);
        attackLoopCoroutine = StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (isAlive)
        {
            if (!isBusy && !isVulnerable)
            {
                float wait = Random.Range(attackCooldownMin, attackCooldownMax);
                yield return new WaitForSeconds(wait);

                if (!isBusy && !isVulnerable && isAlive)
                    ChooseAndPerformAttack();
            }
            else yield return null;
        }
    }

    void ChooseAndPerformAttack()
    {
        if (!isAlive || isVulnerable) return;

        float hpPercent = (float)currentHealth / maxHealth;
        bool canUseSpecial = hpPercent <= 0.5f;

        // Faster attacks at lower HP
        if (hpPercent <= 0.5f && hpPercent > 0.2f)
        {
            attackCooldownMin = baseAttackCooldownMin * 0.7f;
            attackCooldownMax = baseAttackCooldownMax * 0.7f;
        }
        else if (hpPercent <= 0.2f)
        {
            attackCooldownMin = baseAttackCooldownMin * 0.4f;
            attackCooldownMax = baseAttackCooldownMax * 0.4f;
        }
        else
        {
            attackCooldownMin = baseAttackCooldownMin;
            attackCooldownMax = baseAttackCooldownMax;
        }

        float roll = Random.value;

        if (canUseSpecial && roll < 0.3f)
            StartCoroutine(DoAttack02()); // spread
        else if (roll < 0.7f)
            StartCoroutine(DoChainedAttack());
        else
            StartCoroutine(DoSingleAttack());
    }

    IEnumerator DoSingleAttack()
    {
        if (player == null) yield break;

        isBusy = true;
        animator.SetTrigger("Attack01");
        yield return new WaitForSeconds(0.15f);

        SpawnProjectile(attackDamage, player);

        ShakeCamera();
        yield return new WaitForSeconds(attack01Duration);
        isBusy = false;
    }

    IEnumerator DoChainedAttack()
    {
        if (player == null) yield break;

        isBusy = true;
        int shots = Random.Range(minChainCount, maxChainCount + 1);

        for (int i = 0; i < shots; i++)
        {
            animator.SetTrigger("Attack01");
            yield return new WaitForSeconds(0.15f);

            SpawnProjectile(attackDamage, player);
            ShakeCamera();
            yield return new WaitForSeconds(chainDelay);
        }

        yield return new WaitForSeconds(Mathf.Max(0f, attack01Duration - chainDelay));
        isBusy = false;
    }

    IEnumerator DoAttack02()
    {
        if (player == null) yield break;

        isBusy = true;
        animator.SetTrigger("Attack02ST");
        yield return new WaitForSeconds(0.3f);

        int spreadCount = 5;
        float spreadAngle = 45f;

        for (int i = 0; i < spreadCount; i++)
        {
            float angleStep = spreadAngle / (spreadCount - 1);
            float angle = -spreadAngle / 2 + i * angleStep;

            Quaternion rotation = Quaternion.Euler(0, angle, 0) * firePoint.rotation;
            Vector3 dir = rotation * Vector3.forward;

            GameObject go = Instantiate(bossProjectilePrefab, firePoint.position, rotation);
            BossFireball bf = go.GetComponent<BossFireball>();
            if (bf != null)
                bf.Initialize(attackDamage * 2, playerTag, null, dir);
        }

        ShakeCamera();
        yield return new WaitForSeconds(attack02Duration + 0.5f);
        isBusy = false;
    }

    void SpawnProjectile(int damage, Transform targetTransform)
    {
        if (bossProjectilePrefab == null || firePoint == null || targetTransform == null) return;

        Vector3 targetDir = (targetTransform.position - firePoint.position).normalized;
        targetDir.y = 0f;
        firePoint.rotation = Quaternion.LookRotation(targetDir);

        GameObject go = Instantiate(bossProjectilePrefab, firePoint.position, firePoint.rotation);
        BossFireball bf = go.GetComponent<BossFireball>();
        if (bf != null)
            bf.Initialize(damage, playerTag, targetTransform);
    }

    void ShakeCamera()
    {
        if (mainCamera == null) return;
        StartCoroutine(CameraShake());
    }

    IEnumerator CameraShake()
    {
        Vector3 originalPos = mainCamera.transform.localPosition;
        float elapsed = 0f;

        float hpPercent = (float)currentHealth / maxHealth;
        float intensity = baseShakeIntensity;
        if (hpPercent <= 0.2f) intensity = rageShakeIntensity;
        else if (hpPercent <= 0.5f) intensity = midShakeIntensity;

        while (elapsed < shakeDuration)
        {
            mainCamera.transform.localPosition = originalPos + new Vector3(
                Random.Range(-1f, 1f) * intensity,
                Random.Range(-1f, 1f) * intensity,
                0);
            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.localPosition = originalPos;
    }

    public void NotifyFireballHit()
    {
        if (!isAlive) return;

        fireballHitCount++;
        if (!isVulnerable && fireballHitCount >= hitsToDizzy)
        {
            if (dizzyCoroutine == null)
                dizzyCoroutine = StartCoroutine(EnterDizzy());
        }
        else if (isVulnerable)
        {
            ExitDizzy();
        }
        else
        {
            animator.SetTrigger("GetHit");
        }
    }

    IEnumerator EnterDizzy()
    {
        isBusy = true;
        isVulnerable = true;
        animator.SetTrigger("Dizzy");
        while (isVulnerable) yield return null;
        dizzyCoroutine = null;
    }

    void ExitDizzy()
    {
        isVulnerable = false;
        fireballHitCount = 0;
        animator.SetTrigger("Recover");
        StartCoroutine(ResumeAfterRecover());
    }

    IEnumerator ResumeAfterRecover()
    {
        yield return new WaitForSeconds(recoverDuration);
        isBusy = false;
    }

    public void ApplyDamage(int amount)
    {
        if (!isAlive || !isVulnerable) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        animator.SetTrigger("GetHit");

        if (currentHealth <= 0) Die();
    }

    public void Die()
    {
        if (!isAlive) return;
        isAlive = false;
        isBusy = true;
        animator.SetTrigger("Die");

        // Disable attack loop and other behaviors
        if (attackLoopCoroutine != null)
        {
            StopCoroutine(attackLoopCoroutine);
            attackLoopCoroutine = null;
        }

        // Call a method in the BossHealthUI to handle the disappearance and door opening
        StartCoroutine(HandleDeathAndNotifyDoor());
    }

    private IEnumerator HandleDeathAndNotifyDoor()
    {
        // Wait for 1.5 seconds before making the boss disappear
        yield return new WaitForSeconds(1.5f);

        // Make the boss disappear
        gameObject.SetActive(false);

        // Notify the BossHealthUI to trigger the door animation
        if (bossHealthUI != null)
        {
            bossHealthUI.TriggerDoorOpen();
        }
    }

}
