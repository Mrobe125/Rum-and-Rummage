using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyStats", menuName = "Enemies/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [Header("Identity & Behavior")]
    public string enemyName = "Pirate Grunt";
    public bool canPatrol = true;     // False for Charging Beasts & Stationary Guards
    public bool isStationary = false; // True for fixed-position Rock Throwers / Gunners

    [Header("Vitals & Movement")]
    public float maxHealth = 100f;
    public float moveSpeed = 3.5f;

    [Header("Detection & Ranges")]
    public float detectionRange = 22f;
    public float attackRange = 2f;    // ~2f for Melee, ~20f for Ranged, ~10f for Charger
    public float searchDuration = 4f;

    [Header("Combat")]
    public float damage = 15f;
    public float attackCooldown = 1.5f;

    [Header("Ranged Specific")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 20f;
    public float fleeRange = 8f;        // Triggers retreat check if player gets within 5-10m
    public float preferredRange = 18f;  // Distance ranged enemy tries to retreat back to
    [Range(0f, 1f)]
    public float fleeChance = 0.65f;    // Probability to flee vs. stand and shoot when close

    [Header("Charger Beast Specific")]
    public float chargeSpeed = 12f;
    public float chargeWindup = 0.6f;   // Telegraph pause before dashing
    public float chargeDuration = 0.8f; // How long the dash lasts
}