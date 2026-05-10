using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{

    public float delayBeforeLoad = 15f;
    public string sceneToLoad = "SampleScene";
    void Start()
    {
        // Start the coroutine when the scene starts
        StartCoroutine(LoadSceneAfterDelay());
    }

    IEnumerator LoadSceneAfterDelay()
    {
       
        yield return new WaitForSeconds(delayBeforeLoad);

     if(!string.IsNullOrEmpty(sceneToLoad))
     {
            SceneManager.LoadScene(sceneToLoad);
     }
     else
     {
           Debug.LogError("Didnt specify right scene Name");
     }

        
    }
}
