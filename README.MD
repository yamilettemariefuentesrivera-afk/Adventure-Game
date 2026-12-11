# Adventure Game

Final project: a console adventure game built with C# and .NET.

This branch contains Lesson 05 (Lamp), applying object-oriented programming: inheritance, encapsulation, polymorphism, and testing.

==================================================

### Requirements

- .NET SDK 10 (or later)
- Git

==================================================

### Clone, build, and run

```bash
git clone https://github.com/yamilettemariefuentesrivera-afk/Adventure-Game.git
cd Adventure-Game
git switch lesson-05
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
| `USE <item name>` | Uses a carried item; `USE LAMP` turns the Lamp on or off |
| `INVENTORY` | Lists the items you are carrying |
| `QUIT` | Exits the game |

==================================================

### Rules

- You start in the Entrance.
- The dungeon has three rooms: Entrance, Gallery, and Archive.
- If there is no exit in that direction, you stay in the current room.
- Unknown commands and directions show a message and do not move you.
- Gallery contains the Old Coin, the Copper Ring, and the Lamp; Archive contains the Brass Token.
- You can carry several items. A dropped item stays in that room until you take it again.
- Archive is dark: without an active Lamp you cannot see its description or contents.
- You must carry the Lamp to use it. A switched-on Lamp lights the room it is in, even after you drop it.
- Only the Lamp has a use effect for now.
- In the dark, only going back the way you came, turning on a carried Lamp, or quitting is safe. Any other valid command lets the Grue defeat you.
- Unknown or incomplete commands are rejected without waking the Grue.

==================================================

### Example game

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
LOOK
TAKE BRASS TOKEN
INVENTORY
QUIT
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
git log --oneline lesson-05
```

| Lesson | Topic | Status |
|---|---|---|
| 01 | Dungeon and Player | Implemented and Verified |
| 02 | Items, Take, Drop, and Inventory | Implemented and Verified |
| 03 | State, Darkness, and the Grue | Implemented and Verified |
| 04 | Command Refactoring | Implemented and Verified |
| 05 | Lamp | Implemented and Verified |

==================================================

### Requirement traceability

`RTM.MD` links the GDD requirements covered through Lesson 05 to the code, tests, and evidence.

==================================================

### Tests

The tests are in `tests/AdventureGame.Tests` and cover rooms, room connections, player movement, items, item transfers, darkness, the Grue, command dispatch, the Lamp, and input handling. There are currently 48 tests, all passing.
