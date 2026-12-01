using System;
using System.Collections.Generic;
using System.Linq;
using BombBoy.Models.Mediator;
using BombBoy.Models.Visitor;

namespace BombBoy.Models.Composite;

/// <summary>
/// Composite node in the Composite pattern (Safetiness variant).
/// Stores child <see cref="IExplosionComponent"/> nodes (leaves or nested composites) and executes them uniformly.
/// </summary>
public class ExplosionComposite : IExplosionComponent
{
    private readonly List<IExplosionComponent> _children = new();

    public string Name { get; }
    public string BombEmoji { get; }

    public ExplosionComposite(string name = "Combo", string bombEmoji = "⚛️")
    {
        Name = name;
        BombEmoji = bombEmoji;
    }

    // --- Child Management (SAFETINESS: declared only on ExplosionComposite, not on IExplosionComponent) ---

    public void Add(IExplosionComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        if (ReferenceEquals(this, component))
            throw new InvalidOperationException("A composite explosion component cannot add itself as a child.");

        _children.Add(component);
    }

    public bool Remove(IExplosionComponent component) => _children.Remove(component);

    public IReadOnlyList<IExplosionComponent> GetChildren() => _children.AsReadOnly();

    // --- Uniform Component Operations ---

    public void Explode(IArenaMediator mediator, int originX, int originY, int range, string? ownerId = null, string blastEmoji = "💥")
    {
        foreach (var child in _children)
        {
            child.Explode(mediator, originX, originY, range, ownerId, blastEmoji);
        }
    }

    public void Accept(IExplosionVisitor visitor) => visitor.VisitComposite(this);

    public string GetPatternDescription() =>
        _children.Count == 0
            ? Name
            : $"{Name} [{string.Join(" + ", _children.Select(c => c.GetPatternDescription()))}]";

    public bool ContainsStrategyType(Type strategyType)
    {
        foreach (var child in _children)
        {
            if (child.GetType() == strategyType)
                return true;

            if (child is StrategyLeaf leaf && leaf.InnerStrategy.GetType() == strategyType)
                return true;

            if (child is ExplosionComposite nested && nested.ContainsStrategyType(strategyType))
                return true;
        }
        return false;
    }
}
