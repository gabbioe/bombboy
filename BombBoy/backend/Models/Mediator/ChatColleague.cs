using System;

namespace BombBoy.Models.Mediator;

/// <summary>
/// Colleague abstract class in the Mediator pattern.
/// Each colleague holds a reference only to its ChatMediator, never to other colleagues directly.
/// </summary>
public abstract class ChatColleague
{
    protected ChatMediator mediator;

    public string Id { get; }
    public string Name { get; }

    protected ChatColleague(ChatMediator mediator, string id, string name)
    {
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public virtual void Send(string message)
    {
        mediator.Send(message, this);
    }

    public abstract void Notify(string senderName, string message, string channel);
}
