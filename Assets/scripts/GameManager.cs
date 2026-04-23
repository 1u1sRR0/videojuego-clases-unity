using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Coleccionables")]
    private int coins = 0;

    [Header("Vidas")]
    [SerializeField] private int initialLives = 3;
    private int lives;

    [Header("Escenas")]
    [SerializeField] private string victorySceneName = "Victory";

    private PlayerControllerFPS player;
    private bool gameEnded = false;

    public Action<int> OnCoinsChanged;
    public Action<int> OnLivesChanged;

    private void Awake()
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

    private void Start()
    {
        player = FindFirstObjectByType<PlayerControllerFPS>();

        OnCoinsChanged?.Invoke(coins);
        OnLivesChanged?.Invoke(lives);
    }

    private void Update()
    {
        if (gameEnded) return;

        CheckVictory();
    }

    private void CheckVictory()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        string enemyNames = "";
        foreach (GameObject enemy in enemies)
        {
            enemyNames += enemy.name + " | ";
        }

        Debug.Log("Enemigos vivos: " + enemies.Length + " -> " + enemyNames);

        if (enemies.Length == 0)
        {
            gameEnded = true;
            SceneManager.LoadScene(victorySceneName);
        }
    }

    public void AddCoin()
    {
        coins++;
        OnCoinsChanged?.Invoke(coins);
    }

    public void LoseLife()
    {
        if (gameEnded) return;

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
            gameEnded = true;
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