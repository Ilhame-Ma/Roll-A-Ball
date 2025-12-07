using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Referencias")]
    public Transform pelota;
    public Transform startPoint;

    public ScoreManager scoreManager;
    public CoinManager coinManager;
    public LifeManager lifeManager; 

    void Start()
    {
        ResetPelota();
    }

    void ResetPelota()
    {
        if (pelota == null || startPoint == null) return;

        pelota.position = startPoint.position;

        Rigidbody rb = pelota.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void ResetScore()
    {
        scoreManager?.ResetScore();
    }

    void ResetCoins()
    {
        coinManager?.ResetCoins();
    }

    void ResetLives()
    {
        lifeManager?.ResetLives();
    }

    public void OnClickMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GameOver()
    {
        Debug.Log("[INF] GAME OVER : Cargando escena de muerte...");
        HighScoreManager.SaveHighScore(ScoreManager.instance.GetScore());
        SceneManager.LoadScene("DeathScene");
    }
}
