using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public ObstaculesGeneratorLevels generador;
    public Transform pelota;
    public Transform startPoint;
    public GameObject panelVictoria;

    public ScoreManager scoreManager;
    public CoinManager coinManager;

    void Start()
    {
        Debug.Log("[DBG] LevelManager Iniciado en objeto: " + gameObject.name);

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (generador != null)
            generador.GenerarNuevoNivel();
        else
            Debug.LogError("[ERROR] LevelManager no tiene asignado el GeneradorDeObstaculosPorNivel.");
    }

    public void OnLevelComplete_ShowVictory()
    {
        if (panelVictoria != null)
            panelVictoria.SetActive(true);
    }
    public void OnClickSiguiente()
    {
        int nivel = DifficultyManager.NivelActual + 1;
        DifficultyManager.SetNivel(DifficultyManager.dificultadActual, nivel);

        if (panelVictoria != null) panelVictoria.SetActive(false);
        ResetCoins();
        ResetScore();
        ResetPelota();

        generador.GenerarNuevoNivel();
    }


    public void OnClickMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void ResetPelota()
    {
        if (pelota == null || startPoint == null) return;

        pelota.position = startPoint.position;

        var rb = pelota.GetComponent<Rigidbody>();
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
}
