# BH9 Ship 02 Overwatch Exterior Location

Status: accepted.

Build 31 of `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app` succeeded with 0 errors and 3 existing warnings.

Proof:
- Final screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_overwatch_exterior_build31_window.png`
- Baseline screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_overwatch_exterior_baseline_build28.png`
- Command proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/bh9_overwatch_exterior_build31_command_results.json`
- Player log: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_overwatch_exterior_build31.log`
- Build log: `$HOME/Documents/Codex/2026-06-23/can-3/work/unity-bh9-standalone-build-31.log`

Exterior changes:
- Base ship remains `P_Spaceship_Aquila_Mark_1`.
- Added a larger radar crown.
- Added a holo board projector.
- Added `BH9_Overwatch_CommandArkBeacon`, a procedural exterior Kanban board with readable lane counts and `ACTIVE CARD 1`.
- Tuned `ShipFocusCamera` for Overwatch so selected focus pulls close enough to show the command-ark identity.

Phone bridge proof:
- `select-ship` accepted by Unity websocket.
- `FocusSelectedShip` accepted by Unity websocket.
- Both commands were broadcast to 1 Unity client through `http://127.0.0.1:5192/`.

Acceptance:
- The exterior now reads as a command/coordination ark instead of a generic fighter.
- The board telemetry motif appears from the exterior view as large lane counts plus an active-card marker.
- The selected desktop HUD and exterior beacon together highlight Overwatch board ownership.

Residual:
- The procedural board is readable and performant, but a later premium art pass could replace it with a richer mesh/shader asset.
