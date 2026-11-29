namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
/// Abstract base handler providing default chaining behavior (SetNext / PassToNext).
/// </summary>
public abstract class BlastHitHandlerBase : IBlastHitHandler
{
    private IBlastHitHandler? _next;

    public IBlastHitHandler SetNext(IBlastHitHandler next)
    {
        _next = next;
        return next;
    }

    public abstract void Handle(BlastHitContext context);

    protected void PassToNext(BlastHitContext context)
    {
        _next?.Handle(context);
    }
}
