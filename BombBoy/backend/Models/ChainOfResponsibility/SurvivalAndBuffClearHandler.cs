namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
///  Applies damage through the player's State and Decorator chain.
/// If the player survives (via ImmortalDecorator shield or Extra Life), clears buffs via Memento
/// on life loss, notifies observers, and stops the chain. Otherwise passes fatal hits to PlayerDeathHandler.
/// </summary>
public sealed class SurvivalAndBuffClearHandler : BlastHitHandlerBase
{
    public override void Handle(BlastHitContext context)
    {
        bool died = context.Victim.TakeDamage();
        context.VictimDied = died;

        if (!died)
        {
            if (context.Victim.Lives < context.PreviousLives)
            {
                // Player survived by losing an extra life: restore baseline Memento to clear accumulated buffs
                int remainingLives = context.Victim.Lives;
                context.BuffCaretaker.ClearAllBuffs(context.Victim);
                context.Victim.Lives = remainingLives;
            }

            context.Match.NotifyPlayerDamaged(context.Victim, context.Attacker);
            context.Handled = true;
            return;
        }

        PassToNext(context);
    }
}
