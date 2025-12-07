using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectedDifficulty : MonoBehaviour
{
    public DifficultySettings facil;
    public DifficultySettings normal;
    public DifficultySettings dificil;

    public void ElegirFacil()
    {
        DifficultyManager.dificultadActual = Difficulty.Facil;
        DifficultyManager.ajustes = facil;
        CargarJuego();
    }

    public void ElegirNormal()
    {
        DifficultyManager.dificultadActual = Difficulty.Normal;
        DifficultyManager.ajustes = normal;
        CargarJuego();
    }

    public void ElegirDificil()
    {
        DifficultyManager.dificultadActual = Difficulty.Dificil;
        DifficultyManager.ajustes = dificil;
        CargarJuego();
    }

    void CargarJuego()
    {
        SceneManager.LoadScene("LevelsGameScene");
    }
}