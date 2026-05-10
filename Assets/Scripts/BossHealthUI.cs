using UnityEngine;
using UnityEngine.UI;


public class BossHealthUI : MonoBehaviour
{
    [Header("References")]
    public Slider healthSlider;
    public BossController boss;
    public Animator doorAnimator;  
    public float smoothSpeed = 5f; 

    private float targetHealthValue;
    private bool isBossDead = false;  

    void Start()
    {
        if (boss != null)
        {
            healthSlider.maxValue = boss.maxHealth;
            healthSlider.value = boss.currentHealth;
            targetHealthValue = boss.currentHealth;
        }
    }

    void Update()
    {
        if (boss == null || !boss.isActiveAndEnabled)
        {
            healthSlider.gameObject.SetActive(false);
            return;
        }

        // Update target health value from boss
        targetHealthValue = boss.currentHealth;

       
        healthSlider.value = Mathf.Lerp(healthSlider.value, targetHealthValue, Time.deltaTime * smoothSpeed);

        // Check if the boss is dead and handle the UI 
        if (boss.currentHealth <= 0 && !isBossDead)
        {
            isBossDead = true;
        }
    }

    //trigger the door opening animation
    public void TriggerDoorOpen()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetBool("IsOpen", true);
        }
    }
}
