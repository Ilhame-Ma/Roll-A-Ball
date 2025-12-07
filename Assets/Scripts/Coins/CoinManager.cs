using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public TextMeshProUGUI coinText;
    private int totalCoins = 0;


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
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        coinText.text = totalCoins.ToString();
    }
    public void ResetCoins()
    {
        totalCoins = 0;
        coinText.text = totalCoins.ToString();
    }

}
