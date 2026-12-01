# BombBoy

A real-time multiplayer **Bomberman**-inspired web game built for the KTU module programme T120B516 "Object-Oriented Programme Design", with **ASP.NET Core (.NET 10)**, **SignalR**, and an HTML5/JavaScript client. The project serves as an interactive architecture sandbox demonstrating **20 GoF design patterns** working together in a live arena.

---

## Getting Started

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- A modern web browser (Chrome, Edge, Firefox)

### Run the Game
From the repository root:

```bash
dotnet run --project BombBoy/backend/Bombboy.csproj
```

Or open `BombBoy/backend/Bombboy.sln` in Visual Studio and run the project.

- Default HTTP URL: `http://localhost:5078`
- Default HTTPS URL: `https://localhost:7131`
- Supports **1 to 4 players** per session. Additional players on the same network (or extra browser tabs) can join using the same host URL.

### Run Performance Benchmarks
Run the built-in **Flyweight** and **Protection Proxy** benchmarks from the CLI:

```bash
dotnet run --project BombBoy/backend/Bombboy.csproj -- --benchmark
```

This executes:
1. `FlyweightBenchmark` — compares allocating unique `IExplosionStrategy` instances vs. sharing cached flyweights via `ExplosionStrategyFlyweightFactory`.
2. `ProxyBenchmark` — compares direct `GameManager` calls vs. `GameManagerProtectionProxy` with precondition enforcement and state-JSON caching.

---

## Gameplay & Controls

### Lobby & Match Flow
1. **Host Settings:** The first joined player is the **Host** and can configure total rounds (`1–10`) and round duration (`30`, `60`, `120`, `150`, or `180` seconds; default is `5` rounds and `180s`).
2. **Map Voting:** Players vote between **Normal** (`normal`) and **Ice** (`ice`) maps. Ties are broken randomly.
3. **Starting a Match:** The match auto-starts when at least 2 players are in the lobby and all players are Ready. The Host can also force-start once at least half (`>= 50%`) of players are Ready.
4. **Intermission & Rematch:** Between rounds, players can click **Vote Same Map** (`VoteSameMap`) to replay the exact cloned map layout instead of generating a new one.

### Controls

| Input | Action |
| :--- | :--- |
| `W` `A` `S` `D` or `Arrow Keys` | Move 1 tile (2 tiles per step with Speed bonus) |
| `Space` | Place bomb |
| `E` or `Shift + Space` | Use equipped weapon |
| `1` – `8` | Switch active bomb explosion strategy / composite |

### Player Condition States
- **Healthy:** Normal movement, bombing, and weapon usage.
- **Frozen (`🥶`):** Triggered by frost blasts/weapons; immobilizes the player temporarily (an explosive hit shatters ice if the player survives).
- **Drowning (`🫧`):** Triggered on `WaterTile`; player must step onto dry ground within 0.1 second or drown.
- **DeadGhost (`👻`):** Eliminated for the current round.

---

## Arena Elements

### Tiles
- **Indestructible Tile:** Border walls and fixed pillars that block movement and explosions.
- **Destructible Tile:** Breakable crates that block movement/rays and have a **20% chance** to drop a random weapon or power-up when destroyed.
- **Floor Tile:** Open walkable tile.
- **Water Tile:** Walkable hazard tile that triggers `DrowningState`.

### Weapons (Bridge + Template Method)
- **Normal Map (`BasicItemFactory`):**
  - `🔫` **Laser Gun (`1x`)** — 6-tile straight fire beam.
  - `🧨` **Throwable (`3x`)** — throws a fire bomb 2 tiles forward.
  - `🔪` **Knife (`3x`)** — close-range melee strike on the adjacent tile.
- **Ice Map (`FrozenItemFactory`):**
  - `🍧` **Frozen Laser Gun (`1x`)** — 3-tile frost laser beam.
  - `⚪` **Snowball Weapon (`3x`)** — throws a frost bomb 2 tiles forward.
  - `🍦` **Popsicle (`2x`)** — close-range frost strike on the adjacent tile.

### Power-ups (Decorator + Abstract Factory + Composite)
- **Stat Boost (`↔️` / `➕` on Normal, `↕️` / `✨` on Ice):** `+1 BombRange` or `+1 BombCount` (capped at 9).
- **Shield (`🛡` / `🧥` Frozen Coat on Ice):** Absorbs one fatal/frost hit (`ImmortalDecorator`).
- **Speed (`⚡`):** Moves an extra tile per step (`SpeedDecorator`).
- **Wall Pass (`👻`):** Allows walking through walls (`WallPassDecorator`).
- **Bomb Fusion (`🧬` / `💠` on Ice):** Fuses an additional explosion pattern into the player's `ExplosionComposite` tree.
- **Extra Life (`❤️`):** Grants `+1` life up to 3 (spawns on the Normal map).

### Bomb Explosion Patterns (`1`–`8`)
1. `1` — **Classic Cross** (`ClassicCrossExplosionStrategy`)
2. `2` — **Diagonal** (`DiagonalExplosionStrategy`)
3. `3` — **Area Box** (`AreaBoxExplosionStrategy`)
4. `4` — **Piercing Line** (`PiercingLineExplosionStrategy`)
5. `5` — **Flood Fill** (`FloodFillExplosionStrategy`)
6. `6` — **Hollow Ring** (`RingLeaf`)
7. `7` — **Starburst** (`ExplosionPresets.CreateStarburst`)
8. `8` — **Double Ring** (`ExplosionPresets.CreateDoubleRing`)

