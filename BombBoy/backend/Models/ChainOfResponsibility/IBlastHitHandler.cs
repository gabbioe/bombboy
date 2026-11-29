namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
/// Handler interface for the Chain of Responsibility pattern.
/// </summary>
public interface IBlastHitHandler
{
    IBlastHitHandler SetNext(IBlastHitHandler next);
    void Handle(BlastHitContext context);
}
