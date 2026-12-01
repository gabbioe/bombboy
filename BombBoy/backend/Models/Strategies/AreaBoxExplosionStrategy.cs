using System;
using BombBoy.Models.Mediator;
using BombBoy.Models.Tiles;

namespace BombBoy.Models.Strategies;

/// <summary>
/// Area Box / Cluster explosion strategy.
/// Explodes in a square area (e.g. 3x3) around the bomb.
/// </summary>
public class AreaBoxExplosionStrategy : IExplosionStrategy
{
    public void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥")
    {
        // Radius: minimum 1 (gives a 3x3 box), expands with higher range
        int radius = Math.Max(1, Math.Min(range, 2));

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                int targetX = originX + dx;
                int targetY = originY + dy;

                if (!mediator.IsInsideArena(targetX, targetY))
                    continue;

                var tile = mediator.GetTile(targetX, targetY);
                if (tile == null)
                    continue;

                // Skip indestructible blocks
                if (tile.Type == "IndestructableTile")
                    continue;

                mediator.SpawnBlast(targetX, targetY, ownerId, blastEmoji);
            }
        }
    }
}
