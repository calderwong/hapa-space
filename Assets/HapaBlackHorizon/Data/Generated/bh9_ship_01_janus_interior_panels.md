# BH9 Ship 01: Janus Gate Interior Panels

Status: accepted

Build 27 gives Janus Gate a dedicated bridge wall instead of the generic wide row that clipped panels offscreen. The interior now presents four visible panels: phone bridge, route map, selected node, and command log.

Proof:

- Build report: succeeded, 0 errors, 3 existing Unity API warnings.
- Runtime: BH9 manifest loaded with 9 nodes.
- Janus interior: 4 rooms, 10 kit prefabs.
- Phone route: focus, enter, exit, refocus, and final enter all accepted through the local bridge.
- Duplicate guard: WebSocket command was accepted; duplicate file-poll events were ignored.
- Interior screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_janus_interior_build27_final.png`.
- Exit screenshot: `$HOME/Documents/Codex/2026-06-23/can-3/work/hapa_black_horizon_bh9_janus_swap_build27_exit.png`.

Acceptance notes:

- The bridge/cockpit focal point is the 2x2 panel wall.
- Panels show navigation map, phone bridge state, command log, and current selected node.
- Enter/exit swaps work from the bridge and return to a clean Janus exterior focus.
- A right-side wall/trim element is still visible near the route and command panel edge, but it does not cover the core text lanes.
