# BH9 Performance Budget Contract

Generated: 2026-06-24T01:08:00Z

Target runtime: macOS standalone Unity app with local phone bridge traffic active.

## Current Baseline

| Measure | Value |
| --- | --- |
| Built app | `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app` |
| App bundle size | 2.0G |
| Largest asset blob | `sharedassets0.assets.resS` at 1.7G |
| Running RSS sample before frame cap | 3.1G |
| CPU sample before frame cap | 422.2 percent |
| CPU/RSS sample with v-sync guard | 308.4 percent / 3.0G; still too high on high-refresh display |
| CPU/RSS sample with light cap but stale serialized scene cap | 267.6-286.6 percent / 3.0G; still booted at 60 fps + v-sync, now forced in code |
| CPU/RSS sample after renderer budgets and route | `ps` 45.5-48.1 percent / ~2.8G RSS; `top` settled sample 25.9 percent |
| Route proof | 19/19 commands accepted, prefix `bh9_perf_renderertrim_route_1782264552993`, one Unity broadcast per command |
| Screenshot proof | `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_perf_renderertrim_unity_window_only.png` |
| Bridge health | `unityClients=1`, last accepted `bh9_perf_renderertrim_route_1782264552993_18` |
| Known runtime warnings | Five imported kit convex mesh partial-hull warnings |
| Known build warnings | Three existing obsolete `ShipFocusCamera` API warnings |

## Runtime Guard

`FleetBootstrap` now applies:

- `Application.targetFrameRate = 24`
- `QualitySettings.vSyncCount = 0`
- `QualitySettings.shadows = ShadowQuality.Disable`
- `QualitySettings.pixelLightCount = 2`
- `OnDemandRendering.renderFrameInterval = 1`
- `Application.runInBackground = true`

This keeps phone bridge traffic alive while preventing the standalone renderer from running uncapped or tracking the display's high-refresh v-sync rate.

## Budgets

| Area | Budget |
| --- | --- |
| Frame | Target 24 FPS; minimum capture 20 FPS; no visible command hitch above 150 ms. |
| Phone bridge | Local command accepted and reflected in Unity within 1 second. Duplicate command IDs skipped. |
| Memory | Current ceiling 3.5G RSS for BH9 focused demo with one active interior; stretch target 2.5G after asset triage. |
| Build size | Current ceiling 2.2G app bundle; stretch target 1.2G after asset-pack pruning. |
| Lights | Imported prefab lights disabled; no more than 3 active exterior realtime lights and 2 active interior readability lights. |
| Mesh/colliders | Decorative colliders disabled; duplicate deep background stations use procedural silhouettes; imported kit exteriors log kept/total renderer budgets; no new convex mesh warnings from promoted assets. |
| Overlays | Interior mode suppresses unrelated node cards and non-panel world text. |

## Degrade Rules

- If RSS exceeds 3.5G or sustained CPU stays above 180 percent after the frame cap, disable asteroid depth first, replace deep-space base modules with procedural silhouettes, then reduce duplicate station exteriors or non-selected ship accent props.
- If interior entry hitches above 150 ms, keep only first-room panels active until the active ship is selected and delay far-room props.
- If convex mesh warnings increase beyond the current five imported kit warnings, disable or replace decorative colliders before closing the asset card.
- If phone command reflection exceeds 1 second on localhost, prefer the WebSocket path, add diagnostics around file polling, and reduce bridge pump interval only after render/frame budget is stable.

## Verification Plan

1. Rebuild standalone after the frame-cap patch.
2. Launch the built app with the phone bridge connected.
3. Run the BH9 operator demo loop route.
4. Sample process RSS/CPU after the route returns to Janus Gate.
5. Record bridge health, player log, screenshot, and build report on the Kanban card.
