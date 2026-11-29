using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PirateRangedAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase, Search, Attack, Flee }

    [Header("Data & References")]
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform firePoint;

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
            case AIState.Flee:
                HandleFlee();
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
        agent.speed = enemyData.moveSpeed;

        if (!CanSeePlayer())
        {
            lastKnownPosition = player.position;
            searchTimer = enemyData.searchDuration;
            agent.SetDestination(lastKnownPosition);
            currentState = AIState.Search;
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // If player ambushed from within 10m, immediately flee first
        if (distanceToPlayer < enemyData.minAttackRange)
        {
            EnterFleeState();
            return;
        }

        // Inside the 10m - 20m sweet spot: stop and attack
        if (distanceToPlayer <= enemyData.maxAttackRange)
        {
            agent.ResetPath();
            currentState = AIState.Attack;
            return;
        }

        agent.SetDestination(player.position);
    }

    private void HandleSearch()
    {
        agent.speed = enemyData.moveSpeed;

        if (CanSeePlayer())
        {
            currentState = AIState.Chase;
            return;
        }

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

        // 1. Player stepped inside 10m: stop attacking and flee first
        if (distanceToPlayer < enemyData.minAttackRange)
        {
            EnterFleeState();
            return;
        }

        // 2. Player moved beyond 20m or broke line of sight: chase
        if (distanceToPlayer > enemyData.maxAttackRange || !CanSeePlayer())
        {
            currentState = AIState.Chase;
            return;
        }

        // 3. Inside 10m - 20m: stay put, face player, and fire
        if (agent.hasPath)
            agent.ResetPath();

        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookTarget);

        if (Time.time >= nextAttackTime)
        {
            FireProjectile();
            nextAttackTime = Time.time + enemyData.attackCooldown;
        }
    }

    private void EnterFleeState()
    {
        currentState = AIState.Flee;
        agent.speed = enemyData.fleeSpeed;
        UpdateFleeDestination();
    }

    private void HandleFlee()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Reached safe distance (e.g., 16m): stop running and resume attacking
        if (distanceToPlayer >= enemyData.retreatTargetRange)
        {
            agent.ResetPath();
            agent.speed = enemyData.moveSpeed;
            currentState = CanSeePlayer() ? AIState.Attack : AIState.Chase;
            return;
        }

        // Continuously update retreat path in case the player keeps chasing
        UpdateFleeDestination();

        // Fallback if backed into a corner/wall on the NavMesh so they don't freeze
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            agent.speed = enemyData.moveSpeed;
            currentState = AIState.Attack;
        }
    }

    private void UpdateFleeDestination()
    {
        Vector3 awayDirection = (transform.position - player.position).normalized;
        Vector3 targetPosition = player.position + awayDirection * enemyData.retreatTargetRange;

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 4f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void FireProjectile()
    {
        if (enemyData.projectilePrefab == null)
            return;

        Vector3 spawnPos = firePoint != null
            ? firePoint.position
            : transform.position + Vector3.up + transform.forward;

        Vector3 aimTarget = player.position + Vector3.up;
        Vector3 direction = (aimTarget - spawnPos).normalized;

        GameObject proj = Instantiate(
            enemyData.projectilePrefab,
            spawnPos,
            Quaternion.LookRotation(direction));

        if (proj.TryGetComponent(out Rigidbody rb))
            rb.linearVelocity = direction * enemyData.projectileSpeed;

        if (proj.TryGetComponent(out EnemyProjectile projectile))
        {
            int damage = Random.Range(enemyData.minDamage, enemyData.maxDamage + 1);
            projectile.Initialize(damage, enemyData.obstacleLayer);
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

        return !Physics.Raycast(eyeOrigin, direction, distanceToPlayer, enemyData.obstacleLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (enemyData == null) return;

        // Inner Red Ring: Flee threshold (10m)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, enemyData.minAttackRange);

        // Outer Cyan Ring: Max attack & detection range (20m)
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, enemyData.maxAttackRange);
    }
}