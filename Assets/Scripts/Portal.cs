using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Portal : MonoBehaviour
{
    public string nextSceneName;      
    public AudioSource portalSound;   
    public Image fadeImage;          
    public float fadeSpeed = 1f;

    private bool isFading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isFading)
        {
            StartCoroutine(LoadNextLevel());
        }
    }

    IEnumerator LoadNextLevel()
    {
        isFading = true;
        if (portalSound) portalSound.Play();

        // Fade to black
        if (fadeImage != null)
        {
            Color color = fadeImage.color;
            while (color.a < 1f)
            {
                color.a += Time.deltaTime * fadeSpeed;
                fadeImage.color = color;
                yield return null;
            }
        }

        // Wait a bit for the fade/sound
        yield return new WaitForSeconds(1f);


        SceneManager.LoadScene(nextSceneName);
    }
}
