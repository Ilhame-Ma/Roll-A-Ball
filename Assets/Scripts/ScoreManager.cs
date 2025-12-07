using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI scoreText;
    private int score = 0;

    public int distanseM = 1;
    private Transform pelota;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        pelota = GameObject.FindGameObjectWithTag("Pelota").transform;
    }
    private void Update()
    {
        UpdateSccore();
    }

    public void UpdateSccore()
    {
        score = Mathf.FloorToInt(pelota.position.z / distanseM);
        scoreText.text = score.ToString();
    }
    public void ResetScore()
    {
        score = 0;
        UpdateSccore();
    }
    public int GetScore()
    {
        return score;
    }

}
