using System;

namespace BombBoy.Models.Mediator;

/// <summary>
/// ConcreteColleague 1: Represents a connected player in the mediated chatroom.
/// Sends public chat, '/@Player' whispers, and '/status' requests.
/// </summary>
public sealed class PlayerColleague : ChatColleague
{
    private readonly Action<string, string, string, string> _deliverToClient;

    public PlayerColleague(
        ChatMediator mediator,
        Player player,
        Action<string, string, string, string> deliverToClient)
        : base(mediator, player?.Id ?? throw new ArgumentNullException(nameof(player)), player.Name)
    {
        _deliverToClient = deliverToClient ?? throw new ArgumentNullException(nameof(deliverToClient));
    }

    public override void Notify(string senderName, string message, string channel)
    {
        _deliverToClient(Id, senderName, message, channel);
    }
}
