using BombBoy.Models.Mediator;
using BombBoy.Models.Tiles;

namespace BombBoy.Models.Strategies;

public class ClassicCrossExplosionStrategy : IExplosionStrategy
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

        // 2. Raycast in all 4 cardinal directions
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

                // Indestructible blocks stop the ray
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
