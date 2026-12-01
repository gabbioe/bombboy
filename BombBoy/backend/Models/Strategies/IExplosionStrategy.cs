using BombBoy.Models.Mediator;

namespace BombBoy.Models.Strategies;

public interface IExplosionStrategy
{
    void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥");
}
