# GDD Traceability Matrix

Lesson 04: Command Refactoring

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom, src/AdventureGame/Program.cs; LookCommand, GoCommand; manual LOOK and dark Archive entry | Dark rooms are hidden; active light sources pending |
| AGB-FR-003 | PARTIAL | GoCommand, src/AdventureGame/GoCommand.cs; Player.TryMove; PlayerTests, DarknessStateTests, CommandDispatchTests; manual retreat | Closed doors pending |
| AGB-FR-004 | PARTIAL | GoCommand; Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-FR-005 | PARTIAL | Rooms.IsLit, src/AdventureGame/Room.cs; Program.ShowRoom; DarknessStateTests; manual dark entry; direct ShowRoom(archive) check | Hidden without light; Lamp pending |
| AGB-FR-006 | PARTIAL | Player.ReturnDirection; central Grue check, src/AdventureGame/Program.cs; GrueCommandTests; manual retreat and Grue scenarios; breakpoint check of interrupted TAKE | Lamp exceptions and light-loss cases pending |
| AGB-FR-008 | VERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Item, src/AdventureGame/Item.cs; ItemTests; manual LOOK | Several items in one room |
| AGB-FR-009 | VERIFIED | TakeCommand, src/AdventureGame/TakeCommand.cs; Player.TryTake; TakeTests, CommandDispatchTests; manual TAKE | Takes an item from the current room |
| AGB-FR-010 | VERIFIED | InventoryCommand, src/AdventureGame/InventoryCommand.cs; Player.Inventory; Program.ShowInventory; TakeTests; manual INVENTORY | Carries and lists multiple items |
| AGB-FR-011 | VERIFIED | DropCommand, src/AdventureGame/DropCommand.cs; Player.TryDrop; TakeTests; manual DROP | Drops an item into the current room |
| AGB-FR-024 | PARTIAL | Grue defeat in src/AdventureGame/Program.cs; GrueCommandTests | Only Grue defeat implemented |
| AGB-FR-025 | VERIFIED | QUIT handling, src/AdventureGame/Program.cs; GrueCommandTests; manual QUIT | Voluntary exit, safe in darkness |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs; Player.TryTake, Player.TryDrop; TakeTests | Cross-room duplicates are not prevented |
| AGB-RULE-002 | VERIFIED | TakeCommand, DropCommand; Player.TryTake, Player.TryDrop; TakeTests, CommandDispatchTests | Moves the original item reference |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items; PlayerTests, RoomTests, TakeTests, DarknessStateTests | Location, connections, and item changes persist |
| AGB-NFR-001 | VERIFIED | Console loop, src/AdventureGame/Program.cs; ICommand and command classes; manual play | Six commands in a text interface |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs, Player.cs, and command classes; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Program.FindCommand; ICommand.HasValidArguments; InputTests, GrueCommandTests; manual grammar tests | Current commands only |
| AGB-NFR-005 | VERIFIED | AdventureGame.slnx, README.MD; dotnet build and dotnet test (39 passed) | Builds and runs from the README steps |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt and its five implementations; GrueCommandTests; manual GO, TAKE, and INVENTORY | Command-sensitive narrative |