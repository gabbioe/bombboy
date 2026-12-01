using BombBoy.Models;
using BombBoy.Models.Mediator;

namespace BombBoy.Models.Bridge;

public class FireExplosiveEffect : IWeaponEffect
{
    public string EffectName => "Fire";
    public string VisualEmoji => "💥";

    public void Apply(Player user, IArenaMediator mediator, int targetX, int targetY)
    {
        if (!mediator.IsInsideArena(targetX, targetY)) return;

        // Standard fire explosion: spawns blast which breaks destructible blocks and damages players
        mediator.SpawnBlast(targetX, targetY, user.Id, VisualEmoji, durationSeconds: 0.5f);
    }
}
