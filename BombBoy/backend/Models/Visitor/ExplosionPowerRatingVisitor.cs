using System;
using BombBoy.Models.Composite;

namespace BombBoy.Models.Visitor;

/// <summary>
/// Concrete Composite Visitor: Estimates the blast coverage / power rating
/// of an <see cref="IExplosionComponent"/> tree for a given player bomb range.
/// </summary>
public sealed class ExplosionPowerRatingVisitor : IExplosionVisitor
{
    private readonly int _range;

    public int EstimatedTilesAffected { get; private set; }
    public int LeafCount { get; private set; }

    public ExplosionPowerRatingVisitor(int range = 2)
    {
        _range = Math.Max(1, range);
    }

    public void VisitComposite(ExplosionComposite composite)
    {
        foreach (var child in composite.GetChildren())
        {
            child.Accept(this);
        }
    }

    public void VisitStrategyLeaf(StrategyLeaf leaf)
    {
        LeafCount++;
        int effectiveRange = Math.Max(1, _range + leaf.RangeBonus);
        EstimatedTilesAffected += 1 + (4 * effectiveRange);
    }

    public void VisitRingLeaf(RingLeaf leaf)
    {
        LeafCount++;
        int radius = leaf.ScaleWithRange ? leaf.BaseRadius + Math.Max(0, _range - 1) : leaf.BaseRadius;
        EstimatedTilesAffected += radius == 0 ? 1 : 8 * radius;
    }
}
