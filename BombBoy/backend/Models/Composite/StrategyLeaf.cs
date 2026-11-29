using System;
using BombBoy.Models.Strategies;
using BombBoy.Models.Visitor;

namespace BombBoy.Models.Composite;

/// <summary>
/// Leaf 1: Wraps a stateless Flyweight <see cref="IExplosionStrategy"/> with blast emoji and range bonus.
/// </summary>
public sealed class StrategyLeaf : IExplosionComponent
{
    public IExplosionStrategy InnerStrategy { get; }
    public string Label { get; }
    public string BlastEmoji { get; }
    public string BombEmoji => "💣";
    public int RangeBonus { get; }

    public StrategyLeaf(
        IExplosionStrategy innerStrategy,
        string? label = null,
        string blastEmoji = "💥",
        int rangeBonus = 0)
    {
        InnerStrategy = innerStrategy ?? throw new ArgumentNullException(nameof(innerStrategy));
        Label = label ?? IExplosionComponent.Describe(innerStrategy);
        BlastEmoji = blastEmoji;
        RangeBonus = rangeBonus;
    }

    public void Explode(Map map, int originX, int originY, int range)
    {
        if (!map.IsValidCoord(originX, originY))
            return;

        var originTile = map.GetTile(originX, originY);
        if (originTile == null || originTile.Type == "IndestructableTile")
            return;

        int effectiveRange = Math.Max(1, range + RangeBonus);
        string previousEmoji = map.CurrentBlastEmoji;
        map.CurrentBlastEmoji = BlastEmoji;
        try
        {
            InnerStrategy.Explode(map, originX, originY, effectiveRange);
        }
        finally
        {
            map.CurrentBlastEmoji = previousEmoji;
        }
    }

    public string GetPatternDescription() => Label;
    public void Accept(IExplosionVisitor visitor) => visitor.VisitStrategyLeaf(this);
}
