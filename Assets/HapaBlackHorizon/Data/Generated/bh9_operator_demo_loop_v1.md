# BH9 Operator Demo Loop v1

Target runtime:

- Built app: `$HOME/Documents/Codex/2026-06-23/can-3/outputs/HapaBlackHorizon.app`
- Phone bridge: `http://127.0.0.1:5192/`
- Board: `http://127.0.0.1:5181/?project=hapa-black-horizon-mvp`

Truth rule: commands are visual/runtime only. The phone bridge does not grant repo, credential, prefab, scene, canon, dataset, or service mutation authority.

## Control Paths

| Mode | How to run |
| --- | --- |
| Real phone | Open the bridge URL on the phone over the local network, pair/session if needed, then use ship buttons, enter/exit, and motion/look controls. |
| Local browser phone | Open `http://127.0.0.1:5192/` locally and use the same UI without assuming a physical phone exists. |
| Desktop fallback | Use the built Unity app command panel buttons: ship list, focus/recenter, enter/exit, look left/center/right. API commands can rehearse the same route. |

## Timed Route

| Time | Beat | Operator line | Command/panel cue |
| --- | --- | --- | --- |
| 0:00-0:20 | Preflight | This is the BH9 fleet build: nine Hapa nodes as ships, phone linked locally, desktop fallback ready. | Select Janus Gate, Recenter. Confirm bridge health shows one Unity client. |
| 0:20-0:55 | Janus Gate | Janus is the spatial command surface. It makes the local Hapa stack navigable instead of invisible. | Focus Janus. Call out route-map and bridge-health panels. |
| 0:55-1:45 | Overwatch Ark | Overwatch is the board brain: active work, evidence, review gates, and the BH9 drain order. | Select Overwatch, enter interior, look left, look right, exit. |
| 1:45-2:35 | Media Beacon | Media Beacon shows the weakest truth label honestly: source-informed media generation, not a live-generation claim. | Select Media, enter interior, look left, look right, exit. |
| 2:35-3:20 | Lore Archive | Lore Archive is the source-truth layer: canon, inference, timeline, and source links stay visible. | Select Lore, enter interior, center on canon/source panels, exit. |
| 3:20-3:55 | Close/reset | The point is not that the story replaces proof. The point is that proof becomes easier to operate. | Select Janus Gate, Recenter. Ready for a second take. |

## Acceptance Coverage

- Ship hops: Janus Gate -> Overwatch Ark -> Media Beacon -> Lore Archive -> Janus Gate reset.
- Interiors: Overwatch Ark, Media Beacon, Lore Archive.
- Panel interactions: Janus route reset/bridge health, Overwatch look left/right, Media look left/right, Lore centered canon/source panels.
- Works with real phone, local browser phone view, or desktop-only fallback.
- Clean second take: `ExitInterior`, `SelectShip hapa-spaceship-desktop-hijack`, `Recenter hapa-spaceship-desktop-hijack`.

## Rehearsal Command Sequence

Use the JSON artifact for exact payloads:

`$HOME/hapa-space/Assets/HapaBlackHorizon/Data/Generated/bh9_operator_demo_loop_v1.json`

The important command types are:

- `SelectShip`
- `FocusSelectedShip`
- `EnterInterior`
- `SetInteriorCameraPose`
- `ExitInterior`
- `Recenter`
