using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{

    
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void InstructGame()
    {
        SceneManager.LoadScene("InstuctionScene");
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
