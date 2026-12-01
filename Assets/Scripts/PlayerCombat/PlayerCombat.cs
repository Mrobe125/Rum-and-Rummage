
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;

    [Header("Combat")]
    [SerializeField] private WeaponAttack weaponAttack;
    [SerializeField] private float heavyHoldDuration = 0.35f;

    [Header("Animation")]
    [SerializeField] private Animator animator;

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

        if (isHeavy)
        {
            animator.SetBool("IsHeavyAttacking", true);
            Debug.Log("[HEAVY ATTACK]");
        }
        else
        {
            animator.SetBool("IsLightAttacking", true);
            Debug.Log("[LIGHT ATTACK]");
        }

        weaponAttack.Attack(isHeavy);

        nextAttackTime = Time.time + weaponAttack.GetCooldown(isHeavy);
    }

    // Called using an Animation Event at the end of the light attack.
    public void EndLightAttack()
    {
        animator.SetBool("IsLightAttacking", false);
    }

    // Called using an Animation Event at the end of the heavy attack.
    public void EndHeavyAttack()
    {
        animator.SetBool("IsHeavyAttacking", false);
    }
}
