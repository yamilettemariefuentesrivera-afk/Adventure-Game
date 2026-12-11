# Adventure Game

Final project: a console adventure game built with C# and .NET.

This branch contains Lesson 02 (Items, Take, Drop, and Inventory), applying object-oriented programming: object associations, encapsulated collections, and testing.

==================================================

### Requirements

- .NET SDK 10 (or later)
- Git

==================================================

### Clone, build, and run

```bash
git clone https://github.com/yamilettemariefuentesrivera-afk/Adventure-Game.git
cd Adventure-Game
git switch lesson-02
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
| `INVENTORY` | Lists the items you are carrying |
| `QUIT` | Exits the game |

==================================================

### Rules

- You start in the Entrance.
- The dungeon has three rooms: Entrance, Gallery, and Archive.
- If there is no exit in that direction, you stay in the current room.
- Unknown commands and directions show a message and do not move you.
- Gallery contains the Old Coin and the Copper Ring; Archive contains the Brass Token.
- You can carry several items. A dropped item stays in that room until you take it again.

==================================================

### Example game

```text
GO EAST
TAKE OLD COIN
GO NORTH
TAKE BRASS TOKEN
INVENTORY
DROP OLD COIN
LOOK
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
git log --oneline lesson-02
```

| Lesson | Topic | Status |
|---|---|---|
| 01 | Dungeon and Player | Implemented and Verified |
| 02 | Items, Take, Drop, and Inventory | Implemented and Verified |

==================================================

### Requirement traceability

`RTM.MD` links the GDD requirements covered through Lesson 02 to the code, tests, and evidence.

==================================================

### Tests

The tests are in `tests/AdventureGame.Tests` and cover rooms, room connections, player movement, items, item transfers, and input handling. There are currently 32 tests, all passing.