# BH9 Current Build Regression Baseline

Generated: 2026-06-24T01:33:00Z

## Anchors

- Built app: `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app`
- Unity project: `$HOME/hapa-space`
- Phone bridge: `http://127.0.0.1:5192/`
- Board: `http://127.0.0.1:5181/?project=hapa-black-horizon-mvp`
- Build proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/unity-bh9-standalone-build-17.log`
- Player proof: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_player_perf_budget_renderertrim24.log`

## Proven

- Standalone app launches outside the Unity Editor and connects to the local bridge as one Unity WebSocket client.
- `/api/nodes` exposes the nine BH9 nodes.
- Scripted bridge route accepted 19/19 commands with one Unity broadcast each: `bh9_perf_renderertrim_route_1782264552993`.
- Baseline Overwatch interior capture accepted 3/3 commands: `bh9_baseline_overwatch_interior_1782264746347`.
- Desktop fallback exists for no-phone use: ship selection/focus/recenter and interior exit/center/look controls are visible.
- Renderer trimming keeps the post-route process under budget: `ps` 45.5-48.1 percent CPU, about 2.8G RSS; settled `top` sample 25.9 percent CPU.

## Screenshots

- Exterior/no-phone fallback: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_perf_renderertrim_unity_window_only.png`
- Overwatch interior: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_baseline_overwatch_interior.png`

## Known Debt

- Exterior reset view works but does not yet read as a strong nine-location showroom.
- Desktop fallback UI is functional but visually prototype-grade: grey buttons, heavy scrollbars, and large overlay panels.
- Overwatch interior works but side panels are cropped, contrast is low, labels are small, and the room still reads as blockout.
- App bundle remains about 2.0G; asset-pack pruning/addressables remains future work.
- Startup still reports five imported convex mesh partial-hull warnings.

## Decision

Proceed to acceptance gates and per-ship slices. Current bridge/performance is usable; current exterior framing and interior panel presentation are not final.
