# GDD Traceability Matrix

Lesson 02: Items, Take, Drop, and Inventory

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom, src/AdventureGame/Program.cs; manual LOOK | Shows description, exits, and items; dark rooms pending |
| AGB-FR-003 | PARTIAL | Player.TryMove, src/AdventureGame/Player.cs; PlayerTests; manual GO | Closed doors pending |
| AGB-FR-004 | PARTIAL | Player.TryMove, src/AdventureGame/Player.cs; PlayerTests; manual GO UP | Door and other blocking pending |
| AGB-FR-008 | VERIFIED | Rooms.Items, Rooms.PlaceItem, src/AdventureGame/Room.cs; Item, src/AdventureGame/Item.cs; ItemTests; manual LOOK | Several items in one room |
| AGB-FR-009 | VERIFIED | Player.TryTake, src/AdventureGame/Player.cs; TAKE command in Program.cs; TakeTests; manual TAKE | Takes an item from the current room |
| AGB-FR-010 | VERIFIED | Player.Inventory, src/AdventureGame/Player.cs; Program.ShowInventory; TakeTests; manual INVENTORY | Carries and lists multiple items |
| AGB-FR-011 | VERIFIED | Player.TryDrop, src/AdventureGame/Player.cs; DROP command in Program.cs; TakeTests; manual DROP | Drops an item into the current room |
| AGB-RULE-001 | PARTIAL | Initial placement in Program.cs; Player.TryTake, Player.TryDrop; TakeTests | Cross-room duplicates are not prevented |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, src/AdventureGame/Player.cs; TakeTests | Moves the original item reference |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom, Player.Inventory, Rooms.Items; PlayerTests, RoomTests, TakeTests | Location, connections, and item changes persist |
| AGB-NFR-001 | VERIFIED | Console loop in src/AdventureGame/Program.cs; manual play | Movement and inventory commands |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs and Player.cs; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards in Program.cs; InputTests, TakeTests; manual grammar tests | Current commands only |