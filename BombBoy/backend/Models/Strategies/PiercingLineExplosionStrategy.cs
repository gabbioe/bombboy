using BombBoy.Models.Mediator;
using BombBoy.Models.Tiles;

namespace BombBoy.Models.Strategies;

/// <summary>
/// Piercing Line explosion strategy.
/// Raycasts in cardinal directions and pierces through breakable blocks without stopping,
/// only blocked by indestructible walls.
/// </summary>
public class PiercingLineExplosionStrategy : IExplosionStrategy
{
    private static readonly (int dx, int dy)[] Directions = 
    {
        (0, -1), // Up
        (0, 1),  // Down
        (-1, 0), // Left
        (1, 0)   // Right
    };

    public void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥")
    {
        // 1. Center explosion
        mediator.SpawnBlast(originX, originY, ownerId, blastEmoji);

        // 2. Piercing raycasting
        foreach (var (dx, dy) in Directions)
        {
            for (int r = 1; r <= range; r++)
            {
                int targetX = originX + (dx * r);
                int targetY = originY + (dy * r);

                if (!mediator.IsInsideArena(targetX, targetY))
                    break;

                var tile = mediator.GetTile(targetX, targetY);
                if (tile == null)
                    break;

                // Indestructible blocks still stop the piercing ray
                if (tile.Type == "IndestructableTile")
                    break;

                // Spawn blast and break block, but DO NOT break loop - continue piercing!
                mediator.SpawnBlast(targetX, targetY, ownerId, blastEmoji);
            }
        }
    }
}
