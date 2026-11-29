using System;
using System.Collections.Generic;

namespace BombBoy.Models.Iterator;

/// <summary>
/// automatically filtering and yielding only alive players (player.IsAlive == true)
/// </summary>
public sealed class AlivePlayerIterator : IGameIterator<Player>
{
    private readonly Dictionary<string, Player> _players;
    private readonly int? _filterX;
    private readonly int? _filterY;
    private Dictionary<string, Player>.Enumerator _enumerator;
    private Player? _nextAlivePlayer;

    public AlivePlayerIterator(Dictionary<string, Player> players, int? filterX = null, int? filterY = null)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _filterX = filterX;
        _filterY = filterY;
        Reset();
    }

    public void Reset()
    {
        _enumerator.Dispose();
        _enumerator = _players.GetEnumerator();
        AdvanceToNextAlivePlayer();
    }

    public bool HasNext() => _nextAlivePlayer != null;

    public Player Next()
    {
        if (_nextAlivePlayer == null)
        {
            throw new InvalidOperationException("No more alive players in AlivePlayerIterator.");
        }

        Player current = _nextAlivePlayer;
        AdvanceToNextAlivePlayer();
        return current;
    }

    private void AdvanceToNextAlivePlayer()
    {
        _nextAlivePlayer = null;

        while (_enumerator.MoveNext())
        {
            Player candidate = _enumerator.Current.Value;
            bool isAlive = candidate.IsAlive;
            bool matchesX = !_filterX.HasValue || candidate.X == _filterX.Value;
            bool matchesY = !_filterY.HasValue || candidate.Y == _filterY.Value;

            if (isAlive && matchesX && matchesY)
            {
                _nextAlivePlayer = candidate;
                return;
            }
        }
    }
}
