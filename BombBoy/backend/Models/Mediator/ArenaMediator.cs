using BombBoy.Models.Flyweight;
using BombBoy.Models.GridEntities;
using BombBoy.Models.Items;
using BombBoy.Models.Strategies;
using BombBoy.Models.Tiles;
using System;
using System.Collections.Generic;

namespace BombBoy.Models.Mediator;

/// <summary>
/// ConcreteMediator coordinating interactions across arena colleagues:
/// Map, Bomb, Weapon/IWeaponEffect, Player, and ground IItem entities.
/// Centralizes blast spawning, tile destruction, item drops, player hits, and chain-reaction detonations.
/// </summary>
public sealed class ArenaMediator : IArenaMediator
{
    private readonly Match _match;
    private Map? _map;
    private HashSet<(int x, int y)>? _activeDetonationTiles;
    private int _detonationDepth;

    public ArenaMediator(Match match)
    {
        _match = match ?? throw new ArgumentNullException(nameof(match));
    }

    public void RegisterMap(Map map)
    {
        ArgumentNullException.ThrowIfNull(map);
        _map = map;
        _map.SetMediator(this);
    }

    public void RegisterPlayer(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        player.SetMediator(this);
        player.CurrentWeapon?.SetMediator(this);
    }

    public void UnregisterPlayer(string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return;

        if (_match.TryGetPlayer(playerId, out var player) && player != null)
        {
            player.SetMediator(null);
        }
    }

    public void RegisterBomb(Bomb bomb)
    {
        ArgumentNullException.ThrowIfNull(bomb);
        bomb.SetMediator(this);
    }

    public void RegisterItem(IItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item is IArenaColleague colleague)
        {
            colleague.SetMediator(this);
        }
    }

    public bool IsInsideArena(int x, int y) =>
        _map != null && _map.IsValidCoord(x, y);

    public BasicTile? GetTile(int x, int y) =>
        _map?.GetTile(x, y);

    public bool CanMoveTo(int x, int y) =>
        _map != null && _map.IsValidCoord(x, y) && _map.CheckIfCanMove(x, y);

    public void BeginDetonation()
    {
        if (_detonationDepth == 0)
        {
            _activeDetonationTiles = new HashSet<(int x, int y)>();
        }
        _detonationDepth++;
    }

    public void EndDetonation()
    {
        if (_detonationDepth <= 0)
            return;

        _detonationDepth--;
        if (_detonationDepth == 0)
        {
            _activeDetonationTiles = null;
        }
    }

    public void SpawnBlast(int x, int y, string? ownerId = null, string blastEmoji = "💥", float durationSeconds = 0.5f)
    {
        if (_map == null || !_map.IsValidCoord(x, y))
            return;

        var tile = _map.GetTile(x, y);
        if (tile == null || tile.Type == "IndestructableTile")
            return;

        if (_activeDetonationTiles != null && !_activeDetonationTiles.Add((x, y)))
            return;

        // Destroy pre-existing ground items before breaking the tile so newly dropped crate loot survives.
        _match.DestroyItemsInBlast(x, y);

        _map.DamageTile(x, y);

        var blast = new Blast(x, y, durationSeconds, ownerId, blastEmoji);
        _match.RegisterBlastEntity(blast);
        _match.ApplyBlastToPlayersAt(x, y, blast);
        _match.TriggerBombChainReactionAt(x, y);
    }

    public void DestroyBlock(int x, int y) =>
        _map?.DestroyTile(x, y);

    public void NotifyBlockDestroyed(int x, int y) =>
        _match.OnBlockDestroyed(x, y);

    public bool TryPlaceBomb(Player player, IExplosionStrategy? customStrategy = null)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!player.CanAct)
            return false;

        var strategy = customStrategy ?? player.ActiveBombStrategy ?? ExplosionStrategyFlyweightFactory.GetStrategy("classic");
        var bomb = _match.CreateAndRegisterBomb(
            player.X,
            player.Y,
            player.BombRange,
            strategy,
            player.Id,
            blastEmoji: "💥",
            checkPlayerLimits: true,
            owner: player);

        if (bomb == null)
            return false;

        player.ActiveBombStrategy = strategy;
        RegisterBomb(bomb);
        _match.NotifyBombPlanted(player);
        return true;
    }

    public bool TrySpawnThrownBomb(Player player, int targetX, int targetY, string blastEmoji = "💥")
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!CanMoveTo(targetX, targetY) || _match.HasActiveBombAt(targetX, targetY))
            return false;

        var strategy = blastEmoji == "❄️"
            ? ExplosionStrategyFlyweightFactory.GetStrategy("classic")
            : player.ActiveBombStrategy;

        var bomb = _match.CreateAndRegisterBomb(
            targetX,
            targetY,
            player.BombRange,
            strategy,
            player.Id,
            blastEmoji: blastEmoji);

        if (bomb == null)
            return false;

        RegisterBomb(bomb);
        return true;
    }

    public void NotifyWeaponUsed(Player player, string weaponName) =>
        _match.NotifyWeaponUsed(player, weaponName);
}
