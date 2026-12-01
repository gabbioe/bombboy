using BombBoy.Models;
using BombBoy.Models.Mediator;

namespace BombBoy.Models.Bridge;

public class FrostFreezeEffect : IWeaponEffect
{
    public const float FreezeDurationSeconds = 2.0f;

    public string EffectName => "Frost";
    public string VisualEmoji => "❄️";

    public static void ApplyFreezeToPlayer(Player victim, float duration = FreezeDurationSeconds)
    {
        victim.ApplyFrost(duration);
    }

    public void Apply(Player user, IArenaMediator mediator, int targetX, int targetY)
    {
        if (!mediator.IsInsideArena(targetX, targetY)) return;

        // Frost effect creates an icy snowflake blast (❄️) which freezes hit players
        mediator.SpawnBlast(targetX, targetY, user.Id, VisualEmoji, durationSeconds: 0.5f);
    }
}
