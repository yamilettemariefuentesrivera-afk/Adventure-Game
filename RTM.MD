| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; Workshop and Lever.TryActivate (reciprocal Connect), src/AdventureGame/Program.cs, Lever.cs; RoomTests, RoomConnectionTests, LeverTests; manual Storage-Workshop round trip | Rooms interconnected, including the Workshop passage created at run time by the Lever |
| AGB-FR-002 | VERIFIED | Program.ShowRoom(Player), HasLight, src/AdventureGame/Program.cs; LookCommand.cs; GoCommand.cs; LampTests; LeverTests (Mechanism line); manual Archive output with carried and dropped Lamp; manual Storage LOOK | Visible rooms show description, contents and Lever status; dark rooms are hidden |
| AGB-FR-003 | VERIFIED | GoCommand.cs; Player.TryMove (Door check), src/AdventureGame/Player.cs; Door.cs; PlayerTests, DarknessStateTests, CommandDispatchTests, DoorTests, LeverTests; manual blocked passage, round trip and Workshop traversal | A closed Door blocks movement until opened; the new Lever passage works in both directions; failed moves keep CurrentRoom and ReturnDirection |
| AGB-FR-004 | VERIFIED | GoCommand.cs; Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests, DoorTests, LeverTests; manual GO NORTH, GO UP, blocked Iron Door and Storage NORTH before activation | Missing exit, unsupported direction and closed Door all give a reason and keep the player in place |
| AGB-FR-005 | VERIFIED | Rooms.IsLit, Program.HasLight, Program.ShowRoom(Player), src/AdventureGame/Program.cs; DarknessStateTests, LampTests, LeverTests; manual dark entry, carried and dropped Lamp | Dark rooms hidden unless an active Lamp is carried or in the room; the Lever display appears only through the visible-room guard |
| AGB-FR-006 | VERIFIED | Player.ReturnDirection; central Grue check and safeLampReactivation in Program.cs; OpenCommand and InteractCommand DescribeInterruptedAttempt; GrueCommandTests; manual OPEN and INTERACT in darkness, safe syntax and retreat | Well-formed unsafe commands in darkness are interrupted before lookup; malformed ones are rejected safely; interrupted TAKE breakpoint check from Lesson 04 completed |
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
| AGB-FR-017 | VERIFIED | Lever.cs, Rooms.PlaceLever, Rooms.FindLever, InteractCommand.cs, src/AdventureGame; Program.cs (Lever in Storage); LeverTests, GrueCommandTests; manual activation, repetition, unsupported target, noncollectible Lever | INTERACT LEVER enables the Storage-Workshop passage once; repeating gives already-opened feedback and changes nothing; the Lever is not an Item |
| AGB-FR-018 | NOT STARTED | | |
| AGB-FR-019 | NOT STARTED | | |
| AGB-FR-020 | NOT STARTED | | |
| AGB-FR-021 | NOT STARTED | | |
| AGB-FR-022 | NOT STARTED | | |
| AGB-FR-023 | NOT STARTED | | |
| AGB-FR-024 | PARTIAL | Grue defeat in src/AdventureGame/Program.cs; GrueCommandTests | Only Grue defeat implemented |
| AGB-FR-025 | VERIFIED | QUIT handling in src/AdventureGame/Program.cs; GrueCommandTests; manual QUIT | Voluntary exit, including in darkness |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs (one Iron Key, one Iron Door, one Lever in Storage); Rooms.PlaceLever; Player.TryTake, Player.TryDrop; TakeTests, DoorTests, LeverTests | Single Key, Door and Lever reference; cross-room duplicates are not prevented |
| AGB-RULE-002 | VERIFIED | TakeCommand.cs, DropCommand.cs; Player.TryTake, Player.TryDrop; TakeTests, LampTests | Moves the original item reference; Lamp identity and switch state preserved |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items, Door state, Lever.IsActivated and Room links; PlayerTests, RoomTests, TakeTests, DoorTests, LeverTests; manual round trip and repeated INTERACT | Location, item changes, unlocked Door and the Lever passage persist; Goblin persistence pending |
| AGB-RULE-004 | PARTIAL | OpenCommand.cs, UseCommand.cs, InteractCommand.cs; Door.TryOpen; DoorTests, LampTests, LeverTests; manual OPEN MICROPHONE, INTERACT IRON DOOR and INTERACT MICROPHONE | Unsupported or missing targets fail normally; other capabilities pending |
| AGB-RULE-005 | PARTIAL | Lamp.Toggle; UseCommand.cs; LampTests | Only the Lamp responds to USE so far |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; ICommand.cs and command classes; manual play | Current nine commands including OPEN and INTERACT; later lessons add more |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs, Player.cs, Lever.cs and command classes; manual tests | Current commands only, including INTERACT |
| AGB-NFR-003 | PARTIAL | Input guards: FindCommand in Program.cs; HasValidArguments in command classes; InputTests, GrueCommandTests, LeverTests; manual grammar tests | Current commands only, including INTERACT |
| AGB-NFR-004 | NOT STARTED | | |
| AGB-NFR-005 | PARTIAL | Source code and AdventureGame.slnx | Add build and run steps to README.md |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt and its implementations including UseCommand, OpenCommand and InteractCommand; GrueCommandTests; manual unsafe USE, OPEN and INTERACT | Command-sensitive text; DROP Grue scenario confirmed |