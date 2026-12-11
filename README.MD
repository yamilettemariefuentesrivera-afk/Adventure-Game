# Adventure Game

Final project: a console adventure game built with C# and .NET.

This project is complete through Lesson 10 (Treasure and Victory), applying object-oriented programming: interfaces, polymorphism, object references, encapsulation, and testing.

==================================================

### Requirements

- .NET SDK 10 (or later)
- Git

==================================================

### Clone, build, and run

```
git clone https://github.com/yamilettemariefuentesrivera-afk/Adventure-Game.git
cd Adventure-Game
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

- `dotnet build` compiles the solution.
- `dotnet test` runs the tests.
- `dotnet run --project src/AdventureGame` starts the game.

==================================================

### Deploy

```bash
dotnet publish src/AdventureGame -c Release -o publish
dotnet publish/AdventureGame.dll
```

==================================================

### How to play

Type one command per line, in uppercase or lowercase.

| Command | What it does |
|---|---|
| `GO <direction>` | Moves you through an available exit: NORTH, SOUTH, EAST, WEST |
| `LOOK` | Shows the current room |
| `TAKE <item name>` | Picks up an item from the current room |
| `DROP <item name>` | Leaves a carried item in the current room |
| `USE <item name> [ON <target>]` | Uses a carried item, for example `USE LAMP`, `USE POTION`, or `USE WEAPON ON GOBLIN` |
| `OPEN <object name>` | Opens a door or the Treasure Chest in the current room |
| `INTERACT <object name>` | Activates a mechanism in the current room, such as the Lever |
| `INVENTORY` | Lists the items you are carrying |
| `MAP` | Shows a map of the dungeon and where you are |
| `QUIT` | Exits the game |

==================================================

### Rules

- Goal: recover the Treasure. Taking it wins the game.
- You start in the Entrance.
- The dungeon has seven rooms: Entrance, Study, Gallery, Archive, Storage, Workshop, and Inner Hall.
- The Wooden Door blocks the way from Entrance west to Study. It is closed but not locked: `OPEN WOODEN DOOR` needs no key.
- If there is no exit in that direction, you stay in the current room.
- Unknown commands and directions show a message and do not move you.
- Gallery contains the Old Coin, the Copper Ring, and the Lamp; Archive contains the Brass Token and the Iron Key.
- The locked Iron Door blocks the way from Gallery east to Storage. Carry the Iron Key to open it; the key is not used up.
- An opened door stays open from both sides.
- Workshop cannot be reached at first. The Lever in Storage opens a passage north to it; the passage stays open.
- The Lever is part of the room and cannot be taken.
- A Goblin in Workshop guards the exit east to Inner Hall. The first attempt to pass leaves you Wounded; the second defeats you.
- The Goblin does not attack when you look, check your inventory, or leave through another exit.
- The game ends when you are defeated.
- Inner Hall holds the Chest Key and the locked Treasure Chest. Carry the Chest Key to open it; the key is not used up.
- Opening the chest releases the Treasure into the room. Use `TAKE TREASURE` to win.
- You can carry several items. A dropped item stays in that room until you take it again.
- Archive is dark: without an active Lamp you cannot see its description or contents.
- You must carry the Lamp to use it. A switched-on Lamp lights the room it is in, even after you drop it.
- The Potion, found in Workshop, heals a Wounded player and is then used up. A Healthy player keeps it.
- The Weapon, found in Storage, defeats the Goblin in your room and is not used up. The guarded exit then opens.
- Other items cannot be used.
- In the dark, only going back the way you came, turning on a carried Lamp, or quitting is safe. Any other valid command lets the Grue defeat you.
- Unknown or incomplete commands are rejected without waking the Grue.

==================================================

### Example game

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
TAKE CHEST KEY
OPEN TREASURE CHEST
TAKE TREASURE
```

==================================================

### Repository structure

- `src/AdventureGame`: game code.
- `tests/AdventureGame.Tests`: test project (xUnit).
- `RTM.MD`: GDD requirement traceability matrix, with evidence and status.
- `AdventureGame.slnx`: solution.

==================================================

### Lesson history

To see the commits up to this lesson:

```bash
git log --oneline
```

| Lesson | Topic | Status |
|---|---|---|
| 01 | Dungeon and Player | Implemented and Verified |
| 02 | Items, Take, Drop, and Inventory | Implemented and Verified |
| 03 | State, Darkness, and the Grue | Implemented and Verified |
| 04 | Command Refactoring | Implemented and Verified |
| 05 | Lamp | Implemented and Verified |
| 06 | Doors and Keys | Implemented and Verified |
| 07 | Levers and Passages | Implemented and Verified |
| 08 | The Goblin Encounter | Implemented and Verified |
| 09 | Specialized Item Use | Implemented and Verified |
| 10 | Treasure and Victory | Implemented and Verified |

==================================================

### Requirement traceability

`RTM.MD` links the GDD requirements covered through Lesson 10 to the code, tests, and evidence.

==================================================

### Tests

The tests are in `tests/AdventureGame.Tests` and cover rooms, room connections, player movement, items, item transfers, darkness, the Grue, command dispatch, the Lamp, doors and keys, the Lever, the Goblin, player health, item use, interactive objects, the Treasure Chest, victory, and input handling. There are currently 100 tests, all passing.
