using System;
using System.Collections.Concurrent;
using System.Linq;

namespace BombBoy.Models.Mediator;

/// <summary>
/// ConcreteMediator in the Mediator pattern.
/// Coordinates interaction across 3 distinct colleague classes:
///   1. PlayerColleague (public chat, '/@name' whispers, '/status' queries)
///   2. AnnouncerColleague ('/status' telemetry replies and round announcements)
///   3. SoundColleague (audio alert cues on whispers and status queries)
/// </summary>
public sealed class ChatroomMediator : ChatMediator
{
    private readonly ConcurrentDictionary<string, PlayerColleague> _players = new();

    public AnnouncerColleague? Announcer { get; set; }
    public SoundColleague? Sound { get; set; }

    public override void Register(ChatColleague colleague)
    {
        switch (colleague)
        {
            case PlayerColleague player:
                _players[player.Id] = player;
                break;
            case AnnouncerColleague announcer:
                Announcer = announcer;
                break;
            case SoundColleague sound:
                Sound = sound;
                break;
        }
    }

    public override void Unregister(string colleagueId)
    {
        _players.TryRemove(colleagueId, out _);
    }

    public PlayerColleague? GetPlayerColleague(string connectionId) =>
        _players.GetValueOrDefault(connectionId);

    public override void Send(string message, ChatColleague colleague)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        string trimmed = message.Trim();

        // 1. Messages from AnnouncerColleague -> broadcast on Announcer channel
        if (colleague is AnnouncerColleague)
        {
            BroadcastToAllPlayers(colleague.Name, trimmed, "Announcer");
            return;
        }

        // 2. Messages from a PlayerColleague
        if (colleague is PlayerColleague sender)
        {
            // 2a. '/status' -> route to AnnouncerColleague + trigger SoundColleague
            if (trimmed.Equals("/status", StringComparison.OrdinalIgnoreCase))
            {
                Sound?.Notify(sender.Name, trimmed, "Status");
                Announcer?.Notify(sender.Name, trimmed, "Announcer");
                return;
            }

            // 2b. '/@PlayerName secret' -> private whisper + trigger SoundColleague
            if (trimmed.StartsWith("/@", StringComparison.Ordinal))
            {
                HandleWhisper(sender, trimmed);
                return;
            }

            // 2c. Standard public chat -> broadcast to all PlayerColleagues
            BroadcastToAllPlayers(sender.Name, trimmed, "Public");
        }
    }

    private void HandleWhisper(PlayerColleague sender, string trimmed)
    {
        int firstSpace = trimmed.IndexOf(' ');
        if (firstSpace <= 2 || firstSpace >= trimmed.Length - 1)
        {
            sender.Notify("System", "Usage: /@PlayerName <message>", "System");
            return;
        }

        string targetQuery = trimmed[2..firstSpace];
        string body = trimmed[(firstSpace + 1)..].Trim();

        var recipient = _players.Values.FirstOrDefault(p =>
            p.Name.Contains(targetQuery, StringComparison.OrdinalIgnoreCase));

        if (recipient == null)
        {
            sender.Notify("System", $"No player matching '{targetQuery}' found.", "System");
            return;
        }

        Sound?.Notify(sender.Name, body, "Whisper");
        recipient.Notify($"{sender.Name} → You", body, "Whisper");
        if (recipient.Id != sender.Id)
        {
            sender.Notify($"You → {recipient.Name}", body, "Whisper");
        }
    }

    private void BroadcastToAllPlayers(string senderName, string message, string channel)
    {
        foreach (var playerColleague in _players.Values)
        {
            playerColleague.Notify(senderName, message, channel);
        }
    }
}
