namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
///  Handles fatal hits where the player's lives reached 0,
/// notifying all Match observers (scoreboard, sound, logger) of the player's death.
/// </summary>
public sealed class PlayerDeathHandler : BlastHitHandlerBase
{
    public override void Handle(BlastHitContext context)
    {
        if (context.VictimDied)
        {
            context.Match.NotifyPlayerDied(context.Victim, context.Attacker);
            context.Handled = true;
        }
    }
}
