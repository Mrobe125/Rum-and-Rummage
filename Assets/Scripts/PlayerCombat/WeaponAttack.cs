using UnityEngine;

public class WeaponAttack : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask enemyLayer;

    public float GetCooldown(bool isHeavy)
    {
        return isHeavy ? weaponData.heavyCooldown : weaponData.lightCooldown;
    }

    public void Attack(bool isHeavy)
    {
        int damage = isHeavy
            ? Random.Range(weaponData.heavyMinDamage, weaponData.heavyMaxDamage + 1)
            : Random.Range(weaponData.lightMinDamage, weaponData.lightMaxDamage + 1);

        if (Physics.Raycast(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            out RaycastHit hit,
            weaponData.attackRange,
            enemyLayer))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log($"Hit {enemy.name} for {damage} damage!");
            }
        }
        else
        {
            Debug.Log($"Swung ({damage} potential damage), but missed.");
        }
    }
}