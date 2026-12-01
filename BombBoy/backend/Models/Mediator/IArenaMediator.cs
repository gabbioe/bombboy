using BombBoy.Models.GridEntities;
using BombBoy.Models.Items;
using BombBoy.Models.Strategies;
using BombBoy.Models.Tiles;

namespace BombBoy.Models.Mediator;

/// <summary>
/// Mediator interface decoupling arena colleagues (Map, Bomb, Weapon/IWeaponEffect, Player, IItem)
/// from direct cross-references and Map/Match event back-channels.
/// </summary>
public interface IArenaMediator
{
    void RegisterMap(Map map);
    void RegisterPlayer(Player player);
    void UnregisterPlayer(string playerId);
    void RegisterBomb(Bomb bomb);
    void RegisterItem(IItem item);

    bool IsInsideArena(int x, int y);
    BasicTile? GetTile(int x, int y);
    bool CanMoveTo(int x, int y);

    void BeginDetonation();
    void EndDetonation();
    void SpawnBlast(int x, int y, string? ownerId = null, string blastEmoji = "💥", float durationSeconds = 0.5f);

    void DestroyBlock(int x, int y);
    void NotifyBlockDestroyed(int x, int y);

    bool TryPlaceBomb(Player player, IExplosionStrategy? customStrategy = null);
    bool TrySpawnThrownBomb(Player player, int targetX, int targetY, string blastEmoji = "💥");
    void NotifyWeaponUsed(Player player, string weaponName);
}
