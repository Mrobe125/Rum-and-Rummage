using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Data & Visuals")]
    [SerializeField] private EnemyData enemyData;
    //[SerializeField] private Renderer enemyRenderer;
    [SerializeField] private float damageFlashDuration = 0.2f;

    [Header("Coin Bag Drop")]
    [SerializeField] private GameObject coinBagPrefab;
    [SerializeField] private Transform dropPoint;

    private float maxHealth;
    private float currentHealth;
    private string displayName;
    private Color originalColor;
    private Coroutine damageFlashCoroutine;
    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        maxHealth = enemyData != null ? enemyData.maxHealth : 5f;
        displayName = enemyData != null ? enemyData.enemyName : gameObject.name;
        currentHealth = maxHealth;

        //if (enemyRenderer == null)
        //    enemyRenderer = GetComponentInChildren<Renderer>();

        //if (enemyRenderer != null)
        //    originalColor = enemyRenderer.material.color;
    }

    // Accepts int damage (1-2 Light, 3-4 Heavy) from WeaponAttack
    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);
        Debug.Log($"{displayName} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        //if (enemyRenderer != null)
        //{
        //    if (damageFlashCoroutine != null)
        //        StopCoroutine(damageFlashCoroutine);

        //   // damageFlashCoroutine = StartCoroutine(DamageFlash());
        //}
    }

    //private IEnumerator DamageFlash()
    //{
    //    enemyRenderer.material.color = Color.red;

    //    yield return new WaitForSeconds(damageFlashDuration);

    //    enemyRenderer.material.color = originalColor;
    //    damageFlashCoroutine = null;
    //}

    private void Die()
    {
        isDead = true;
        Debug.Log($"{displayName} has died.");

        // Stop AI movement and attacks immediately on death
        if (TryGetComponent(out PirateMeleeAI meleeAI))
            meleeAI.enabled = false;

        if (TryGetComponent(out PirateRangedAI rangedAI))
            rangedAI.enabled = false;
        if (TryGetComponent(out BeastChargeAI beastAI))
            beastAI.enabled = false;

        if (TryGetComponent(out NavMeshAgent agent))
            agent.enabled = false;

        // Spawn coin bag at dropPoint or enemy position
        if (coinBagPrefab != null)
        {
            Vector3 spawnPosition = dropPoint != null
                ? dropPoint.position
                : transform.position;

            Instantiate(coinBagPrefab, spawnPosition, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}