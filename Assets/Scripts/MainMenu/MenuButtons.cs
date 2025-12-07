using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("StartMenu");
    }

    public void OpenSettings()
    {
        SceneManager.LoadScene("SettingsScene");
    }

    public void InfiniteLevel()
    {
        SceneManager.LoadScene("InfiniteGameScene");
    }

    public void Levels()
    {
        SceneManager.LoadScene("DifficultySelectScene");
    }
}
