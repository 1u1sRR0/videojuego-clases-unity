using UnityEngine;

public class EnemyFast : Enemy
{
    protected override void Start()
    {
        base.Start();

        detectionRange = 30f;

        if (agent != null)
        {
            agent.speed = 6f;
        }
    }
}
