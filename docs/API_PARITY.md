# Hapa Space API Parity Map

Status: `verified`
Owner: Overwatch
Node: `hapa-space`
Last reviewed: `2026-06-02`

This map names the current Black Horizon Operator Alpha control surfaces without pretending every useful surface is a live service API. Unity is the direct runtime. The Overwatch board and phone deck bridge are companion loopback APIs. Generated JSON files are file contracts consumed by Unity. Janus, Anvil, and Lance remain authority-gated future endpoints unless a separate promotion artifact proves otherwise.

## Lanes

| Lane | What it is | Current authority | Source |
| --- | --- | --- | --- |
| Direct Unity runtime | In-scene command router, input bridges, ship selection, focus, interior, duty-card, and HUD state changes. | Runtime-only; no repository, credential, prefab, scene, canon, or service mutation by command alone. | `Assets/HapaBlackHorizon/Scripts/Input/HapaInputRouter.cs`; `HapaPhoneDeckBridge.cs`; `HapaWebSocketCommandBridge.cs` |
| Overwatch board API | Append-only project coordination, review decisions, events, smoke state, control-plane projection, and agent crew ops projection. | Loopback companion API; POST routes append board evidence only. | `hapa-overwatch-kanban/server.mjs`; `hapa-overwatch-kanban/src/overwatch-core.mjs` |
| Phone deck bridge API | Pairing, QR, node list, match proposal, Overwatch filter, authority-envelope, phone interior camera pose, local command, and WebSocket command relay. | Local session bridge; safe commands and request envelopes only. | `hapa-phone-deck-bridge/server.mjs`; phone bridge status files under `/tmp` |
| Generated-data contracts | Unity-facing JSON and schema copies that prove fleet, cards, telemetry, release, authority, and standards state. | Generated data is truth-labeled; proposal data is not promoted by file copy alone. | `hapa-fleet-compiler/*.json`; `Assets/HapaBlackHorizon/Data/Generated`; `Assets/HapaBlackHorizon/Data/Schemas` |
| Future Janus/Anvil/Lance endpoints | World-state writes, dataset promotion, canon promotion, and asset promotion workbenches. | Requires explicit authority artifact, rollback evidence, secret redaction, and verification before any live or persistent write. | `phase3b_janus_anvil_lance_live_readiness_gates.json`; `phase4_janus_anvil_lance_authority_request_pack.json`; Phase 4B promotion proofs |

## Capability Map

