# GDD Traceability Matrix

Lesson 01: Dungeon and Player

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom, src/AdventureGame/Program.cs; manual LOOK | Shows description and exits |
| AGB-FR-003 | PARTIAL | Player.TryMove, src/AdventureGame/Player.cs; PlayerTests | Closed doors pending |
| AGB-FR-004 | PARTIAL | Player.TryMove; PlayerTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom; PlayerTests, RoomTests | Location and connections persist |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; manual play | Introductory command set |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs and Player.cs; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards in Program.cs; InputTests; manual grammar tests | Current commands only |