---

## In-Game Chat, Console & Cheats

The bottom/side console supports both **Chatroom Mediator** messaging and **Interpreter + Command** developer/cheat commands:

- **Chat & Telemetry (`ChatroomMediator`):**
  - Plain text — broadcast to all players.
  - `/@PlayerName <message>` — private whisper with audio cue.
  - `/status` — requests live stage, round, survivor count, and timer telemetry from `AnnouncerColleague`.
- **Console Commands (`ConsoleInterpreter`):**
  - `/help` — lists available syntax.
  - `/give <range|bombs|lives|shield|speed> <N>` — grants stats or buffs.
  - `/spawn <fusion|weapon|powerup|shield|bomb>` — spawns items or a live bomb on the arena.
  - Scope prefixes: `/@all`, `/@alive`, `/@enemies`, `/@me <command>`.
  - Undoable cheats: `/noclip`, `/infinitebombs`, `/godmode`, and `/undo <cheat>`.

---

## Implemented Design Patterns (20 GoF Patterns)

| Category | Pattern | Key Types in `BombBoy/backend/` |
| :--- | :--- | :--- |
| **Creational** | **Abstract Factory** | `IAbstractItemFactory`, `BasicItemFactory`, `FrozenItemFactory`; `MapTileFactory` |
| | **Builder** | `IMapBuilder`, `StandartSmallMapBuilder`, `WateryBigMapBuilder` |
| | **Prototype** | `IPrototype<T>`, `Map.DeepCopy()`, `BasicTile.Clone()` |
| **Structural** | **Adapter** | `ISoundEffectService`, `SoundEffectAdapter`, `ExternalAudioEngine` |
| | **Bridge** | `Weapon.Effect`, `IWeaponEffect`, `FireExplosiveEffect`, `FrostFreezeEffect` |
| | **Composite** | `IExplosionComponent`, `ExplosionComposite`, `StrategyLeaf`, `RingLeaf`, `ExplosionPresets` |
| | **Decorator** | `IPlayerComponent`, `BasicPlayerComponent`, `PlayerDecorator`, `ImmortalDecorator`, `SpeedDecorator`, `WallPassDecorator` |
| | **Flyweight** | `ExplosionStrategyFlyweightFactory` |
| | **Proxy** | `IGameManager`, `GameManagerProtectionProxy` |
| **Behavioral** | **Chain of Responsibility** | `IBlastHitHandler`, `BlastHitHandlerBase`, `AliveGuardHandler`, `FrostBlastHandler`, `SurvivalAndBuffClearHandler`, `PlayerDeathHandler` |
| | **Command** | `ICommand`, `CheatCode_PassWalls`, `CheatCode_InfiniteBombs`, `CheatCode_GodMode` |
| | **Interpreter** | `ConsoleInterpreter`, `ConsoleContext`, `ConsoleExpression`, `HelpExpression`, `GiveExpression`, `SpawnExpression`, `CheatExpression`, `ScopeExpression` |
| | **Iterator** | `IGameAggregate<T>`, `IGameIterator<T>`, `AlivePlayerIterator`, `ActiveMapItemIterator`, `FloorTileIterator` |
| | **Mediator** | `IArenaMediator`, `ArenaMediator`, `IArenaColleague`; `ChatMediator`, `ChatroomMediator`, `ChatColleague`, `PlayerColleague`, `AnnouncerColleague`, `SoundColleague` |
| | **Memento** | `IPlayerMemento`, `Player.PlayerMemento`, `PlayerBuffCaretaker` |
| | **Observer** | `IGameEventSubject`, `IGameEventObserver`, `Match`, `LeaderboardObserver`, `AudioObserver`, `GameEventLoggerObserver` |
| | **State** | `IPlayerState`, `HealthyState`, `FrozenState`, `DrowningState`, `DeadGhostState` |
| | **Strategy** | `IExplosionStrategy` and the 5 concrete explosion algorithms |
| | **Template Method** | `Weapon.Use(...)` (`SelectTargetTiles`, `ApplyWeaponPayload`, `CanUse`, `OnAfterUse`) |
| | **Visitor** | `IMatchVisitable`, `IMatchVisitor`, `JsonMatchRenderVisitor`, `ConsoleMapRenderVisitor`, `MatchStatisticsVisitor`, `IExplosionVisitor`, `ExplosionPowerRatingVisitor` |

---

## Project Structure

```text
bombboy/
├── .gitignore
├── README.md
└── BombBoy/
    ├── backend/
    │   ├── AppHub.cs                  # SignalR hub endpoints
    │   ├── Program.cs                 # App startup, DI wiring, --benchmark entrypoint
    │   ├── Bombboy.csproj / .sln
    │   ├── Benchmarks/                # Flyweight & Proxy benchmarks
    │   ├── Models/                    # Core domain (Match, Map, Player, Entities) & pattern folders
    │   └── Services/                  # GameManager, ProtectionProxy, Round, Lobby, Player, Cheat, GameState
    └── frontend/
        └── wwwroot/
            ├── index.html             # Single-page SignalR client UI
            └── soundeffects/          # MP3 audio assets
```
