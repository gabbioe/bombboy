using System;
using BombBoy.Models.Composite;

namespace BombBoy.Models.Visitor;

/// <summary>
/// Concrete Composite Visitor 3: Estimates the blast coverage / power rating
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

    public void VisitComposite(CompositeExplosionStrategy composite)
    {
        foreach (var child in composite.GetChildren())
        {
            child.Accept(this);
        }
    }

    public void VisitExplosionLeaf(ExplosionLeaf leaf)
    {
        LeafCount++;
        int effectiveRange = Math.Max(1, _range + leaf.RangeBonus);
        EstimatedTilesAffected += 1 + (4 * effectiveRange);
    }

    public void VisitHollowRing(HollowRingLeaf leaf)
    {
        LeafCount++;
        int radius = leaf.ScaleWithRange ? leaf.BaseRadius + Math.Max(0, _range - 1) : leaf.BaseRadius;
        EstimatedTilesAffected += radius == 0 ? 1 : 8 * radius;
    }

    public void VisitKnightScatter(KnightScatterLeaf leaf)
    {
        LeafCount++;
        int maxSteps = _range >= 3 ? 2 : 1;
        EstimatedTilesAffected += 8 * maxSteps;
    }

    public void VisitCheckerboard(CheckerboardLeaf leaf)
    {
        LeafCount++;
        int radius = Math.Min(4, leaf.BaseRadius + Math.Max(0, _range - 1));
        int side = (2 * radius) + 1;
        EstimatedTilesAffected += (side * side + 1) / 2;
    }

    public void VisitOffsetSpot(OffsetSpotLeaf leaf)
    {
        LeafCount++;
        EstimatedTilesAffected += 1;
    }
}
