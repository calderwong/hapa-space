# BH9 Ship 03 Quest Exterior Location

Status: accepted.

Build 34 of `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app` succeeded with 0 errors and 3 existing warnings.

Proof:
- Final screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_quest_exterior_build34_window.png`
- Command proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/bh9_quest_exterior_build34_command_results.json`
- Player log: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_quest_exterior_build34.log`
- Build log: `$HOME/Documents/Codex/2026-06-23/can-3/work/unity-bh9-standalone-build-34.log`

Exterior changes:
- Base ship: `P_Spaceship_Constellation_Mark_1_FlyMode`.
- Added cargo pods and a procedural relay tender rig.
- Added ready/active/blocked task capsules.
- Added a dispatch mast and `QUEST RELAY / OPEN TASKS TENDER` beacon panel.
- Tuned Quest focus camera distance/height for a nearby support-craft view.

Phone bridge proof:
- `select-ship` accepted by Unity websocket.
- `FocusSelectedShip` accepted by Unity websocket.

Acceptance:
- The ship reads as a relay/tender carrying tasks between Hapa nodes.
- It has task-capsule and relay-boom silhouettes distinct from Overwatch.
- The selected formation view presents Quest Relay as a support craft, not another command center.

Residual:
- The hull could be scaled up in a later art pass, but the current selected view communicates the location role.
