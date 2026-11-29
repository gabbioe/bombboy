using BombBoy.Models.Composite;

namespace BombBoy.Models.Visitor;

/// <summary>
/// Visitor interface for traversing Composite bomb explosion trees (<see cref="IExplosionComponent"/>).
/// </summary>
public interface IExplosionVisitor
{
    void VisitComposite(ExplosionComposite composite);
    void VisitStrategyLeaf(StrategyLeaf leaf);
    void VisitRingLeaf(RingLeaf leaf);
}
