using Bombboy.Models.MapBuilders;
using Bombboy.Models.Tiles;
using BombBoy.Models.Bridge;
using BombBoy.Models.Flyweight;
using BombBoy.Models.GridEntities;
using BombBoy.Models.ItemFactories;
using BombBoy.Models.Items;
using BombBoy.Models.Iterator;
using BombBoy.Models.Memento;
using BombBoy.Models.Tiles;
using BombBoy.Models.Observer;
using BombBoy.Models.State;
using BombBoy.Models.Strategies;
using BombBoy.Models.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BombBoy.Models
{
    public class Match : IGameEventSubject, IMatchVisitable, IGameAggregate<IItem>, IGameAggregate<Player>
    {
        private readonly List<IGameEventObserver> _observers = new();

        private int PlayerCount = 0;
        private Map? _mapPrototype;
        private Map GameMap = null!;
        private Dictionary<(int x, int y), List<Entity>> Entities = new();

        private int[][] StartingPositions = new int[4][];
        private List<int> AvailableStartingPositions = new List<int> { 0, 1, 2, 3 };
        private List<Bomb> ActiveBombs = new();
        private List<Blast> ActiveBlasts = new();
        private Dictionary<string, Player> Players = new Dictionary<string, Player>();

        // for items (weapons and powerups):
        private List<IItem> _items = new List<IItem>();
        private IAbstractItemFactory _itemFactory;
        private readonly PlayerBuffCaretaker _buffCaretaker = new();
        private Random _rand = new Random();

        public Match(IAbstractItemFactory? itemFactory = null)
        {
            _itemFactory = itemFactory ?? new BasicItemFactory();
        }

        public string CurrentMapType { get; private set; } = "normal";
        public event Action<Player, Player?>? OnPlayerEliminated;

        #region Observer Pattern Implementation
        public void Attach(IGameEventObserver observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void Detach(IGameEventObserver observer)
        {
            _observers.Remove(observer);
        }

        private void NotifyObservers(Action<IGameEventObserver> notifyAction)
        {
            foreach (var obs in _observers.ToList())
            {
                notifyAction(obs);
            }
        }

        public void NotifyPlayerDied(Player victim, Player? killer)
        {
            NotifyObservers(obs => obs.OnPlayerDied(victim, killer));
            OnPlayerEliminated?.Invoke(victim, killer);
        }

        public void NotifyRoundEnded(Player? winner, int roundNumber, int totalRounds) =>
            NotifyObservers(obs => obs.OnRoundEnded(winner, roundNumber, totalRounds));

        public void NotifyMatchEnded(Player? champion, List<PlayerStats> finalStandings) =>
            NotifyObservers(obs => obs.OnMatchEnded(champion, finalStandings));

        public void NotifyBombPlanted(Player player) =>
            NotifyObservers(obs => obs.OnBombPlanted(player));

        public void NotifyBombExploded(int x, int y) =>
            NotifyObservers(obs => obs.OnBombExploded(x, y));

        public void NotifyPlayerDamaged(Player victim, Player? attacker = null) =>
            NotifyObservers(obs => obs.OnPlayerDamaged(victim, attacker));

        public void NotifyPlayerDrowned(Player victim) =>
            NotifyObservers(obs => obs.OnPlayerDrowned(victim));

        public void NotifyItemSpawned(int x, int y) =>
            NotifyObservers(obs => obs.OnItemSpawned(x, y));

        public void NotifyItemPickedUp(Player player, string itemType) =>
            NotifyObservers(obs => obs.OnItemPickedUp(player, itemType));

        public void NotifyTileDestroyed(int x, int y) =>
            NotifyObservers(obs => obs.OnTileDestroyed(x, y));

        public void NotifyWeaponUsed(Player player, string weaponName) =>
            NotifyObservers(obs => obs.OnWeaponUsed(player, weaponName));

        public void NotifyRoundStarted(int roundNumber, string mapType) =>
            NotifyObservers(obs => obs.OnRoundStarted(roundNumber, mapType));

        public void NotifyPlayerMoved(Player player, string mapType) =>
            NotifyObservers(obs => obs.OnPlayerMoved(player, mapType));

        public void NotifyPlayerJoined(string playerName) =>
            NotifyObservers(obs => obs.OnPlayerJoined(playerName));

        public void NotifyPlayerLeft(string playerName) =>
            NotifyObservers(obs => obs.OnPlayerLeft(playerName));
        #endregion

        public bool ApplyDamage(Player victim, Player? killer)
        {
            if (!victim.IsAlive) return false;

            int previousLives = victim.Lives;
            bool died = victim.TakeDamage();
            if (died)
            {
                NotifyPlayerDied(victim, killer);
            }
            else
            {
                if (victim.Lives < previousLives)
                {
                    // Player survived by losing an extra life: restore baseline Memento to clear accumulated buffs
                    int remainingLives = victim.Lives;
                    _buffCaretaker.ClearAllBuffs(victim);
                    victim.Lives = remainingLives;
                }
                NotifyPlayerDamaged(victim, killer);
            }
            return died;
        }

        public void ApplyBlastEffect(Player victim, Blast blast)
        {
            if (!victim.IsAlive) return;

            Player? attacker = null;
            if (!string.IsNullOrEmpty(blast.OwnerId))
            {
                Players.TryGetValue(blast.OwnerId, out attacker);
            }

            if (blast.IsFrost)
            {
                FrostFreezeEffect.ApplyFreezeToPlayer(victim);
                NotifyPlayerDamaged(victim, attacker);
            }
            else
            {
                ApplyDamage(victim, attacker);
            }
        }

        public string GetMapStringFormat()
        {
            return GameMap.ReturnMapToConsole();
        }

        public void GenerateMap(string mapType = "normal")
        {
            CurrentMapType = mapType;
            IMapBuilder builder = new StandartSmallMapBuilder();
            if (mapType == "ice")
                builder = new WateryBigMapBuilder();

            GameMap = builder.GetResult();
            Console.WriteLine(GameMap.ReturnMapToJSon());
            _mapPrototype = GameMap.DeepCopy();
            // subscribe to Block Destroyed event to spawn items
            SubscribeMapevents(GameMap);

            StartingPositions[0] = new[] { 1, 1 };
            StartingPositions[1] = new[] { 1, GameMap.GetX() -2 };
            StartingPositions[2] = new[] { GameMap.GetX() - 2, 1 };
            StartingPositions[3] = new[] { GameMap.GetX() - 2, GameMap.GetY() - 2 };
            
        }

        /// <summary>
        /// moves the player on the map
        /// </summary>
        /// <param name="dx"> change in possition</param>
        /// <param name="dy"> change in possition</param>
        /// <param name="PlayerId"></param>
        /// <returns>True if player did move, False if player did not move</returns>
        public bool MovePlayer(int dx, int dy, string PlayerId)
        {
            
            if (Players.TryGetValue(PlayerId, out var player))
            {
                if (!player.CanMove)
                    return false;

                if (Math.Abs(dx) + Math.Abs(dy) < 2)
                {
                    int x = Players[PlayerId].X;
                    int y = Players[PlayerId].Y;
                    if (GameMap.IsValidCoord(x + dx, y + dy) && (player.CanPassThroughWalls || GameMap.CheckIfCanMove(x + dx, y + dy)))
                    {
                        player.X = x + dx;
                        player.Y = y + dy;
                        NotifyPlayerMoved(player, CurrentMapType);

                        var blast = ActiveBlasts.FirstOrDefault(b => b.X == player.X && b.Y == player.Y);
                        if (blast != null)
                        {
                            ApplyBlastEffect(player, blast);
                        }
                        switch (dx, dy)
                        {
                            case (0, -1): player.Direction = "Up"; break;
                            case (0, 1): player.Direction = "Down"; break;
                            case (1, 0): player.Direction = "Right"; break;
                            case (-1, 0): player.Direction = "Left"; break;
                        }
                        // check for item pickup
                        CheckPickups(player);

                        // SpeedDecorator effect: move an additional step if speed bonus is active, player state permits, and next tile is clear
                        if (player.IsAlive && player.CanMove && player.State.AllowsSpeedBonus && player.SpeedBonus > 0)
                        {
                            int nx = player.X + dx;
                            int ny = player.Y + dy;
                            if (GameMap.IsValidCoord(nx, ny) && (player.CanPassThroughWalls || GameMap.CheckIfCanMove(nx, ny)))
                            {
                                player.X = nx;
                                player.Y = ny;
                                CheckPickups(player);
                            }
                        }

                        return true;


                    }
                    return false;
                }
                throw new ArgumentException($"Player can only move in one direction at once, either dx({dx}) or dy({dy}) MUST be zero");
            }
            throw new ArgumentException($"Player with id {PlayerId} doesn't exist");            
        }

        public void ResetForNewRound(string mapType = "normal", bool useSameMap = false)
        {
            CurrentMapType = mapType;
            
            ActiveBombs.Clear();
            ActiveBlasts.Clear();
            _items.Clear();
            Entities.Clear();
            _itemSpawnTimer = 0f;

            if (mapType.ToLower() == "ice")
            {
                _itemFactory = new FrozenItemFactory();
            }
            else
            {
                _itemFactory = new BasicItemFactory();
            }

            if (useSameMap && _mapPrototype != null)
            {
                GameMap = _mapPrototype.DeepCopy();
                SubscribeMapevents(GameMap);
            }
            else
            {
                GenerateMap(mapType);
            }

            AvailableStartingPositions = new List<int> { 0, 1, 2, 3 };
            foreach (var p in Players.Values)
            {
                // Restore player to clean baseline Memento (clears all buffs, weapons, decorators, and status states)
                _buffCaretaker.ClearAllBuffs(p);
                if (AvailableStartingPositions.Count > 0)
                {
                    p.StartingLocation = AvailableStartingPositions[0];
                    AvailableStartingPositions.RemoveAt(0);
                    int[] loc = StartingPositions[p.StartingLocation];
                    p.X = loc[0];
                    p.Y = loc[1];
                }
            }
        }

        public List<Player> GetAlivePlayers()
        {
            var alivePlayers = new List<Player>();
            var aliveIterator = CreateAlivePlayerIterator();
            while (aliveIterator.HasNext())
            {
                alivePlayers.Add(aliveIterator.Next());
            }
            return alivePlayers;
        }

        public List<Player> GetAllPlayersList()
        {
            return Players.Values.ToList();
        }

        public int[]? AddPlayer(Player newPlayer)
        {
            if (Players.Count < 4 && AvailableStartingPositions.Count > 0)
            {
                Players[newPlayer.Id] = newPlayer;
                _buffCaretaker.SaveBaseline(newPlayer);
                int locIndex = AvailableStartingPositions[0];
                int[] playerLocation = StartingPositions[locIndex] ?? new[] { 1, 1 };
                newPlayer.StartingLocation = locIndex;
                AvailableStartingPositions.RemoveAt(0);
                newPlayer.X = playerLocation[0];
                newPlayer.Y = playerLocation[1];
                PlayerCount = Players.Count;
                return playerLocation;
            }

            return null;
        }
        
        public bool RemovePlayer(string playerId)
        {
            if (Players.TryGetValue(playerId, out var player))
            {
                Players.Remove(playerId);
                _buffCaretaker.RemovePlayer(playerId);
                if (!AvailableStartingPositions.Contains(player.StartingLocation))
                {
                    AvailableStartingPositions.Add(player.StartingLocation);
                }
                PlayerCount = Players.Count;
                return true;
            }
            return false;
        }

        public bool AreAllPlayersDead()
        {
            return Players.Count > 0 && !CreateAlivePlayerIterator().HasNext();
        }

        public bool PlaceBomb(Player player, IExplosionStrategy? customStrategy = null)
        {
            if (!player.CanAct)
                return false;

            int playerCurrentBombs = ActiveBombs.Count(b => b.OwnerId == player.Id);
            if (playerCurrentBombs >= player.BombCount)
                return false;
            if (ActiveBombs.Any(b => b.X == player.X && b.Y == player.Y))
                return false;

            var strategy = customStrategy ?? player.ActiveBombStrategy ?? ExplosionStrategyFlyweightFactory.GetStrategy("classic");
            player.ActiveBombStrategy = strategy;
            var bomb = new Bomb(player.X, player.Y, player.BombRange, strategy, player.Id);
            ActiveBombs.Add(bomb);
            AddEntityToGrid(bomb.X, bomb.Y, bomb);
            NotifyBombPlanted(player);
            return true;
        }

        // method to spawn items when a block is destroyed
        public void OnBlockDestroyed(int x, int y)
        {
            NotifyTileDestroyed(x, y);
            // 20% chance to spawn an item
            if (_rand.Next(0, 100) < 20)
            {
                SpawnRandomItem(x, y);
            }
        }

        // method to spawn items periodically (called in Update)
        private float _itemSpawnTimer = 0f;
        private float _itemSpawnInterval = 10f; // every 10 seconds

        // Called every game tick
        public void Update(float deltaTime)
        {
            // update shields and player condition states
            foreach (var player in Players.Values)
            {
                player.UpdateDecorators(deltaTime);
                player.UpdateState(this, GameMap, deltaTime);
            }            
            //update bombs
            for (int i = ActiveBombs.Count - 1; i >= 0; i--)
            {
                var bomb = ActiveBombs[i];
                if (bomb.Tick(deltaTime))
                {
                    bomb.Detonate(GameMap);
                    NotifyBombExploded(bomb.X, bomb.Y);
                    RemoveEntityFromGrid(bomb.X, bomb.Y, bomb);
                    ActiveBombs.RemoveAt(i);
                }
            }
            //update blasts
            for (int i = ActiveBlasts.Count - 1; i >= 0; i--)
            {
                var blast = ActiveBlasts[i];
                if (blast.Tick(deltaTime))
                {
                    RemoveEntityFromGrid(blast.X, blast.Y, blast);
                    ActiveBlasts.RemoveAt(i);
                }
            }

            // despawn items after 30s on the ground using ActiveMapItemIterator
            var activeItemIterator = CreateActiveItemIterator();
            while (activeItemIterator.HasNext())
            {
                var item = activeItemIterator.Next();
                if (item.TickLifetime(deltaTime))
                {
                    item.Destroy();
                    _items.Remove(item);
                }
            }

            // item spawn timer
            _itemSpawnTimer += deltaTime;
            if (_itemSpawnTimer >= _itemSpawnInterval)
            {
                _itemSpawnTimer = 0f;
                TrySpawnRandomItemOnFloor();
            }
        }

        public IGameIterator<IItem> CreateIterator() => new ActiveMapItemIterator(_items);

        IGameIterator<Player> IGameAggregate<Player>.CreateIterator() => new AlivePlayerIterator(Players);

        public ActiveMapItemIterator CreateActiveItemIterator(int? filterX = null, int? filterY = null) =>
            new ActiveMapItemIterator(_items, filterX, filterY);

        public AlivePlayerIterator CreateAlivePlayerIterator(int? filterX = null, int? filterY = null) =>
            new AlivePlayerIterator(Players, filterX, filterY);

        private void TrySpawnRandomItemOnFloor()
        {
            var availableFloorCoords = new List<(int X, int Y)>();
            var floorIterator = GameMap.CreateFloorTileIterator();

            while (floorIterator.HasNext())
            {
                var (x, y, _) = floorIterator.Next();
                var itemAtTileIterator = CreateActiveItemIterator(x, y);
                if (!itemAtTileIterator.HasNext())
                {
                    availableFloorCoords.Add((x, y));
                }
            }

            if (availableFloorCoords.Count > 0)
            {
                var chosen = availableFloorCoords[_rand.Next(0, availableFloorCoords.Count)];
                SpawnRandomItem(chosen.X, chosen.Y);
            }
        }

        private void SpawnRandomItem(int x, int y)
        {
            IItem newItem;
            if (_rand.Next(0, 2) == 0)
            {
                newItem = _itemFactory.CreatePowerup(x, y);
            }
            else
            {
                newItem = _itemFactory.CreateWeapon(x, y);
            }
            _items.Add(newItem);
            NotifyItemSpawned(x, y);
        }

        public (int x, int y)? SpawnConsoleItem(string kind)
        {
            var spot = FindRandomOpenFloorTile(avoidItems: true);
            if (!spot.HasValue)
                return null;

            var (x, y) = spot.Value;
            IItem? item = kind.ToLowerInvariant() switch
            {
                "weapon" => _itemFactory.CreateWeapon(x, y),
                "powerup" => _itemFactory.CreatePowerup(x, y),
                "fusion" or "crate" => CurrentMapType.ToLowerInvariant() == "ice"
                    ? new FrozenBombFusionPowerup(x, y)
                    : new BombFusionPowerup(x, y),
                "shield" => CurrentMapType.ToLowerInvariant() == "ice"
                    ? new FrozenShieldPowerup(x, y)
                    : new ShieldPowerup(x, y),
                _ => null
            };

            if (item == null)
                return null;

            _items.Add(item);
            NotifyItemSpawned(x, y);
            return (x, y);
        }

        public (int x, int y)? SpawnConsoleBomb(Player owner)
        {
            var spot = FindRandomOpenFloorTile(avoidItems: false);
            if (!spot.HasValue)
                return null;

            var (x, y) = spot.Value;
            var bomb = new Bomb(x, y, owner.BombRange, owner.ActiveBombStrategy, owner.Id);
            ActiveBombs.Add(bomb);
            AddEntityToGrid(x, y, bomb);
            NotifyBombPlanted(owner);
            return (x, y);
        }

        public int ClearDestructibleBlocks(int maxCount = 999)
        {
            int cleared = 0;
            for (int x = 1; x < GameMap.GetX() - 1 && cleared < maxCount; x++)
            {
                for (int y = 1; y < GameMap.GetY() - 1 && cleared < maxCount; y++)
                {
                    if (GameMap.GetTile(x, y) is DestructableTile)
                    {
                        GameMap.DestroyTile(x, y);
                        cleared++;
                    }
                }
            }
            return cleared;
        }

        private (int x, int y)? FindRandomOpenFloorTile(bool avoidItems)
        {
            for (int attempt = 0; attempt < 40; attempt++)
            {
                int x = _rand.Next(1, GameMap.GetX() - 1);
                int y = _rand.Next(1, GameMap.GetY() - 1);
                bool ok = GameMap.GetTile(x, y)?.Type == "Tile"
                    && !ActiveBombs.Any(b => b.X == x && b.Y == y)
                    && (!avoidItems || !_items.Any(i => i.X == x && i.Y == y));
                if (ok)
                    return (x, y);
            }
            return null;
        }

        // method to check for pickups
        public void CheckPickups(Player player)
        {
            var itemIterator = CreateActiveItemIterator(player.X, player.Y);
            if (itemIterator.HasNext())
            {
                var item = itemIterator.Next();
                _buffCaretaker.SavePreBuffCheckpoint(player, item.GetType().Name);
                item.Pickup(player);
                _items.Remove(item);
                NotifyItemPickedUp(player, item is Weapon ? "Weapon" : "Powerup");
            }
        }

        // method to handle item destruction by blasts
        public void DestroyItemsInBlast(int x, int y)
        {
            var itemIterator = CreateActiveItemIterator(x, y);
            while (itemIterator.HasNext())
            {
                var item = itemIterator.Next();
                item.Destroy();
                _items.Remove(item);
            }
        }
                
        public List<ItemDto> GetAllItems()
        {
            var statsVisitor = new MatchStatisticsVisitor();
            Accept(statsVisitor);
            return statsVisitor.ItemDtos;
        }

        /// <summary>
        /// data transfer object for items
        /// </summary>
        /// <param name="X"></param>
        /// <param name="Y"></param>
        /// <param name="Emoji"></param>
        public record ItemDto(int X, int Y, string Emoji);

        private void AddEntityToGrid(int x, int y, Entity entity)
        {
            if (!Entities.TryGetValue((x, y), out var list))
            {
                list = new List<Entity>();
                Entities[(x, y)] = list;
            }
            list.Add(entity);
        }

        private void RemoveEntityFromGrid(int x, int y, Entity entity)
        {
            if (Entities.TryGetValue((x, y), out var list))
            {
                list.Remove(entity);
                if (list.Count == 0)
                    Entities.Remove((x, y));
            }
        }

        public bool TrySpawnThrownBomb(Player player, int tx, int ty, string blastEmoji = "💥")
        {
            bool tileIsClear = GameMap.IsValidCoord(tx, ty)
                && GameMap.CheckIfCanMove(tx, ty)
                && !ActiveBombs.Any(b => b.X == tx && b.Y == ty);

            if (!tileIsClear)
                return false;

            var bomb = new Bomb(tx, ty, player.BombRange, player.ActiveBombStrategy, player.Id, blastEmoji);
            ActiveBombs.Add(bomb);
            AddEntityToGrid(tx, ty, bomb);
            return true;
        }

        // weapon usage logic (delegates to Weapon Template Method)
        public void UseWeapon(Player player)
        {
            player.CurrentWeapon?.Use(player, this, GameMap);
        }

        public void Accept(IMatchVisitor visitor)
        {
            GameMap.Accept(visitor);

            foreach (var e in Entities)
            {
                if (e.Value.Count > 0)
                {
                    e.Value.Sort();
                    visitor.VisitEntitySlot(e.Key.x, e.Key.y, e.Value[0]);
                }
            }

            var itemIterator = CreateActiveItemIterator();
            while (itemIterator.HasNext())
            {
                itemIterator.Next().Accept(visitor);
            }

            foreach (var p in Players.Values)
            {
                p.Accept(visitor);
            }
        }

        //returns two jsons in one (first Bottom layer(tiles), then Top Layer(entities))
        public string GetFullGameMapJson(bool ToConsole = false)
        {
            var visitor = new JsonMatchRenderVisitor();
            Accept(visitor);
            return visitor.BuildCombinedJson(AreAllPlayersDead(), Players.Count, ToConsole);
        }

        private void SubscribeMapevents(Map map)
        {
            map.OnBlockDestroyed += OnBlockDestroyed;
            map.OnBlastSpawnedWithOwner += (bx, by, durationTicks, ownerId) =>
            {
                var blast = new Blast(bx, by, 0.5f, ownerId, map.CurrentBlastEmoji);
                AddEntityToGrid(bx, by, blast);
                ActiveBlasts.Add(blast);

                // destroy items in blast
                DestroyItemsInBlast(bx, by);

                var hitPlayersIterator = CreateAlivePlayerIterator(bx, by);
                while (hitPlayersIterator.HasNext())
                {
                    ApplyBlastEffect(hitPlayersIterator.Next(), blast);
                }

                var hitBomb = ActiveBombs.FirstOrDefault(b => b.X == bx && b.Y == by);
                if (hitBomb != null)
                {
                    hitBomb.DoDamage();
                }
            };
        }

    }
}
