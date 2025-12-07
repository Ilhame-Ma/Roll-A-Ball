using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathManager : MonoBehaviour
{
    public void Reintentar()
    {
        SceneManager.LoadScene("InfiniteGameScene");
    }
    public void Volver()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
