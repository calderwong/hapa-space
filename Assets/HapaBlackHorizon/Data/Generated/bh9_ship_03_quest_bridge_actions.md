# BH9 Ship 03 Quest Bridge Actions

Status: accepted for card `bh9-ship-03-quest-bridge-actions`.

Quest Relay now has phone and desktop parity for its read-only task bay controls:

- `ready-tasks`
- `blocked-tasks`
- `next-task`
- `previous-task`
- `clear-task-focus`
- `return-task-bay`

The controls target `hapa-open-tasks-node` and use `node-control-open-tasks-command`. They do not mutate real tasks. When no live Quest Keeper task API/list is available, `next-task` falls back to a cached in-progress/offline focus and logs that the action is visual-only.

Interior asset pass:

- Procedural room shell materials now sample from real kit prefabs instead of flat colors.
- The material sampler prefers textured non-emissive kit materials, forces shell materials opaque, and dims them enough to keep the panels readable.
- Quest interior side walls now include non-blocking kit console/screen props.
- The floor, ceiling, and walls now carry the sci-fi kit texture language while preserving the task-bay panel sightline.

Proof:

- Standalone build 41 succeeded with 0 errors and 3 warnings.
- Command proof accepted 6 of 6 bridge commands.
- Player log records the cached Quest fallback and confirms no task mutation.
- Screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_quest_bridge_assets_build41_window.png`
- Command proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/bh9_quest_bridge_assets_build41_command_results.json`
- Build log: `$HOME/Documents/Codex/2026-06-23/can-3/work/unity-bh9-standalone-build-41.log`
- Player log: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_quest_bridge_assets_build41.log`
