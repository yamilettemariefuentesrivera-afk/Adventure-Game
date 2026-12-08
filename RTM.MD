## Lesson 01 - GDD Traceability Matrix

| Requirement | Implementation / Artifact | Verification / Evidence | Status | Notes |
|---|---|---|---|---|
| AGB-FR-001 | Rooms constructor and Connect | xUnit RoomTests and RoomConnectionTests | VERIFIED | Three-room dungeon slice |
| AGB-FR-002 | ShowRoom(player.CurrentRoom) on move and LOOK | Entrance, Gallery, Archive descriptions; manual LOOK | PARTIAL | Visible-room slice |
| AGB-FR-003 | Player.TryMove, GO dispatch | xUnit PlayerTests round trip and manual commands | PARTIAL | Closed-door blocking not implemented yet |
| AGB-FR-004 | Missing-neighbor and invalid-direction handling | xUnit PlayerTests rejected moves; manual GO NORTH and GO UP | PARTIAL | Connected-room movement rejection |
| AGB-NFR-001 to 003 | Interactive console and input guards | xUnit InputTests; manual grammar and end-of-input scenarios | PARTIAL | Introductory command set, case-insensitive |
| AGB-RULE-003 | Persistent CurrentRoom reference | xUnit room identity and inspection tests; manual move and LOOK | PARTIAL | Persistent location state |