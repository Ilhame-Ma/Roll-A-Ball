using UnityEngine;
using UnityEngine.SceneManagement;

public class UIVictory : MonoBehaviour
{
    public void SiguienteNivel()
    {
        CurrentLevel.nivel += 1;  
        SceneManager.LoadScene("LevelsGameScene"); 
    }

    public void IrAlMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
