using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;


public class WinScreenManager : MonoBehaviour
{
    public GameObject winScreen;

    public void ShowWinScreen()
    {
        winScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void LoadNextLevel(){
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Stage2");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RestartGame2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Stage1");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

}
