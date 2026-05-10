using UnityEngine;

public class BossManager : MonoBehaviour
{
    public Animator[] animators;     
    public string bossTag = "Boss";  
    public string animationTrigger = "IsOpen"; 

    private bool bossDead = false; 

    void Update()
    {
        
        GameObject boss = GameObject.FindGameObjectWithTag(bossTag);

        // If boss is not found and we haven't triggered the animation yet, trigger it
        if (boss == null && !bossDead)
        {
            bossDead = true;  // Set to true to avoid triggering the animation repeatedly
            TriggerAnimation();  // Trigger the animation
        }
    }

   
    void TriggerAnimation()
    {
       
        foreach (Animator anim in animators)
        {
            anim.SetBool(animationTrigger, true);  // Open the door or trigger any other animation
        }

       
        Debug.Log("Boss is dead or no longer in the scene. Triggering animation...");
    }
}
