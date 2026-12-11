# GDD Traceability Matrix

Lesson 05: Lamp

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | VERIFIED | Program.ShowRoom, src/AdventureGame/Program.cs; LookCommand, GoCommand; manual LOOK and dark Archive entry; Program.HasLight; LampTests (carried and dropped Lamp); manual lit Archive | Visible rooms show description, exits, and items |
| AGB-FR-003 | PARTIAL | GoCommand, src/AdventureGame/GoCommand.cs; Player.TryMove; PlayerTests, DarknessStateTests, CommandDispatchTests; manual retreat | Closed doors pending |
| AGB-FR-004 | PARTIAL | GoCommand; Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-FR-005 | VERIFIED | Rooms.IsLit, src/AdventureGame/Room.cs; Program.ShowRoom; DarknessStateTests; manual dark entry; direct ShowRoom(archive) check; Program.HasLight, Lamp (src/AdventureGame/Lamp.cs); LampTests; manual lit and dark Archive | Carried or dropped active Lamp lights its own room |
| AGB-FR-006 | VERIFIED | Player.ReturnDirection; central Grue check, src/AdventureGame/Program.cs; GrueCommandTests; manual retreat and Grue scenarios; breakpoint check of interrupted TAKE; safe Lamp reactivation check; manual unsafe USE, missing argument, and reactivation | Retreat and carried-Lamp reactivation are the safe exceptions |
| AGB-FR-007 | VERIFIED | Lamp.Toggle, src/AdventureGame/Lamp.cs; UseCommand, src/AdventureGame/UseCommand.cs; Player.FindItem; LampTests, GrueCommandTests; manual USE LAMP | Must be carried to toggle; stays lit when dropped |
| AGB-FR-008 | VERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Item, src/AdventureGame/Item.cs; ItemTests; manual LOOK; LampTests | Several items in one room |
| AGB-FR-009 | VERIFIED | TakeCommand, src/AdventureGame/TakeCommand.cs; Player.TryTake; TakeTests, CommandDispatchTests; manual TAKE; LampTests | Takes an item from the current room |
| AGB-FR-010 | VERIFIED | InventoryCommand, src/AdventureGame/InventoryCommand.cs; Player.Inventory; Program.ShowInventory; TakeTests; manual INVENTORY | Carries and lists multiple items |
| AGB-FR-011 | VERIFIED | DropCommand, src/AdventureGame/DropCommand.cs; Player.TryDrop; TakeTests; manual DROP; LampTests; manual drop and recover Lamp | Drops an item into the current room |
| AGB-FR-012 | PARTIAL | UseCommand, src/AdventureGame/UseCommand.cs; Player.FindItem; LampTests; manual USE LAMP and USE OLD COIN | Only the Lamp has a use effect so far |
| AGB-FR-013 | PARTIAL | UseCommand; Lamp.Toggle; LampTests; manual USE LAMP and USE OLD COIN | Potion and weapon effects pending |
| AGB-FR-024 | PARTIAL | Grue defeat in src/AdventureGame/Program.cs; GrueCommandTests | Only Grue defeat implemented |
| AGB-FR-025 | VERIFIED | QUIT handling, src/AdventureGame/Program.cs; GrueCommandTests; manual QUIT | Voluntary exit, safe in darkness |
| AGB-RULE-001 | VERIFIED | Initial placement in Program.cs; Player.TryTake, Player.TryDrop; TakeTests; LampTests (same Lamp reference); manual transfers | Unique initial placement is set by the dungeon designer |
| AGB-RULE-002 | VERIFIED | TakeCommand, DropCommand; Player.TryTake, Player.TryDrop; TakeTests, CommandDispatchTests; LampTests | Moves the original item reference |
| AGB-RULE-003 | VERIFIED | Player.CurrentRoom, Player.Inventory, Rooms.Items; PlayerTests, RoomTests, TakeTests, DarknessStateTests; LampTests (switch state kept through TAKE and DROP) | Location, item, and Lamp state changes persist |
| AGB-RULE-004 | PARTIAL | UseCommand unsupported-use message; GrueCommandTests; manual USE OLD COIN | Current items and commands only |
| AGB-RULE-005 | PARTIAL | Lamp : Item; UseCommand; LampTests; manual USE LAMP and USE OLD COIN | Potion and weapon behavior pending |
| AGB-NFR-001 | VERIFIED | Console loop, src/AdventureGame/Program.cs; ICommand and command classes; manual play | Seven commands in a text interface |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs, Player.cs, and command classes; manual tests; USE feedback | Current commands only |
| AGB-NFR-003 | PARTIAL | Program.FindCommand; ICommand.HasValidArguments; InputTests, GrueCommandTests; manual grammar tests; manual USE without an item name | Current commands only |
| AGB-NFR-005 | PARTIAL | AdventureGame.slnx, README.MD; dotnet build and dotnet test (48 passed) | Builds and runs from the README steps; final delivery pending |
| AGB-NFR-006 | PARTIAL | ICommand.DescribeInterruptedAttempt and its six implementations; GrueCommandTests; manual GO, TAKE, and INVENTORY | Current commands only |