using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Combat/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public float attackRange = 2.5f;

    [Header("Light Attack (Tap)")]
    public int lightMinDamage = 1;
    public int lightMaxDamage = 2;
    public float lightCooldown = 0.4f;

    [Header("Heavy Attack (Hold)")]
    public int heavyMinDamage = 3;
    public int heavyMaxDamage = 4;
    public float heavyCooldown = 0.8f;
}