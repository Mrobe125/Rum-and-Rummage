using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BeastChargeAI : MonoBehaviour
{
    public enum BeastState { IdleReturn, Charge, Search }

    [Header("Data & References")]
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Transform hitPoint;
    [SerializeField] private LayerMask playerLayer;

    [Header("Debug State")]
    [SerializeField] private BeastState currentState = BeastState.IdleReturn;
    [SerializeField] private Vector3 chargeTargetPos;

    private NavMeshAgent agent;
    private Transform player;
    private Vector3 originPosition;
    private float searchTimer;
    private float nextHitTime;
    private bool hasHitThisCharge;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void Start()
    {
        originPosition = transform.position;
        currentState = BeastState.IdleReturn;

        if (enemyData != null)
            agent.speed = enemyData.moveSpeed;
    }

    private void Update()
    {
        if (player == null || enemyData == null)
            return;

        switch (currentState)
        {
            case BeastState.IdleReturn:
                HandleIdleOrReturn();
                break;
            case BeastState.Charge:
                HandleCharge();
                break;
            case BeastState.Search:
                HandleSearch();
                break;
        }
    }

    private void HandleIdleOrReturn()
    {
        if (CanSeePlayer())
        {
            BeginChargeToCapturedPosition();
            return;
        }

        agent.speed = enemyData.moveSpeed;

        float distToOrigin = Vector3.Distance(transform.position, originPosition);
        if (distToOrigin > agent.stoppingDistance + 0.1f)
        {
            agent.SetDestination(originPosition);
        }
        else if (agent.hasPath)
        {
            agent.ResetPath();
        }
    }

    private void BeginChargeToCapturedPosition()
    {
        Vector3 capturedPos = player.position;

        if (NavMesh.SamplePosition(capturedPos, out NavMeshHit navHit, 3f, NavMesh.AllAreas))
            chargeTargetPos = navHit.position;
        else
            chargeTargetPos = capturedPos;

        hasHitThisCharge = false;
        searchTimer = enemyData.searchDuration;
        currentState = BeastState.Charge;

        agent.speed = enemyData.chargeSpeed;
        agent.SetDestination(chargeTargetPos);

        Vector3 lookPos = new Vector3(chargeTargetPos.x, transform.position.y, chargeTargetPos.z);
        transform.LookAt(lookPos);
    }

    private void HandleCharge()
    {
        // Check for hitting the player along the charge path
        if (!hasHitThisCharge && Time.time >= nextHitTime)
        {
            Vector3 origin = hitPoint != null
                ? hitPoint.position
                : transform.position + Vector3.up + transform.forward;

            Collider[] hits = Physics.OverlapSphere(origin, enemyData.hitRadius, playerLayer);

            foreach (Collider hit in hits)
            {
                HeartTest playerHealth = hit.GetComponentInParent<HeartTest>();
                if (playerHealth != null && !playerHealth.IsDead)
                {
                    int damage = Random.Range(enemyData.minDamage, enemyData.maxDamage + 1);
                    playerHealth.TakeDamage(damage);
                    hasHitThisCharge = true;
                    nextHitTime = Time.time + enemyData.attackCooldown;
                    Debug.Log($"{enemyData.enemyName} charged and hit player for {damage} damage!");
                    break;
                }
            }
        }

        // Continue all the way to the captured charge position even if the player dodged
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.15f)
        {
            agent.ResetPath();
            agent.speed = enemyData.moveSpeed;
            searchTimer = enemyData.searchDuration;
            currentState = BeastState.Search;
        }
    }

    private void HandleSearch()
    {
        // If player is in detection range during search, lock a new spot and charge again
        if (CanSeePlayer())
        {
            BeginChargeToCapturedPosition();
            return;
        }

        // Look around while waiting out searchDuration
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
        searchTimer -= Time.deltaTime;

        if (searchTimer <= 0f)
        {
            currentState = BeastState.IdleReturn;
            agent.speed = enemyData.moveSpeed;
            agent.SetDestination(originPosition);
        }
    }

    private bool CanSeePlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > enemyData.detectionRange)
            return false;

        Vector3 eyeOrigin = transform.position + Vector3.up;
        Vector3 targetCenter = player.position + Vector3.up;
        Vector3 direction = (targetCenter - eyeOrigin).normalized;

        return !Physics.Raycast(eyeOrigin, direction, dist, enemyData.obstacleLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (enemyData == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyData.detectionRange);

        Gizmos.color = Color.red;
        Vector3 origin = hitPoint != null
            ? hitPoint.position
            : transform.position + Vector3.up + transform.forward;
        Gizmos.DrawWireSphere(origin, enemyData.hitRadius);

        if (Application.isPlaying && currentState == BeastState.Charge)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(chargeTargetPos + Vector3.up * 0.25f, 0.35f);
        }
    }
}