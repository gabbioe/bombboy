using BombBoy.Models.Composite;

namespace BombBoy.Models.Visitor;

/// <summary>
/// Visitor interface for traversing Composite bomb explosion trees (<see cref="IExplosionComponent"/>).
/// Enables double-dispatch operations over all leaf and composite explosion nodes.
/// </summary>
public interface IExplosionVisitor
{
    void VisitComposite(CompositeExplosionStrategy composite);
    void VisitExplosionLeaf(ExplosionLeaf leaf);
    void VisitHollowRing(HollowRingLeaf leaf);
    void VisitKnightScatter(KnightScatterLeaf leaf);
    void VisitCheckerboard(CheckerboardLeaf leaf);
    void VisitOffsetSpot(OffsetSpotLeaf leaf);
}
