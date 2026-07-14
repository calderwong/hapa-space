# BH9 Ship 01 Janus Bridge Actions

Status: accepted.

Build 28 of `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app` succeeded with 0 errors and 3 existing warnings.

Proof:
- Phone bridge: `http://127.0.0.1:5192/`
- Command proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/bh9_janus_bridge_actions_build28_command_results.json`
- Player log: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_janus_bridge_actions_build28.log`
- Final screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_janus_bridge_actions_build28_window.png`

Accepted route sequence:
- `select-ship`
- `reset-route`
- `open-map`
- `focus-panel`
- `exit-interior`
- `next-ship`
- `previous-ship`
- `enter-interior`

All 8 commands were posted to `/api/commands`, broadcast to 1 Unity websocket client, and acknowledged by Unity as accepted. The player log shows the matching file-poll copies were skipped by command id, preventing duplicate enter/exit behavior.

Bridge aliases now advertised by pairing:
- `select-ship`
- `next-ship`
- `previous-ship`
- `prev-ship`
- `focus-panel`
- `reset-route`
- `open-map`
- `route-map`
- `enter-interior`
- `exit-interior`

Residual:
- Janus panels are functional and visible, but panel typography can still be made more premium and readable in the later interior polish cards.
