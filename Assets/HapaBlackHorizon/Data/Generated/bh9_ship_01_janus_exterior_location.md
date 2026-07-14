# BH9 Ship 01: Janus Gate Exterior

Status: accepted

Build 22 promotes Janus Gate as the flagship gateway/control location for the nine-ship BH9 demo. The built app launches from `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app`, loads the BH9 manifest with 9 nodes, and connects to the local phone bridge.

Proof:

- Build report: succeeded, 0 errors, 3 existing Unity API warnings.
- Runtime asset: `P_Spaceship_Infinity_Mark_1_FlyMode`.
- Janus accents: 3 promoted accents, including Stargate/HoloWindow plus the procedural gateway crown.
- Renderer budget: 128/3035 kept for the flagship exterior.
- Phone bridge: `bh9_janus_focus_build22_1782266017675` accepted and broadcast to 1 Unity client.
- Focus camera: snapped to `hapa-spaceship-desktop-hijack` at distance 22.0.
- Screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_janus_exterior_build22_focus.png`.

Acceptance notes:

- The Janus silhouette now reads as a gateway flagship instead of a generic ship.
- The desktop panel and phone bridge state are both visible and linked.
- The node detail panel opens on focus and shows Janus stats, rooms, source, and duties.
- The stale Telemetry Patrol label no longer floats over Janus when the old telemetry node is absent from the focused BH9 manifest.
- The dockyard floor remains a broad lower staging underlay, but it no longer hides the flagship label or the core exterior read.
