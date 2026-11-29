namespace BombBoy.Models.Mediator;

/// <summary>
/// Mediator abstract class in the Mediator pattern.
/// </summary>
public abstract class ChatMediator
{
    public abstract void Register(ChatColleague colleague);
    public abstract void Unregister(string colleagueId);
    public abstract void Send(string message, ChatColleague colleague);
}
