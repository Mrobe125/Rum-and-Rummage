using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity & Health")]
    public string enemyName = "Pirate Cutlass Grunt";
    public float maxHealth = 5f;

    [Header("Movement & Detection")]
    public float moveSpeed = 3.5f;
    public float detectionRange = 15f;
    public float fleeSpeed = 4.5f;
    public float attackRange = 2f;
    public float searchDuration = 4f;
    public LayerMask obstacleLayer; // Set to Environment/Walls to block line of sight

    [Header("Melee Combat (1-2 Damage)")]
    public int minDamage = 1;
    public int maxDamage = 2;
    public float attackCooldown = 1.5f;
    public float hitRadius = 1.2f;
    [Header("Ranged Band (10m - 20m)")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 20f;
    public float minAttackRange = 10f;    // Closer than this triggers Flee
    public float maxAttackRange = 20f;    // Max shooting distance
    public float retreatTargetRange = 16f; // Distance to reach before attacking again
}