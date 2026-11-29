using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ChargerAttack : MonoBehaviour
{
    [Header("Hitbox Settings")]
    public Transform hitPoint;
    public float hitRadius = 1.4f;
    public LayerMask playerLayer;

    private float cooldownTimer;
    public bool IsCharging { get; private set; }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    public bool CanCharge() => !IsCharging && cooldownTimer <= 0f;

    public void StartCharge(Transform target, NavMeshAgent agent, EnemyStats stats)
    {
        if (!CanCharge()) return;
        StartCoroutine(ChargeRoutine(target, agent, stats));
    }

    private IEnumerator ChargeRoutine(Transform target, NavMeshAgent agent, EnemyStats stats)
    {
        IsCharging = true;
        agent.ResetPath();

        // 1. Face player and telegraph windup
        Vector3 lookPos = new Vector3(target.position.x, transform.position.y, target.position.z);
        transform.LookAt(lookPos);
        Vector3 chargeDirection = transform.forward;

        yield return new WaitForSeconds(stats.chargeWindup);

        // 2. Forward dash in locked direction
        float elapsed = 0f;
        bool hasHitPlayer = false;

        while (elapsed < stats.chargeDuration)
        {
            agent.Move(chargeDirection * stats.chargeSpeed * Time.deltaTime);

            if (!hasHitPlayer)
            {
                Vector3 origin = hitPoint != null ? hitPoint.position : transform.position + transform.forward;
                Collider[] hits = Physics.OverlapSphere(origin, hitRadius, playerLayer);

                foreach (Collider hit in hits)
                {
                    if (hit.TryGetComponent(out IDamageable damageable))
                    {
                        damageable.TakeDamage(stats.damage);
                        hasHitPlayer = true;
                        break;
                    }
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 3. Recovery cooldown
        cooldownTimer = stats.attackCooldown;
        IsCharging = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = hitPoint != null ? hitPoint.position : transform.position + transform.forward;
        Gizmos.DrawWireSphere(origin, hitRadius);
    }
}