| Capability | Direct Unity runtime | Overwatch board API | Phone bridge API | Generated-data contract | Future Janus/Anvil/Lance | Status |
| --- | --- | --- | --- | --- | --- | --- |
| Project health and readiness | Unity launch/check helper reports scene and package state. | `GET /health`; `GET /v1/projects/:project/smoke` | `GET /health` | `phase5_one_command_operator_launch.json`; `operator_telemetry_dashboard_v1.json` | Not required. | `verified` |
| Board state and review evidence | Unity reads generated telemetry and board-derived sidecars. | `GET /v1/projects/:project/state`; `GET /v1/projects/:project/events`; `POST /v1/projects/:project/events`; `POST /v1/projects/:project/review-decisions` | Phone commands can append authority evidence through the bridge. | `operator_telemetry_dashboard_v1.json`; board event log | Janus may later mirror durable world-state events. | `verified` |
| Control plane | Unity consumes the generated control-plane sidecar. | `GET /v1/projects/:project/control-plane` | Phone can trigger safe filters or selected-node actions. | `phase5_live_telemetry_control_plane_alpha.json` | Future live service checks stay authority-gated. | `verified` |
| Agent crew operations | Unity consumes generated crew console data. | `GET /v1/projects/:project/agent-crew-ops` | Phone can send selected-node duty commands. | `phase5_agent_crew_ops_console_alpha.json`; `crew_duty_replay.json` | Future crew duties can become Janus events after authority review. | `verified` |
| Phone pairing and QR | Unity receives commands through file or WebSocket bridge components. | Board stores evidence only. | `GET /pairing`; `GET /pairing-qr.svg` | Phone and Unity bridge status files | Not required. | `verified` |
| Ship selection, focus, recenter, interior, and phone camera | `SelectShip`; `CycleShip`; `FocusSelectedShip`; `Recenter`; `ToggleInterior`; `EnterInterior`; `SetInteriorCameraPose`; `ExitInterior`; `Cancel` | Board can record checkpoints and issues. | `POST /api/commands`; WebSocket `/ws`; WebSocket `/ws/unity` | Scene hardening, generated data hub reports, and Phase 8 phone camera report | Not required. | `verified` |
| Duty-card and node action loop | `PlaySafeDutyCard`; `PlayNodeDutyCard`; `RequestAuthorizedAction` | Board receives task comments, checkpoints, and authority evidence. | `POST /api/commands`; `GET /api/authority-envelope`; `GET /api/last-command` | `phase4_end_to_end_node_duty_loop.json`; authority request sidecars | Janus/Anvil/Lance writes require separate promotion proof. | `verified` |
| Overwatch filters | `CycleOverwatchFilter`; `ApplyOverwatchFilter`; `ClearOverwatchFilter` | Board state is the source projection. | `GET /api/overwatch-filters`; command relay routes | `operator_telemetry_dashboard_v1.json` | Not required. | `verified` |
| Node workboard navigation | Planned read-only Unity commands, pending runtime implementation. | Source board state comes from append-only events and `/v1/projects/:project/state`. | Browser/phone bridge supports `FocusWorkboard`, `CycleWorkboardLane`, `CycleWorkboardCard`, and `SelectWorkboardCard` for web-demo workboard focus. | `phase9_node_workboard_interiors.json` mirrored into Unity generated data | Task mutation remains future Review Gate work. | `partial` |
| Fleet and generated data inventory | Unity loaders consume generated files. | Board references generated proof links. | `GET /api/nodes`; `GET /api/match-proposals` | `unity_generated_data_hub.json`; fleet, card, room, match, telemetry, standards, and authority proofs | Future durable fleet sync remains authority-gated. | `verified` |
| Physical phone 6DOF and interior camera | Unity has bridge scaffolding and can receive command state; browser demo now consumes phone camera pose. | Board holds physical-device proof tasks. | Motion smoke and browser `SetInteriorCameraPose` proof exist; full phone evidence still requires human/device proof. | `phase3b_cross_device_replay_capture_protocol.json`; Phase 8 phone camera report | Not required. | `partial` |
| Content capture, release, rollback, and promotion | Unity can display proposal data and operator docs. | Board tracks release-candidate and review work. | Phone can request preview envelopes only. | release, capture, rollback, and promotion proofs | Live/persistent promotions require explicit authority and rollback verification. | `partial` |

## Endpoint Inventory

### Overwatch Board API

| Method | Route | Purpose | Mutation |
| --- | --- | --- | --- |
| `GET` | `/health` | Board service health. | none |
| `GET` | `/capabilities` | Advertised event and coordination capabilities. | none |
| `GET` | `/v1/projects` | Project list. | none |
| `GET` | `/v1/projects/:project/state` | Derived board state. | none |
| `GET` | `/v1/projects/:project/control-plane` | Generated telemetry control plane. | none |
| `GET` | `/v1/projects/:project/agent-crew-ops` | Generated agent crew ops console. | none |
| `GET` | `/v1/projects/:project/events` | Append-only events. | none |
| `POST` | `/v1/projects/:project/events` | Append a project event. | append-only board event |
| `POST` | `/v1/projects/:project/review-decisions` | Apply a review decision to a review card. | append-only board events |
| `GET` | `/v1/projects/:project/smoke` | Board smoke report. | none |

### Phone Deck Bridge API

| Method | Route | Purpose | Mutation |
| --- | --- | --- | --- |
| `GET` | `/health` | Bridge health, command-file, and WebSocket status. | none |
| `GET` | `/pairing` | Local pairing payload and command shape. | none |
| `GET` | `/pairing-qr.svg` | QR code SVG for phone pairing. | none |
| `GET` | `/api/nodes` | Fleet nodes for the phone deck. | none |
| `GET` | `/api/overwatch-filters` | Board filter options. | none |
| `GET` | `/api/match-proposals` | Match proposal sidecar. | none |
| `GET` | `/api/authority-envelope` | Authority request envelope templates. | none |
| `GET` | `/api/last-command` | Last command, Unity ack, and WebSocket bridge state. | none |
| `POST` | `/api/commands` | Persist a normalized command for Unity and append authority evidence. | local command file plus append-only board evidence |
| `WebSocket` | `/ws` | Browser or phone command relay. | local command file plus append-only board evidence |
| `WebSocket` | `/ws/unity` | Unity bridge command receive and ack lane. | local ack/status files |

