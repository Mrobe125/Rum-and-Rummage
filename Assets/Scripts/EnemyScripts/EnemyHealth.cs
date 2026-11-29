using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
   // [SerializeField] private Renderer enemyRenderer;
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

        //    damageFlashCoroutine = StartCoroutine(DamageFlash());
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

