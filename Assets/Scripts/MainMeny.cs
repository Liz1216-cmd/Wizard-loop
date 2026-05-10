using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMeny : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("2");
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
