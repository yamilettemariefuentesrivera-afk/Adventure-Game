| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | VERIFIED | Program.ShowRoom(Player), HasLight, src/AdventureGame/Program.cs; LookCommand.cs; GoCommand.cs; LampTests; manual Archive output with carried and dropped Lamp | Visible rooms show description and contents; dark rooms are hidden |
| AGB-FR-003 | PARTIAL | GoCommand.cs; Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests, CommandDispatchTests; manual retreat | Closed doors pending |
| AGB-FR-004 | PARTIAL | GoCommand.cs; Player.TryMove; PlayerTests, DarknessStateTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-FR-005 | VERIFIED | Rooms.IsLit, Program.HasLight, Program.ShowRoom(Player), src/AdventureGame/Program.cs; DarknessStateTests, LampTests; manual dark entry, carried and dropped Lamp | Dark rooms hidden unless an active Lamp is carried or in the room; old ShowRoom(Room) regression superseded by Player-based display tests |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Player.ReturnDirection; central Grue check and safeLampReactivation in Program.cs; GrueCommandTests; manual retreat, reactivation, unsafe USE and switch-off retreat | Lamp exceptions and light-loss cases pass; interrupted TAKE breakpoint check from Lesson 04 still pending |
| AGB-FR-007 | VERIFIED | Lamp.Toggle, Player.FindItem, UseCommand, src/AdventureGame/Lamp.cs; LampTests, GrueCommandTests; manual on/off, dropped Lamp and recovery | Lamp must be carried to toggle; an active Lamp lights its room carried or dropped |
| AGB-FR-008 | VERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Program.ShowRoom; ItemTests, LampTests; manual LOOK | Several items in one room, including the Lamp |
| AGB-FR-009 | VERIFIED | TakeCommand.cs; Player.TryTake, src/AdventureGame/Player.cs; TakeTests, LampTests; manual TAKE | Takes item from current room, including the same Lamp instance |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs; Player.Inventory, src/AdventureGame/Player.cs; Program.ShowInventory; TakeTests; manual INVENTORY | Carries multiple items |
| AGB-FR-011 | VERIFIED | DropCommand.cs; Player.TryDrop, src/AdventureGame/Player.cs; TakeTests, LampTests; manual DROP | Drops item into current room; Lamp keeps its IsOn state |
| AGB-FR-012 | PARTIAL | UseCommand.cs; Player.FindItem; LampTests; manual USE with Lamp and Old Coin | USE works for carried Lamp; Potion and Weapon use pending |
| AGB-FR-013 | PARTIAL | Lamp.Toggle; UseCommand.cs; LampTests; manual USE Old Coin | Lamp effect implemented; Potion and Weapon effects pending |
| AGB-FR-014 | NOT STARTED | | |
| AGB-FR-015 | NOT STARTED | | |
| AGB-FR-016 | NOT STARTED | | |
| AGB-FR-017 | NOT STARTED | | |
| AGB-FR-018 | NOT STARTED | | |
| AGB-FR-019 | NOT STARTED | | |
| AGB-FR-020 | NOT STARTED | | |
| AGB-FR-021 | NOT STARTED | | |
| AGB-FR-022 | NOT STARTED | | |
| AGB-FR-023 | NOT STARTED | | |
| AGB-FR-024 | PARTIAL | Grue defeat in src/AdventureGame/Program.cs; GrueCommandTests | Only Grue defeat implemented |
| AGB-FR-025 | VERIFIED | QUIT handling in src/AdventureGame/Program.cs; GrueCommandTests; manual QUIT | Voluntary exit, including in darkness |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs; Player.TryTake, Player.TryDrop; TakeTests | Cross-room duplicates are not prevented |
| AGB-RULE-002 | VERIFIED | TakeCommand.cs, DropCommand.cs; Player.TryTake, Player.TryDrop; TakeTests, LampTests | Moves the original item reference; Lamp identity and switch state preserved |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items; PlayerTests, RoomTests, TakeTests | Location, connections and item changes persist |
| AGB-RULE-004 | PARTIAL | UseCommand.cs; Player.FindItem; LampTests; manual unsupported USE | Ordinary items reject USE; other capabilities pending |
| AGB-RULE-005 | PARTIAL | Lamp.Toggle; UseCommand.cs; LampTests | Only the Lamp responds to USE so far |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; ICommand.cs and command classes; manual play | Current seven commands (OPEN and INTERACT pending) |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs, Player.cs and command classes; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards: FindCommand in Program.cs; HasValidArguments in command classes; InputTests, GrueCommandTests; manual grammar tests | Current commands only |
| AGB-NFR-004 | NOT STARTED | | |
| AGB-NFR-005 | PARTIAL | Source code and AdventureGame.slnx | Add build and run steps to README.md |
| AGB-NFR-006 | PARTIAL | ICommand.DescribeInterruptedAttempt and its implementations including UseCommand; GrueCommandTests; manual unsafe USE | Command-sensitive text; DROP scenario still pending confirmation |