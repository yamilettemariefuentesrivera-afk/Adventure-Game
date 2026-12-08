# GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Rooms.Connect, src/AdventureGame/Room.cs; RoomTests, RoomConnectionTests | Three interconnected rooms |
| AGB-FR-002 | PARTIAL | Program.ShowRoom, src/AdventureGame/Program.cs; manual LOOK | Shows description and exits |
| AGB-FR-003 | PARTIAL | Player.TryMove, src/AdventureGame/Player.cs; PlayerTests | Closed doors pending |
| AGB-FR-004 | PARTIAL | Player.TryMove; PlayerTests; manual GO NORTH and GO UP | Door and other blocking pending |
| AGB-FR-005 | NOT STARTED | | |
| AGB-FR-006 | NOT STARTED | | |
| AGB-FR-007 | NOT STARTED | | |
| AGB-FR-008 | NOT STARTED | | |
| AGB-FR-009 | NOT STARTED | | |
| AGB-FR-010 | NOT STARTED | | |
| AGB-FR-011 | NOT STARTED | | |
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
| AGB-FR-024 | NOT STARTED | | |
| AGB-FR-025 | VERIFIED | QUIT handling in src/AdventureGame/Program.cs; manual QUIT | Voluntary exit |
| AGB-RULE-001 | NOT STARTED | | |
| AGB-RULE-002 | NOT STARTED | | |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom; PlayerTests, RoomTests | Location and connections persist |
| AGB-RULE-004 | NOT STARTED | | |
| AGB-RULE-005 | NOT STARTED | | |
| AGB-NFR-001 | PARTIAL | Console loop in src/AdventureGame/Program.cs; manual play | Introductory command set |
| AGB-NFR-002 | PARTIAL | Feedback messages in Program.cs and Player.cs; manual tests | Current commands only |
| AGB-NFR-003 | PARTIAL | Input guards in Program.cs; InputTests; manual grammar tests | Current commands only |
| AGB-NFR-004 | NOT STARTED | | |
| AGB-NFR-005 | PARTIAL | Source code and AdventureGame.slnx | Add build and run steps to README.MD |
| AGB-NFR-006 | NOT STARTED | | |