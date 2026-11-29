namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
///  Stops the chain immediately if the target player is already eliminated.
/// </summary>
public sealed class AliveGuardHandler : BlastHitHandlerBase
{
    public override void Handle(BlastHitContext context)
    {
        if (!context.Victim.IsAlive)
        {
            context.Handled = true;
            return;
        }

        context.PreviousLives = context.Victim.Lives;
        PassToNext(context);
    }
}
