using UnityEngine;

public class EnemyPatrol : Enemy
{
    [Header("Patrulla")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float pointReachDistance = 0.4f;

    private int currentPoint = 0;

    protected override void Start()
    {
        base.Start();
        agent.stoppingDistance = 0f;
    }

    protected override void UpdateBehaviour()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            agent.stoppingDistance = stopDistance;
            agent.SetDestination(player.position);
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        agent.stoppingDistance = 0f;
        agent.SetDestination(patrolPoints[currentPoint].position);

        if (Vector3.Distance(transform.position, patrolPoints[currentPoint].position) <= pointReachDistance)
        {
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
        }
    }
}