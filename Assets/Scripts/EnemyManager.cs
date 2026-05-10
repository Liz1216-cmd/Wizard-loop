using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public Animator[] animators;     
    public GameObject portal;        
    private int totalEnemies;

    void Start()
    {
        // Count all enemies in the scene (tagged "Enemy")
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;

        // Hide the portal at the start
        if (portal != null)
            portal.SetActive(false);
    }

    
    public void EnemyDied()
    {
        totalEnemies--;

        if (totalEnemies <= 0)
        {
            OpenAll();

            // Show the portal when all enemies are dead
            if (portal != null)
                portal.SetActive(true);
        }
    }

    void OpenAll()
    {
        foreach (Animator anim in animators)
        {
            anim.SetBool("IsOpen", true);
        }
    }
}
