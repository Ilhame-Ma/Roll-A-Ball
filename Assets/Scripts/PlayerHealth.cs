using UnityEngine;

[RequireComponent(typeof(BallMovements))]
public class PlayerHealth : MonoBehaviour
{
    public int vidas = 3;
    public float invencibleTiempo = 1f; 

    private bool muerto = false;

    public void QuitarVida(int cantidad = 1)
    {
        if (muerto) return;

        vidas -= cantidad;

        if (LifeManager.instance != null)
            LifeManager.instance.LoseLife();

        if (vidas <= 0)
        {
            Morir();
        }
        else
        {
            if (invencibleTiempo > 0f)
                StartCoroutine(TemporalInvencible(invencibleTiempo));
        }
    }

    System.Collections.IEnumerator TemporalInvencible(float t)
    {
        muerto = true;
        yield return new WaitForSeconds(t);
        muerto = false;
    }

    void Morir()
    {
        muerto = true;

        if (ScoreManager.instance != null)
            HighScoreManager.SaveHighScore(ScoreManager.instance.GetScore());

        var mov = GetComponent<BallMovements>();
        if (mov != null) mov.enabled = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("DeathScene");
    }
}
