# BH9 Aholo Bridge Actions

Build 60 accepts Aholo Observatory bridge action parity for the standalone Unity app.

- Phone commands: `aholo-source`, `aholo-viewer`, `aholo-lod`, `aholo-publication`, `next-aholo-panel`, `previous-aholo-panel`, `clear-aholo-focus`, `return-aholo-room`.
- Desktop fallback controls: Source, Viewer, LOD, Publish, Next, Prev, Clear, Room.
- Defaults: `hapa-aholo-viewer`, `bh9-ship-06-aholo-interior-panels`, `node-control-aholo-command`.
- Command proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/bh9_aholo_bridge_actions_build60_command_results.jsonl`.
- Player proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_app_only_mute_build60.log`.
- Screenshot proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_aholo_bridge_actions_build60_window.png`.
- Audio proof: Unity logs app-only mute while macOS reports `output muted:false`.

Acceptance review: phone and desktop now share the same safe visual Aholo panel path; the built app accepted select, enter, source, viewer, LOD, publication, next, previous, clear, and room commands. The desktop control overlay is still too visually heavy over the interior, but the command path is verified and ready for the next visual polish card.
