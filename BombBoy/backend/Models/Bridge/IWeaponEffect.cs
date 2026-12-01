using BombBoy.Models;
using BombBoy.Models.Mediator;

namespace BombBoy.Models.Bridge;

public interface IWeaponEffect
{
    string EffectName { get; }
    string VisualEmoji { get; }
    void Apply(Player user, IArenaMediator mediator, int targetX, int targetY);
}
