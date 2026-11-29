using System;
using System.Collections.Generic;
using BombBoy.Models.Strategies;
using BombBoy.Models.Visitor;

namespace BombBoy.Models.Composite;

/// <summary>
/// Component interface for the Composite pattern (extends <see cref="IExplosionStrategy"/>).
///
/// Currently configured for SAFETINESS (Saugumas):
/// Child management methods (Add, Remove, GetChildren) are declared ONLY on
/// <see cref="ExplosionComposite"/>, so calling Add/Remove on any Leaf is rejected at compile time.
///
/// To switch to VISIBILITY / TRANSPARENCY (Matomumas) during the defense:
/// 1. Uncomment Add, Remove, and GetChildren below (either with default implementations,
///    or implement them in StrategyLeaf and RingLeaf throwing NotSupportedException).
/// 2. Optionally change ExplosionComposite variables in ExplosionPresets to IExplosionComponent.
/// </summary>
public interface IExplosionComponent : IExplosionStrategy
{
    string BombEmoji { get; }
    string GetPatternDescription();
    void Accept(IExplosionVisitor visitor);

    // --- Uncomment for VISIBILITY / TRANSPARENCY (Matomumas): ---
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
