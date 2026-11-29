using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity & Health")]
    public string enemyName = "Enemy";
    public float maxHealth = 5f;

    [Header("Movement & Detection")]
    public float moveSpeed = 3.5f;
    public float fleeSpeed = 4.5f;
    public float chargeSpeed = 12f;
    public float detectionRange = 15f;
    public float searchDuration = 4f;
    public LayerMask obstacleLayer;

    [Header("Melee / Charge Combat (1-2 Damage)")]
    public float meleeAttackRange = 2f;
    public int minDamage = 1;
    public int maxDamage = 2;
    public float attackCooldown = 1.5f;
    public float hitRadius = 1.2f;

    [Header("Ranged Band (10m - 20m)")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 20f;
    public float minAttackRange = 10f;
    public float maxAttackRange = 20f;
    public float retreatTargetRange = 16f;
}