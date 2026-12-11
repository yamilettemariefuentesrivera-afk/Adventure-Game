# Adventure Game

Final project: a console adventure game built with C# and .NET.

This branch contains Lesson 01 (Dungeon and Player), applying object-oriented programming: classes, objects, references, encapsulation, and testing.

==================================================

### Requirements

- .NET SDK 10 (or later)
- Git

==================================================

### Clone, build, and run

```bash
git clone https://github.com/yamilettemariefuentesrivera-afk/Adventure-Game.git
cd Adventure-Game
git switch lesson-01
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
| `QUIT` | Exits the game |

==================================================

### Rules

- You start in the Entrance.
- The dungeon has three rooms: Entrance, Gallery, and Archive.
- If there is no exit in that direction, you stay in the current room.
- Unknown commands and directions show a message and do not move you.

==================================================

### Example game

```text
GO EAST
GO NORTH
LOOK
GO SOUTH
GO WEST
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

To see the commits for this lesson:

```bash
git log --oneline lesson-01
```

| Lesson | Topic | Status |
|---|---|---|
| 01 | Dungeon and Player | Implemented and Verified |

==================================================

### Requirement traceability

`RTM.MD` links the Lesson 01 GDD requirements to the code, tests, and evidence.

==================================================

### Tests

The tests are in `tests/AdventureGame.Tests` and cover rooms, room connections, player movement, and input handling. There are currently 21 tests, all passing.