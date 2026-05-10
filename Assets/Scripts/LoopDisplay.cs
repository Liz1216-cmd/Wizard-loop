using UnityEngine;
using TMPro;  
using UnityEngine.SceneManagement;
using System.Collections;  

public class LoopDisplay : MonoBehaviour
{
    public GameObject loopTextObject;     
    public TextMeshProUGUI loopTMPText;   
            

    public float displayTime = 3f;        // How long the "Loop X" text stays visible
    public float delayBeforeSceneReload = 1f;  // Time to wait before reloading the scene after the text disappears

    private bool isReloadingScene = false;

    void Start()
    {
        // Initialize the loop count if it's the first time the game is played
        if (!PlayerPrefs.HasKey("loopCount"))
        {
            PlayerPrefs.SetInt("loopCount", 0);  
            Debug.Log("First-time player, setting loopCount to 0");
        }

       
        ShowLoopText();
    }

    public void ShowLoopText()
    {
        // Get the current loop count from PlayerPrefs
        int loopCount = PlayerPrefs.GetInt("loopCount", 0); 

        // Display the loop count on the screen
        if (loopTMPText != null)
            loopTMPText.text = $"Loop {loopCount}";

        // Show the loop text UI
        if (loopTextObject != null)
        {
            loopTextObject.SetActive(true);
            Invoke(nameof(HideLoopText), displayTime);  // Hide after the display time
        }
    }


   
    void HideLoopText()
    {
        if (loopTextObject != null)
            loopTextObject.SetActive(false);
    }

    // Coroutine to delay the scene reload after the text is hidden
    private IEnumerator DelayedSceneReload()
    {
        
        yield return new WaitForSeconds(displayTime + delayBeforeSceneReload);

        
        if (!isReloadingScene)
        {
            isReloadingScene = true;
            SceneManager.LoadScene(0);  
        }
    }
}
