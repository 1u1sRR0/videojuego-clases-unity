using TMPro;
using UnityEngine;

public class UIUpdater : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private TextMeshProUGUI playerLifeText;
    [SerializeField] private TextMeshProUGUI enemiesCountText;

    private void Update()
    {
        if (playerHealth != null && playerLifeText != null)
        {
            playerLifeText.text = "Vida: " + playerHealth.CurrentLife;
        }

        if (enemiesCountText != null)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            enemiesCountText.text = "Enemigos: " + enemies.Length;
        }
    }
}