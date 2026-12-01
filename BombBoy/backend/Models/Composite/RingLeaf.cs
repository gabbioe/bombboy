using System;
using BombBoy.Models.Mediator;
using BombBoy.Models.Visitor;

namespace BombBoy.Models.Composite;

/// <summary>
/// Leaf 2: Hollow square perimeter ring blast at distance R from the bomb origin.
/// </summary>
public sealed class RingLeaf : IExplosionComponent
{
    public string Label { get; }
    public string BlastEmoji { get; }
    public string BombEmoji => "💣";
    public int BaseRadius { get; }
    public bool ScaleWithRange { get; }

    public RingLeaf(
        string label = "HollowRing",
        string blastEmoji = "🔮",
        int baseRadius = 2,
        bool scaleWithRange = true)
    {
        Label = label;
        BlastEmoji = blastEmoji;
        BaseRadius = Math.Max(0, baseRadius);
        ScaleWithRange = scaleWithRange;
    }

    public void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥")
    {
        int radius = ScaleWithRange ? BaseRadius + Math.Max(0, range - 1) : BaseRadius;

        if (radius == 0)
        {
            mediator.SpawnBlast(originX, originY, ownerId, BlastEmoji);
            return;
        }

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != radius)
                    continue;

                int tx = originX + dx;
                int ty = originY + dy;
                if (mediator.IsInsideArena(tx, ty))
                {
                    mediator.SpawnBlast(tx, ty, ownerId, BlastEmoji);
                }
            }
        }
    }

    public string GetPatternDescription() => Label;
    public void Accept(IExplosionVisitor visitor) => visitor.VisitRingLeaf(this);
}
