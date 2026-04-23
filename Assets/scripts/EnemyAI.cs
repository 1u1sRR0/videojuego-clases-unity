using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [Header("Detección")]
    [SerializeField] protected float detectionRange = 20f;
    [SerializeField] protected float stopDistance = 1.5f;

    protected NavMeshAgent agent;
    protected Transform player;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    protected virtual void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        agent.stoppingDistance = stopDistance;
    }

    protected virtual void Update()
    {
        if (player == null) return;

        UpdateBehaviour();
    }

    protected virtual void UpdateBehaviour()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            agent.SetDestination(player.position);
        }
    }
}