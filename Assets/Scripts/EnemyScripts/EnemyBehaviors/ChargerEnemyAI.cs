using UnityEngine;

[RequireComponent(typeof(ChargerAttack))]
public class ChargerEnemyAI : EnemyAIController
{
    private ChargerAttack chargerAttack;

    protected override void Awake()
    {
        base.Awake();
        chargerAttack = GetComponent<ChargerAttack>();
    }

    protected override void HandleAttack()
    {
        // Do not interrupt mid-dash
        if (chargerAttack.IsCharging)
            return;

        if (chargerAttack.CanCharge())
        {
            chargerAttack.StartCharge(player, agent, stats);
        }
        else
        {
            // While charge is on cooldown, stay in Chase/reposition
            base.HandleAttack();
        }
    }
}