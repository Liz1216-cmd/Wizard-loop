using UnityEngine;
using System.Collections;

public class Fireball : MonoBehaviour
{
    private bool canCollide = false;
    private bool isDying = false;
    public int damage = 20; 

    void Start()
    {
        StartCoroutine(EnableCollisionAfterDelay(0.05f));
    }

    IEnumerator EnableCollisionAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        canCollide = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!canCollide || isDying)
            return;

        isDying = true;

        if (other.CompareTag("Boss"))
        {
            BossController boss = other.GetComponent<BossController>();
            if (boss != null)
            {
                //  Tell the boss a fireball hit happened
                boss.NotifyFireballHit();

                //  If boss is vulnerable, apply real damage
                boss.ApplyDamage(damage);
            }
        }

        StartCoroutine(DestroyAfterDelay());
    }

    IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(0.35f);
        Destroy(gameObject);
    }
}
