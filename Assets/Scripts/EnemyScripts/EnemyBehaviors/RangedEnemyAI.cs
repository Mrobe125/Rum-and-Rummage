using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(RangedAttack))]
public class RangedEnemyAI : EnemyAIController
{
    private RangedAttack rangedAttack;
    private bool isFleeing;
    private float nextFleeDecisionTime;

    protected override void Awake()
    {
        base.Awake();
        rangedAttack = GetComponent<RangedAttack>();
    }

    protected override void HandleAttack()
    {
        if (!CanSeePlayer())
        {
            isFleeing = false;
            currentState = AIState.Chase;
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        // 1. Handle active retreat back to preferredRange (~18-20m)
        if (isFleeing)
        {
            bool reachedSafeRange = dist >= stats.preferredRange * 0.9f;
            bool stoppedMoving = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

            if (reachedSafeRange || stoppedMoving)
            {
                isFleeing = false;
                agent.ResetPath();
            }
            else
            {
                return; // Keep running until back at range
            }
        }

        // 2. Player got too close (within 5-10m): decide whether to flee or stand & shoot
        if (!stats.isStationary && dist <= stats.fleeRange && Time.time >= nextFleeDecisionTime)
        {
            nextFleeDecisionTime = Time.time + 2f; // Prevent jittery re-rolling every frame

            if (Random.value <= stats.fleeChance && TryFleeFromPlayer())
            {
                isFleeing = true;
                return;
            }
        }

        // 3. Fire projectile and check if player left max attackRange
        rangedAttack.PerformRangedAttack(player, stats);
        base.HandleAttack();
    }

    private bool TryFleeFromPlayer()
    {
        Vector3 awayDir = (transform.position - player.position).normalized;
        float retreatDistance = Mathf.Max(stats.preferredRange - Vector3.Distance(transform.position, player.position), 6f);
        Vector3 targetPos = transform.position + awayDir * retreatDistance;

        // Sample NavMesh so the enemy doesn't try to flee through walls or off ledges
        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            return true;
        }

        return false;
    }
}