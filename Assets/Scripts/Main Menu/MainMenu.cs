using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartStage1()
    {
        SceneManager.LoadScene("Stage1");
    }

    public void StartStage2()
    {
        SceneManager.LoadScene("Stage2");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting the game...");
        Application.Quit();
    }
}
