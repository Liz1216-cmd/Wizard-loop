using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("UI")]
    public Slider healthSlider;

    void Start()
    {
        // Set health if it was 0 or less 
        if (PlayerStats.Instance.currentHealth <= 0)
        {
            PlayerStats.Instance.ResetHealth();
        }

        // Initialize health UI
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        PlayerStats.Instance.currentHealth -= damage;
        PlayerStats.Instance.currentHealth = Mathf.Clamp(PlayerStats.Instance.currentHealth, 0, PlayerStats.Instance.maxHealth);
        UpdateHealthUI();

        if (PlayerStats.Instance.currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = PlayerStats.Instance.maxHealth;
            healthSlider.value = PlayerStats.Instance.currentHealth;
        }
    }

    void Die()
    {
        Debug.Log("Player Died. Restarting Loop...");

        // Increase loop count (only if the player has died)
        int loops = PlayerPrefs.GetInt("loopCount", 0);  
        PlayerPrefs.SetInt("loopCount", loops + 1); 

       
        PlayerStats.Instance.ResetHealth();

        // Reload the first scene to restart the loop
        SceneManager.LoadScene(0); 
    }



}
