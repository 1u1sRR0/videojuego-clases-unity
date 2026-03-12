using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int coins = 0;

    [SerializeField] private int initialLives = 3;
    private int lives;

    private PlayerController player;

    public Action<int> OnCoinsChanged;
    public Action<int> OnLivesChanged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        lives = initialLives;
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        OnCoinsChanged?.Invoke(coins);
        OnLivesChanged?.Invoke(lives);
    }

    public void AddCoin()
    {
        coins++;
        OnCoinsChanged?.Invoke(coins);
    }

    public void LoseLife()
    {
        lives--;
        OnLivesChanged?.Invoke(lives);

        if (lives > 0)
        {
            if (player != null)
            {
                player.Respawn();
            }
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public int GetCoins()
    {
        return coins;
    }

    public int GetLives()
    {
        return lives;
    }
}