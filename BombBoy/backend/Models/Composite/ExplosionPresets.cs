using BombBoy.Models.Flyweight;
using BombBoy.Models.Strategies;

namespace BombBoy.Models.Composite;

/// <summary>
/// Builds nested Composite explosion trees exclusively from RingLeaf and the original Flyweight strategies.
/// </summary>
public static class ExplosionPresets
{
    /// <summary>
    /// Depth-2 Nested Composite: Starburst ((Classic + Diagonal) + HollowRing).
    /// </summary>
    public static ExplosionComposite CreateStarburst()
    {
        //IExplosionComponent tree = new ExplosionComposite("Test");
        //tree.Add(new RingLeaf());
        //IExplosionComponent leaf = new RingLeaf();
        //leaf.Add(new RingLeaf());

        var crossCore = new ExplosionComposite("CrossAndDiagonal", bombEmoji: "🌌");
        crossCore.Add(new StrategyLeaf(
            ExplosionStrategyFlyweightFactory.GetStrategy("classic"),
            label: "Classic",
            blastEmoji: "💥"));
        crossCore.Add(new StrategyLeaf(
            ExplosionStrategyFlyweightFactory.GetStrategy("diagonal"),
            label: "Diagonal",
            blastEmoji: "⚡",
            rangeBonus: 1));

        var starburst = new ExplosionComposite("Starburst", bombEmoji: "🌌");
        starburst.Add(crossCore);
        starburst.Add(new RingLeaf("HollowRing", blastEmoji: "🔮", baseRadius: 2));
        return starburst;
    }

    /// <summary>
    /// Depth-2 Nested Composite: DoubleRing ((HollowRing r=1 + HollowRing r=3) + Piercing).
    /// </summary>
    public static ExplosionComposite CreateDoubleRing()
    {
        var dualRings = new ExplosionComposite("DualRings", bombEmoji: "☯️");
        dualRings.Add(new RingLeaf("HollowRing(1)", blastEmoji: "💥", baseRadius: 1, scaleWithRange: false));
        dualRings.Add(new RingLeaf("HollowRing(3)", blastEmoji: "🔮", baseRadius: 3, scaleWithRange: true));

        var doubleRing = new ExplosionComposite("DoubleRing", bombEmoji: "☯️");
        doubleRing.Add(dualRings);
        doubleRing.Add(new StrategyLeaf(
            ExplosionStrategyFlyweightFactory.GetStrategy("piercing"),
            label: "Piercing",
            blastEmoji: "⚡",
            rangeBonus: 2));
        return doubleRing;
    }

    /// <summary>
    /// Non-mutating fusion used by BombFusionPowerup: wraps the player's current strategy and adds a new Leaf shape.
    /// </summary>
    public static ExplosionComposite Fuse(IExplosionStrategy current, string fusionKey)
    {
        IExplosionComponent existingNode = current is IExplosionComponent comp
            ? comp
            : new StrategyLeaf(current, IExplosionComponent.Describe(current), blastEmoji: "💥");

        IExplosionComponent newShape = fusionKey switch
        {
            "ring"      => new RingLeaf("HollowRing", blastEmoji: "🔮", baseRadius: 2),
            "diagonal"  => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("diagonal"), "Diagonal", "⚡", rangeBonus: 1),
            "area"      => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("area"), "AreaBox", "💥"),
            "floodfill" => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("floodfill"), "FloodFill", "☢️"),
            _           => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("piercing"), "Piercing", "⚡", rangeBonus: 1)
        };

        var fused = new ExplosionComposite("Fused", bombEmoji: "⚛️");
        fused.Add(existingNode);
        fused.Add(newShape);
        return fused;
    }
}
