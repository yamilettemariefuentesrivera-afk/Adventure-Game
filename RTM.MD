| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | VERIFIED | Program.ShowRoom(Player), HasLight, src/AdventureGame/Program.cs; LookCommand.cs; GoCommand.cs; LampTests; manual Archive output with carried and dropped Lamp | Visible rooms show description and contents; dark rooms are hidden |
| AGB-FR-003 | VERIFIED | GoCommand.cs; Player.TryMove (Door check), src/AdventureGame/Player.cs; Door.cs; PlayerTests, DarknessStateTests, CommandDispatchTests, DoorTests; manual blocked passage and round trip | A closed Door blocks movement until opened; failed moves keep CurrentRoom and ReturnDirection |
| AGB-FR-004 | VERIFIED | GoCommand.cs; Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests, DoorTests; manual GO NORTH, GO UP and blocked Iron Door | Missing exit, unsupported direction and closed Door all give a reason and keep the player in place |
| AGB-FR-005 | VERIFIED | Rooms.IsLit, Program.HasLight, Program.ShowRoom(Player), src/AdventureGame/Program.cs; DarknessStateTests, LampTests; manual dark entry, carried and dropped Lamp | Dark rooms hidden unless an active Lamp is carried or in the room; old ShowRoom(Room) regression superseded by Player-based display tests |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Player.ReturnDirection; central Grue check and safeLampReactivation in Program.cs; OpenCommand.DescribeInterruptedAttempt; GrueCommandTests; manual OPEN in darkness, safe syntax and retreat | OPEN in darkness verified; interrupted TAKE breakpoint check from Lesson 04 still pending |
| AGB-FR-007 | VERIFIED | Lamp.Toggle, Player.FindItem, UseCommand, src/AdventureGame/Lamp.cs; LampTests, GrueCommandTests; manual on/off, dropped Lamp and recovery | Lamp must be carried to toggle; an active Lamp lights its room carried or dropped |
| AGB-FR-008 | VERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Program.ShowRoom; ItemTests, LampTests; manual LOOK | Several items in one room, including the Lamp |
| AGB-FR-009 | VERIFIED | TakeCommand.cs; Player.TryTake, src/AdventureGame/Player.cs; TakeTests, LampTests; manual TAKE | Takes item from current room, including the same Lamp instance |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs; Player.Inventory, src/AdventureGame/Player.cs; Program.ShowInventory; TakeTests; manual INVENTORY | Carries multiple items |
| AGB-FR-011 | VERIFIED | DropCommand.cs; Player.TryDrop, src/AdventureGame/Player.cs; TakeTests, LampTests; manual DROP | Drops item into current room; Lamp keeps its IsOn state |
| AGB-FR-012 | PARTIAL | UseCommand.cs; Player.FindItem; LampTests; manual USE with Lamp and Old Coin | USE works for carried Lamp; Potion and Weapon use pending |
| AGB-FR-013 | PARTIAL | Lamp.Toggle; UseCommand.cs; LampTests; manual USE Old Coin | Lamp effect implemented; Potion and Weapon effects pending |
| AGB-FR-014 | PARTIAL | Door.IsLocked, Door.IsOpen, Door.TryOpen, src/AdventureGame/Door.cs; Program.cs (Iron Door); DoorTests; manual blocked passage | Locked Iron Door implemented; treasure chest not yet present |
| AGB-FR-015 | PARTIAL | Door.TryOpen (exact Key reference), OpenCommand.cs; DoorTests, GrueCommandTests; manual obtain Key and open | Key checked in inventory and kept after unlocking; treasure chest not yet present |
| AGB-FR-016 | PARTIAL | Door.TryOpen, OpenCommand.cs; DoorTests; manual repeated OPEN | Unlocked and already-open Door outcomes verified; other openable objects not yet built |
| AGB-FR-017 | NOT STARTED | | |
| AGB-FR-018 | NOT STARTED | | |
| AGB-FR-019 | NOT STARTED | | |
| AGB-FR-020 | NOT STARTED | | |
| AGB-FR-021 | NOT STARTED | | |
| AGB-FR-022 | NOT STARTED | | |
| AGB-FR-023 | NOT STARTED | | |
| AGB-FR-024 | PARTIAL | Grue defeat in src/AdventureGame/Program.cs; GrueCommandTests | Only Grue defeat implemented |
| AGB-FR-025 | VERIFIED | QUIT handling in src/AdventureGame/Program.cs; GrueCommandTests; manual QUIT | Voluntary exit, including in darkness |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs (one Iron Key, one Iron Door); Player.TryTake, Player.TryDrop; TakeTests, DoorTests | Single Key and single Door reference; cross-room duplicates are not prevented |
| AGB-RULE-002 | VERIFIED | TakeCommand.cs, DropCommand.cs; Player.TryTake, Player.TryDrop; TakeTests, LampTests | Moves the original item reference; Lamp identity and switch state preserved |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items, Door state; PlayerTests, RoomTests, TakeTests, DoorTests; manual round trip | Location, item changes and unlocked Door persist; Lever and Goblin persistence pending |
| AGB-RULE-004 | PARTIAL | OpenCommand.cs, UseCommand.cs; Door.TryOpen; DoorTests, LampTests; manual OPEN MICROPHONE and wrong target | Unsupported or missing targets fail normally; other capabilities pending |
| AGB-RULE-005 | PARTIAL | Lamp.Toggle; UseCommand.cs; LampTests | Only the Lamp responds to USE so far |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; ICommand.cs and command classes; manual play | Current eight commands including OPEN; INTERACT pending |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs, Player.cs and command classes; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards: FindCommand in Program.cs; HasValidArguments in command classes; InputTests, GrueCommandTests; manual grammar tests | Current commands only |
| AGB-NFR-004 | NOT STARTED | | |
| AGB-NFR-005 | PARTIAL | Source code and AdventureGame.slnx | Add build and run steps to README.md |
| AGB-NFR-006 | PARTIAL | ICommand.DescribeInterruptedAttempt and its implementations including UseCommand and OpenCommand; GrueCommandTests; manual unsafe USE and OPEN | Command-sensitive text; DROP scenario still pending confirmation |