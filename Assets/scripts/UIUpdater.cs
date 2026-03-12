using UnityEngine;
using TMPro;

public class UIUpdater : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI livesText;

    void Start()
    {
        GameManager.Instance.OnCoinsChanged += UpdateCoins;
        GameManager.Instance.OnLivesChanged += UpdateLives;
    }

    void UpdateCoins(int coins)
    {
        coinsText.text = "Coins: " + coins;
    }

    void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }
}