# GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom, src/AdventureGame/Program.cs; LookCommand.cs; GoCommand.cs; manual dark Archive entry and LOOK in Gallery | Dark rooms are hidden; active light sources pending |
| AGB-FR-003 | PARTIAL | GoCommand.cs; Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests, CommandDispatchTests; manual retreat | Closed doors pending |
| AGB-FR-004 | PARTIAL | GoCommand.cs; Player.TryMove; PlayerTests, DarknessStateTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-FR-005 | PARTIAL | Rooms.IsLit, src/AdventureGame/Room.cs; Program.ShowRoom; DarknessStateTests; manual dark entry | Visibility without a Lamp; active illumination pending; direct display helper regression pending |
| AGB-FR-006 | PARTIAL | Player.ReturnDirection; central Grue check in Program.cs; GrueCommandTests; manual retreat and wrong-way GO | Lamp exceptions and light-loss cases pending; interrupted TAKE state check pending |
| AGB-FR-007 | NOT STARTED | | |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Program.ShowRoom; ItemTests, CommandDispatchTests; manual LOOK | Several items in one room; re-verify after refactor |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | TakeCommand.cs; Player.TryTake, src/AdventureGame/Player.cs; TakeTests, CommandDispatchTests; manual TAKE | Takes item from current room; re-verify after refactor |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | InventoryCommand.cs; Player.Inventory, src/AdventureGame/Player.cs; Program.ShowInventory; TakeTests; manual INVENTORY | Carries multiple items; re-verify after refactor |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | DropCommand.cs; Player.TryDrop, src/AdventureGame/Player.cs; TakeTests; manual DROP | Drops item into current room; re-verify after refactor |
| AGB-FR-012 | NOT STARTED | | |
| AGB-FR-013 | NOT STARTED | | |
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
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | QUIT handling in src/AdventureGame/Program.cs; GrueCommandTests; manual QUIT | Voluntary exit; re-verify after refactor |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs; Player.TryTake, Player.TryDrop; TakeTests | Cross-room duplicates are not prevented |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | TakeCommand.cs, DropCommand.cs; Player.TryTake, Player.TryDrop; TakeTests, CommandDispatchTests | Moves the original item reference; re-verify after refactor |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items; PlayerTests, RoomTests, TakeTests | Location, connections and item changes persist |
| AGB-RULE-004 | NOT STARTED | | |
| AGB-RULE-005 | NOT STARTED | | |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; ICommand.cs and command classes; manual play | Movement and inventory commands; current six commands |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs, Player.cs and command classes; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards: FindCommand in Program.cs; HasValidArguments in command classes; InputTests, GrueCommandTests; manual grammar tests | Current commands only |
| AGB-NFR-004 | NOT STARTED | | |
| AGB-NFR-005 | PARTIAL | Source code and AdventureGame.slnx | Add build and run steps to README.md |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | ICommand.DescribeInterruptedAttempt and its five implementations; GrueCommandTests; manual GO and INVENTORY | Command-sensitive text; DROP scenario pending confirmation |