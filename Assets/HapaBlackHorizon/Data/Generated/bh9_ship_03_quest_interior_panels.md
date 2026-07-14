# BH9 Ship 03 Quest Interior Panels

Status: accepted for card `bh9-ship-03-quest-interior-panels`.

The Quest Relay interior now has a purpose-built task bay instead of the generic bridge card layout. The first room renders four readable panels: Ready Tasks, Blocker Rack, Handoff, and Task Logistics. The panels are larger, pulled closer to the interior camera, and use shorter copy so the room reads as a task logistics bay instead of a crowded text wall.

Build proof:

- Standalone build 37 succeeded with 0 errors and 3 warnings.
- Build report: `/tmp/hapa_black_horizon_standalone_build_report.json`
- Build log: `$HOME/Documents/Codex/2026-06-23/can-3/work/unity-bh9-standalone-build-37.log`
- Player log: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_quest_interior_build37.log`
- Screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_quest_interior_build37_window.png`

Phone bridge proof:

- Target: `hapa-open-tasks-node`
- Commands: `select-ship`, `enter-interior`, `focus-panel`
- Accepted: 3 of 3
- Proof JSON: `$HOME/Documents/Codex/2026-06-23/can-3/work/bh9_quest_interior_build37_command_results.json`

Review notes:

- The generic first-room prop is skipped for Quest, Janus, and Overwatch showcase rooms so it does not block the custom panel banks.
- Showcase room utility columns now sit against the wall edge instead of crowding panel edges.
- Quest FOV is narrowed to 50 degrees for the built player so panel hierarchy is easier to read.
- Remaining global polish: richer material treatment and final art-direction pass across all interiors once the nine-location route is complete.
