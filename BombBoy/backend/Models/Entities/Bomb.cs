namespace BombBoy.Models.GridEntities;

using BombBoy.Models.Composite;
using BombBoy.Models.Flyweight;
using BombBoy.Models.Mediator;
using BombBoy.Models.Strategies;

public class Bomb : Entity, IArenaColleague
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Range { get; set; }
    public float Timer { get; set; } = 3.0f; // 3 seconds until detonation
    public string OwnerId { get; set; }
    public string BlastEmoji { get; set; } = "💥";

    public IArenaMediator? Mediator { get; private set; }
    public void SetMediator(IArenaMediator? mediator) => Mediator = mediator;

    // Strategy / Composite Pattern Context
    public IExplosionStrategy Strategy { get; set; }

    public Bomb(int x, int y, int range, IExplosionStrategy strategy, string ownerId, string blastEmoji = "💥") 
        : base(layer: 1, type: strategy is IExplosionComponent comp ? comp.BombEmoji : "💣")
    {
        X = x;
        Y = y;
        Range = range;
        Strategy = strategy ?? ExplosionStrategyFlyweightFactory.GetStrategy("classic");
        OwnerId = ownerId;
        BlastEmoji = blastEmoji;
    }

    public override bool CanWalk() => false; // Blocks player walking

    // Chain reaction: detonates immediately when hit by another blast
    public override bool DoDamage()
    {
        Timer = 0f;
        return true;
    }

    public bool Tick(float deltaTime)
    {
        Timer -= deltaTime;
        return Timer <= 0;
    }

    public void Detonate(IArenaMediator? mediatorOverride = null)
    {
        var activeMediator = mediatorOverride ?? Mediator;
        if (activeMediator == null)
            return;

        activeMediator.BeginDetonation();
        try
        {
            // Delegate explosion to the strategy (Leaf or Composite tree)
            Strategy.Explode(activeMediator, X, Y, Range, OwnerId, BlastEmoji);
        }
        finally
        {
            activeMediator.EndDetonation();
        }
    }
}