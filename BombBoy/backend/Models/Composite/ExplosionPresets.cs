using BombBoy.Models.Flyweight;
using BombBoy.Models.Strategies;

namespace BombBoy.Models.Composite;

/// <summary>
/// Builds nested Composite explosion trees and handles dynamic Bomb Fusion upgrades.
/// </summary>
public static class ExplosionPresets
{
    /// <summary>
    /// Depth-2 Nested Composite: Starburst (nested Cross + FrostX core combined with an outer VoidRing).
    /// </summary>
    public static ExplosionComposite CreateStarburst()
    {
        var crossCore = new ExplosionComposite("StarCore", bombEmoji: "🌌");
        crossCore.Add(new StrategyLeaf(
            ExplosionStrategyFlyweightFactory.GetStrategy("classic"),
            label: "VoidCross",
            blastEmoji: "🔮"));
        crossCore.Add(new StrategyLeaf(
            ExplosionStrategyFlyweightFactory.GetStrategy("diagonal"),
            label: "FrostX",
            blastEmoji: "❄️",
            rangeBonus: 2));

        var starburst = new ExplosionComposite("Starburst", bombEmoji: "🌌");
        starburst.Add(crossCore);
        starburst.Add(new RingLeaf("VoidRing", blastEmoji: "⚡", baseRadius: 2));
        return starburst;
    }

    /// <summary>
    /// Depth-2 Nested Composite: DoubleRing (nested inner + outer rings bridged by piercing beams).
    /// </summary>
    public static ExplosionComposite CreateDoubleRing()
    {
        var dualRings = new ExplosionComposite("DualRings", bombEmoji: "☯️");
        dualRings.Add(new RingLeaf("InnerFire", blastEmoji: "💥", baseRadius: 1, scaleWithRange: false));
        dualRings.Add(new RingLeaf("OuterFrost", blastEmoji: "❄️", baseRadius: 3, scaleWithRange: true));

        var vortex = new ExplosionComposite("DoubleRing", bombEmoji: "☯️");
        vortex.Add(dualRings);
        vortex.Add(new StrategyLeaf(
            ExplosionStrategyFlyweightFactory.GetStrategy("piercing"),
            label: "PlasmaBridge",
            blastEmoji: "⚡",
            rangeBonus: 2));
        return vortex;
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
            "ring"     => new RingLeaf("VoidRing", blastEmoji: "🔮", baseRadius: 2),
            "diagonal" => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("diagonal"), "FrostX", "❄️", rangeBonus: 2),
            "area"     => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("area"), "AreaBox", "💥"),
            _          => new StrategyLeaf(ExplosionStrategyFlyweightFactory.GetStrategy("piercing"), "PlasmaLance", "⚡", rangeBonus: 2)
        };

        var fused = new ExplosionComposite("Fused", bombEmoji: "⚛️");
        fused.Add(existingNode);
        fused.Add(newShape);
        return fused;
    }
}
