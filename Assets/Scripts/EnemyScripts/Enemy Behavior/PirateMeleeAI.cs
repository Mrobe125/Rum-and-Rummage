using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PirateMeleeAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase, Search, Attack }

    [Header("Data & References")]
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask playerLayer;

    [Header("Patrol Route")]
    [SerializeField] private Transform[] patrolPoints;

    [Header("Debug State")]
    [SerializeField] private AIState currentState = AIState.Patrol;

    private NavMeshAgent agent;
    private Transform player;
    private int patrolIndex;
    private Vector3 lastKnownPosition;
    private float searchTimer;
    private float nextAttackTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        if (enemyData != null)
            agent.speed = enemyData.moveSpeed;
    }

    private void Start()
    {
        if (patrolPoints != null && patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[0].position);
    }

    private void Update()
    {
        if (player == null || enemyData == null)
            return;

        switch (currentState)
        {
            case AIState.Patrol:
                HandlePatrol();
                break;
            case AIState.Chase:
                HandleChase();
                break;
            case AIState.Search:
                HandleSearch();
                break;
            case AIState.Attack:
                HandleAttack();
                break;
        }
    }

    private void HandlePatrol()
    {
        if (CanSeePlayer())
        {
            currentState = AIState.Chase;
            return;
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    private void HandleChase()
    {
        if (!CanSeePlayer())
        {
            lastKnownPosition = player.position;
            searchTimer = enemyData.searchDuration;
            agent.SetDestination(lastKnownPosition);
            currentState = AIState.Search;
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= enemyData.meleeAttackRange)
        {
            agent.ResetPath();
            currentState = AIState.Attack;
            return;
        }

        agent.SetDestination(player.position);
    }

    private void HandleSearch()
    {
        if (CanSeePlayer())
        {
            currentState = AIState.Chase;
            return;
        }

        // Wait until the pirate reaches the spot where the player was last seen
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            searchTimer -= Time.deltaTime;

            if (searchTimer <= 0f)
            {
                currentState = AIState.Patrol;
                if (patrolPoints != null && patrolPoints.Length > 0)
                    agent.SetDestination(patrolPoints[patrolIndex].position);
            }
        }
    }

    private void HandleAttack()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Return to Chase if the player steps out of melee range or breaks line of sight
        if (distanceToPlayer > enemyData.meleeAttackRange * 1.15f || !CanSeePlayer())
        {
            currentState = AIState.Chase;
            return;
        }

        // Face the player horizontally
        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookTarget);

        if (Time.time >= nextAttackTime)
        {
            PerformMeleeSwing();
            nextAttackTime = Time.time + enemyData.attackCooldown;
        }
    }

    private void PerformMeleeSwing()
    {
        int damage = Random.Range(enemyData.minDamage, enemyData.maxDamage + 1);
        Vector3 hitOrigin = attackPoint != null
            ? attackPoint.position
            : transform.position + Vector3.up + transform.forward;

        Collider[] hits = Physics.OverlapSphere(hitOrigin, enemyData.hitRadius, playerLayer);

        foreach (Collider hit in hits)
        {
            HeartTest playerHealth = hit.GetComponentInParent<HeartTest>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"{enemyData.enemyName} hit player for {damage} damage!");
                break;
            }
        }
    }

    private bool CanSeePlayer()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer > enemyData.detectionRange)
            return false;

        Vector3 eyeOrigin = transform.position + Vector3.up;
        Vector3 targetCenter = player.position + Vector3.up;
        Vector3 direction = (targetCenter - eyeOrigin).normalized;

        // Blocked if an obstacle sits between the pirate and the player
        return !Physics.Raycast(eyeOrigin, direction, distanceToPlayer, enemyData.obstacleLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (enemyData == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyData.detectionRange);

        Gizmos.color = Color.red;
        Vector3 hitOrigin = attackPoint != null
            ? attackPoint.position
            : transform.position + Vector3.up + transform.forward;
        Gizmos.DrawWireSphere(hitOrigin, enemyData.hitRadius);
    }
}