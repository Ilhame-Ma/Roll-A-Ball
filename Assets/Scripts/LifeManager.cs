using TMPro;
using UnityEngine;

public class LifeManager : MonoBehaviour
{
    public static LifeManager instance;

    public TextMeshProUGUI livesText;

    private int lives = 5;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        UpdateLivesText();
    }

    public void LoseLife()
    {
        if (lives <= 0) return;

        lives--;

        UpdateLivesText();

        if (lives == 0)
        {
            Debug.Log("GAME OVER");
        }
    }

    public void ResetLives()
    {
        lives = 5;
        UpdateLivesText();
    }

    private void UpdateLivesText()
    {
        livesText.text = lives.ToString();
    }
}

