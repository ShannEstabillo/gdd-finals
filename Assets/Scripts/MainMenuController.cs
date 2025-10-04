using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayMadDriver()
    {
        SceneManager.LoadScene("Prototype 1"); // replace with actual scene name
    }

    public void PlayFlyLikeBird()
    {
        SceneManager.LoadScene("Challenge 1"); // replace with actual scene name
    }

    public void PlaySumoGame()
    {
        SceneManager.LoadScene("Challenge 4"); // replace with actual scene name
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // For testing in Editor
        #endif
    }
}