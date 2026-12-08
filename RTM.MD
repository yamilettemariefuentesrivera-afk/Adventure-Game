# GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom, src/AdventureGame/Program.cs; manual dark Archive entry and LOOK in Gallery | Dark rooms are hidden; active light sources pending |
| AGB-FR-003 | PARTIAL | Player.TryMove, src/AdventureGame/Player.cs; PlayerTests, DarknessStateTests; manual retreat | Closed doors pending |
| AGB-FR-004 | PARTIAL | Player.TryMove; PlayerTests, DarknessStateTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-FR-005 | PARTIAL | Rooms.IsLit, src/AdventureGame/Room.cs; Program.ShowRoom; DarknessStateTests; manual dark entry | Visibility without a Lamp; active illumination pending |
| AGB-FR-006 | PARTIAL | Player.ReturnDirection; Grue check in Program.cs; GrueCommandTests; manual retreat and wrong-way GO | Lamp exceptions and light-loss cases pending |
| AGB-FR-007 | NOT STARTED | | |
| AGB-FR-008 | VERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Program.ShowRoom; ItemTests; manual LOOK | Several items in one room |
| AGB-FR-009 | VERIFIED | Player.TryTake, src/AdventureGame/Player.cs; TAKE branch in Program.cs; TakeTests; manual TAKE | Takes item from current room |
| AGB-FR-010 | VERIFIED | Player.Inventory, src/AdventureGame/Player.cs; Program.ShowInventory; TakeTests; manual INVENTORY | Carries multiple items |
| AGB-FR-011 | VERIFIED | Player.TryDrop, src/AdventureGame/Player.cs; DROP branch in Program.cs; TakeTests; manual DROP | Drops item into current room |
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
| AGB-FR-025 | VERIFIED | QUIT handling in src/AdventureGame/Program.cs; manual QUIT | Voluntary exit |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs; Player.TryTake, Player.TryDrop; TakeTests | Cross-room duplicates are not prevented |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, src/AdventureGame/Player.cs; TakeTests | Moves the original item reference |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items; PlayerTests, RoomTests, TakeTests | Location, connections and item changes persist |
| AGB-RULE-004 | NOT STARTED | | |
| AGB-RULE-005 | NOT STARTED | | |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; manual play | Movement and inventory commands |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs and Player.cs; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards in Program.cs; InputTests; manual grammar tests | Current commands only |
| AGB-NFR-004 | NOT STARTED | | |
| AGB-NFR-005 | PARTIAL | Source code and AdventureGame.slnx | Add build and run steps to README.MD |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | Program.DescribeGrueEncounter, src/AdventureGame/Program.cs; manual GO and INVENTORY | Command-sensitive text; DROP scenario pending confirmation |