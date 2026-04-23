using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int life = 100;

    [Header("Tipo")]
    [SerializeField] private bool isPlayer = false;

    public int CurrentLife => life;

    public void TakeDamage(int amount)
    {
        life -= amount;

        if (life < 0)
            life = 0;

        Debug.Log(gameObject.name + " tiene ahora " + life + " de vida.");

        if (life <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isPlayer)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }

            // Reset vida para respawn
            life = 100;
        }
        else
        {
            Debug.Log("Enemigo eliminado: " + transform.root.name);

            // 🔥 CLAVE: destruye TODO el enemigo completo
            Destroy(transform.root.gameObject);
        }
    }
}