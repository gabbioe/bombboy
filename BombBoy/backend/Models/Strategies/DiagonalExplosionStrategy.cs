using BombBoy.Models.Mediator;
using BombBoy.Models.Tiles;

namespace BombBoy.Models.Strategies;

/// <summary>
/// Diagonal (X-shape) explosion strategy.
/// Projects blasts diagonally, reaching around corners.
/// </summary>
public class DiagonalExplosionStrategy : IExplosionStrategy
{
    private static readonly (int dx, int dy)[] DiagonalDirections = 
    {
        (1, 1),   // Down-Right
        (1, -1),  // Up-Right
        (-1, 1),  // Down-Left
        (-1, -1)  // Up-Left
    };

    public void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥")
    {
        // 1. Center explosion
        mediator.SpawnBlast(originX, originY, ownerId, blastEmoji);

        // 2. Diagonal raycasting
        foreach (var (dx, dy) in DiagonalDirections)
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

                // Stop at indestructible blocks
                if (tile.Type == "IndestructableTile")
                    break;

                bool isDestructible = tile is DestructableTile;

                mediator.SpawnBlast(targetX, targetY, ownerId, blastEmoji);

                // Ray stops after hitting a breakable block
                if (isDestructible)
                    break;
            }
        }
    }
}
