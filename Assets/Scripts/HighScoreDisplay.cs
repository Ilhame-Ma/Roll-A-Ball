using TMPro;
using UnityEngine;

public class HighScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    private void Start()
    {
        int best = HighScoreManager.GetHighScore();
        highScoreText.text = "Récord: " + best;
    }
}
