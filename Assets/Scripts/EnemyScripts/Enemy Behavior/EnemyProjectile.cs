using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;

    private int damage;
    private LayerMask obstacleLayer;

    public void Initialize(int damageAmount, LayerMask obstacles)
    {
        damage = damageAmount;
        obstacleLayer = obstacles;
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HeartTest playerHealth = other.GetComponentInParent<HeartTest>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"Projectile hit player for {damage} damage!");
            }

            Destroy(gameObject);
            return;
        }

        // Destroy projectile if it hits a wall or terrain on obstacleLayer
        if ((obstacleLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
        }
    }
}