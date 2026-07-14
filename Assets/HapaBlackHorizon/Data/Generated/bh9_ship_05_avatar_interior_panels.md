# BH9 Ship 05 Avatar Interior Panels

Accepted on 2026-06-24 with standalone build 50.

## What Changed

- Promoted existing textured scifi kit assets into the Avatar Foundry interior: tube glass, cryo pod variants, cryo base, health pod, holo ring/window/table, wall case, wall conduits, rectangular/circular screens, and desktop terminal.
- Routed Avatar interior floor, wall, and trim material sources through the kit's textured grid, wall computer, wall pipe, and screen prefabs.
- Added a compact central avatar display bay with a fallback silhouette, portrait ring, glass panel, deck runway, pod cradle, and rig glow.
- Scaled and widened the Avatar-only panel cards so the center display no longer cuts through the text.

## Verification

- Unity standalone build 50 succeeded with `0` errors and `3` existing obsolete-API warnings.
- Runtime log: `Using kit interior for hapa-avatar-node with 4 rooms and 11 kit prefabs.`
- Phone bridge proof accepted `SelectShip`, `FocusSelectedShip`, `EnterInterior`, and `focus-panel` for `hapa-avatar-node`.
- Last Unity bridge command: `bh9_avatar_interior_build50_center_panel`.
- Visual proof screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_avatar_interior_build50_window.png`.

The runtime path is visual/demo only and does not mutate repos, services, scenes, prefabs, assets, credentials, or authority state.
