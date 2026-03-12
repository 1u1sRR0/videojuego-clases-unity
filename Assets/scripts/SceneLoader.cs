using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadVictory()
    {
        SceneManager.LoadScene("Victory");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}