using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private float attackRange = 2f;

    private float nextDamageTime = 0f;
    private Transform player;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("EnemyDamage no encontró al jugador");
        }
    }

    private void Update()
    {
        if (player == null) return;
        if (Time.time < nextDamageTime) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            Health playerHealth = player.GetComponent<Health>();

            if (playerHealth == null)
                playerHealth = player.GetComponentInParent<Health>();

            if (playerHealth != null)
            {
                Debug.Log(gameObject.name + " ha dañado al jugador");
                playerHealth.TakeDamage(damage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}