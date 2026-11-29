using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private WeaponAttack weaponAttack;
    [SerializeField] private float heavyHoldDuration = 0.35f;

    private float nextAttackTime;
    private float pressStartTime;
    private bool isCharging;

    private void OnEnable()
    {
        attackAction.action.Enable();
        attackAction.action.started += OnAttackStarted;
        attackAction.action.canceled += OnAttackReleased;
    }

    private void OnDisable()
    {
        attackAction.action.started -= OnAttackStarted;
        attackAction.action.canceled -= OnAttackReleased;
        attackAction.action.Disable();

        isCharging = false;
    }

    private void OnAttackStarted(InputAction.CallbackContext context)
    {
        if (weaponAttack == null || Time.time < nextAttackTime)
            return;

        pressStartTime = Time.time;
        isCharging = true;
        Debug.Log("Attack button pressed (charging...)");
    }

    private void OnAttackReleased(InputAction.CallbackContext context)
    {
        if (!isCharging || weaponAttack == null)
            return;

        isCharging = false;

        float heldTime = Time.time - pressStartTime;
        bool isHeavy = heldTime >= heavyHoldDuration;

        string attackType = isHeavy ? "HEAVY" : "LIGHT";
        Debug.Log($"[{attackType} ATTACK] Held for {heldTime:F2}s (Threshold: {heavyHoldDuration}s)");

        weaponAttack.Attack(isHeavy);
        nextAttackTime = Time.time + weaponAttack.GetCooldown(isHeavy);
    }
}