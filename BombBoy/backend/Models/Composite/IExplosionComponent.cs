using System;
using System.Collections.Generic;
using BombBoy.Models.Strategies;
using BombBoy.Models.Visitor;

namespace BombBoy.Models.Composite;

public interface IExplosionComponent : IExplosionStrategy
{
    string BombEmoji { get; }
    string GetPatternDescription();
    void Accept(IExplosionVisitor visitor);

    
    // void Add(IExplosionComponent component) => throw new NotSupportedException("Leaf cannot contain children.");
    // bool Remove(IExplosionComponent component) => throw new NotSupportedException("Leaf cannot contain children.");
    // IReadOnlyList<IExplosionComponent> GetChildren() => Array.Empty<IExplosionComponent>();

    public static string Describe(IExplosionStrategy strategy) =>
        strategy is IExplosionComponent comp
            ? comp.GetPatternDescription()
            : strategy.GetType().Name.Replace("ExplosionStrategy", "");

    public static int EstimatePower(IExplosionStrategy strategy, int range)
    {
        if (strategy is IExplosionComponent comp)
        {
            var visitor = new ExplosionPowerRatingVisitor(range);
            comp.Accept(visitor);
            return visitor.EstimatedTilesAffected;
        }
        return 1 + (4 * Math.Max(1, range));
    }
}
