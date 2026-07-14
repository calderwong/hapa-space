# BH9 Ship 05 Avatar Exterior Location

Accepted on 2026-06-24 with standalone build 47.

## What Changed

- Switched Avatar Foundry from the shared Isabella hull to `P_Spaceship_Falabella_FlyMode` so it has a distinct silhouette from MLX.
- Promoted existing avatar/foundry candidates: crane base/full/top, cryo pods 01/02/03, health pod, holo circle, and holo window.
- Added a rose/cyan/violet foundry rig with a portrait halo, avatar silhouette window, pod docks, crew role chips, crane bay rails, and an exterior identity panel.
- Increased Avatar target size to `8.1` and renderer trim budget to `108`.

## Candidate Inventory

Reviewed existing project assets before adding procedural fallback accents: Falabella/Isabella hulls, crane rig parts, cryo and health pods, tube glass, tube pods, holo window/circle/ring/target/screen props, reactor pieces, and avatar/identity manifest fields.

## Verification

- Unity standalone build 47 succeeded with `0` errors.
- Runtime kit library bound `91` prefabs.
- Player log: `Using kit exterior 'P_Spaceship_Falabella_FlyMode' for hapa-avatar-node; promoted accents: 11; renderers kept 108/346.`
- Phone bridge proof accepted `SelectShip`, `FocusSelectedShip`, and `PlayNodeDutyCard` for `hapa-avatar-node`.
- Visual proof screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_avatar_exterior_build47_window.png`.

The runtime path is visual/demo only and does not mutate repos, services, scenes, prefabs, assets, credentials, or authority state.
