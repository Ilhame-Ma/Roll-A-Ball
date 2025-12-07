using UnityEngine;

public static class HighScoreManager
{
    const string BEST_SCORE_KEY = "BestScore";

    public static void SaveHighScore(int score)
    {
        int best = PlayerPrefs.GetInt(BEST_SCORE_KEY, 0);
        if (score > best)
            PlayerPrefs.SetInt(BEST_SCORE_KEY, score);
    }

    public static int GetHighScore()
    {
        return PlayerPrefs.GetInt(BEST_SCORE_KEY, 0);
    }
}
