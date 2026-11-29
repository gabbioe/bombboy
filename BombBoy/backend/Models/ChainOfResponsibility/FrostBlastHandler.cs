using BombBoy.Models.Bridge;

namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
///  Handles frost blasts (❄️) by applying the freeze effect (FrozenState)
/// and stopping the chain so frost blasts freeze rather than deal lethal fire damage.
/// </summary>
public sealed class FrostBlastHandler : BlastHitHandlerBase
{
    public override void Handle(BlastHitContext context)
    {
        if (context.Blast is { IsFrost: true })
        {
            FrostFreezeEffect.ApplyFreezeToPlayer(context.Victim);
            context.Match.NotifyPlayerDamaged(context.Victim, context.Attacker);
            context.Handled = true;
            return;
        }

        PassToNext(context);
    }
}
