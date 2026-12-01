namespace BombBoy.Models.Mediator;

/// <summary>
/// Colleague contract for arena participants coordinated by <see cref="IArenaMediator"/>.
/// </summary>
public interface IArenaColleague
{
    IArenaMediator? Mediator { get; }
    void SetMediator(IArenaMediator? mediator);
}
