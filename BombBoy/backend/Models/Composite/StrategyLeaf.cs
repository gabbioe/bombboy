using System;
using BombBoy.Models.Mediator;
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

    public void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥")
    {
        if (!mediator.IsInsideArena(originX, originY))
            return;

        var originTile = mediator.GetTile(originX, originY);
        if (originTile == null || originTile.Type == "IndestructableTile")
            return;

        int effectiveRange = Math.Max(1, range + RangeBonus);
        InnerStrategy.Explode(mediator, originX, originY, effectiveRange, ownerId, BlastEmoji);
    }

    public string GetPatternDescription() => Label;
    public void Accept(IExplosionVisitor visitor) => visitor.VisitStrategyLeaf(this);
}