Phase 7 parity smoke: `npm run smoke:phase7-parity --prefix hapa-phone-deck-bridge` verifies simulator/local controller coverage for overview fallback, focus, interior, recenter, and card action, plus browser companion route reachability. It does not claim physical-phone acceptance.

Phone web-demo bridge smoke: `npm run smoke:web-demo-bridge --prefix hapa-phone-deck-bridge` verifies a live `web-demo` WebSocket target can receive a phone bridge command, apply it, and acknowledge it through `/api/last-command` as `websocket.demo.accepted=true`.

Phone interior camera smoke: `npm run smoke:interior-camera --prefix hapa-phone-deck-bridge` verifies `SetInteriorCameraPose` preserves bounded motion, broadcasts to a live `web-demo` target, and records the web-demo acknowledgement. It does not claim physical-phone acceptance.

### Direct Unity Commands

| Command | Sources | Runtime effect |
| --- | --- | --- |
| `SelectShip` | keyboard/mouse, UI, phone, WebSocket, demo, external | Select a node ship by id or pointer hit. |
| `CycleShip` | keyboard/mouse, UI, phone, WebSocket | Move selection through registered ships. |
| `FocusSelectedShip` | keyboard/mouse, UI, phone, WebSocket | Focus camera on selected ship. |
| `Recenter` | keyboard/mouse, UI, phone, WebSocket | Recenter camera on selected ship. |
| `ToggleInterior` | UI, phone, WebSocket | Toggle selected ship interior state. |
| `EnterInterior` | UI, phone, WebSocket | Enter selected ship interior. |
| `SetInteriorCameraPose` | phone, WebSocket, browser demo | Apply bounded phone yaw/pitch/roll as a safe visual interior-camera look command. |
| `ExitInterior` | UI, phone, WebSocket | Leave interior view. |
| `Cancel` | keyboard/mouse, UI, phone, WebSocket | Hide local card/panel state. |
| `PlaySafeDutyCard` | keyboard/mouse, UI, phone, WebSocket | Play the default safe telemetry duty visualization. |
| `PlayNodeDutyCard` | keyboard/mouse, UI, phone, WebSocket | Play a selected-node duty visualization. |
| `CycleOverwatchFilter` | keyboard/mouse, UI, phone, WebSocket | Cycle read-only board filters. |
| `ApplyOverwatchFilter` | UI, phone, WebSocket | Apply a read-only board filter. |
| `ClearOverwatchFilter` | keyboard/mouse, UI, phone, WebSocket | Clear read-only board filters. |
| `RequestAuthorizedAction` | phone, WebSocket, UI | Record a request envelope; it does not execute a live mutation by itself. |

### Browser/Phone Workboard Commands Pending Unity Parity

| Command | Current surface | Intended Unity runtime effect |
| --- | --- | --- |
| `FocusWorkboard` | browser demo, phone bridge | Focus the selected node's read-only workboard panel. |
| `CycleWorkboardLane` | browser demo, phone bridge | Move local workboard lane focus without mutating board state. |
| `CycleWorkboardCard` | browser demo, phone bridge | Move local selected-card focus within the active lane. |
| `SelectWorkboardCard` | browser demo, phone bridge | Inspect or preview a selected card locally; no task mutation. |

## Safety

- This map does not add a new credential surface.
- Board POST routes append project evidence only; they do not write Unity scenes, prefabs, datasets, canon, or generated assets.
- Phone commands write local bridge files and board evidence, then Unity applies runtime-only state through `HapaInputRouter`.
- Generated-data copies under Unity are presentation and proof inputs. They are not canon promotion by themselves.
- Janus, Anvil, Lance, prefab, scene, canon, and generated-asset promotions need a separate authority proof with rollback notes and verification before completion.
