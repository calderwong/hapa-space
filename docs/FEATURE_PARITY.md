# Hapa Space Feature Parity Matrix

Status: `partial`
Owner: Overwatch
Node: `hapa-space`
Last reviewed: `2026-05-31`

This document maps the Black Horizon Operator Alpha prototype across the Hapa app standards surfaces: API or bridge, CLI or scriptable checks, Unity UI, data source, auth or authority, verification, and truth-safe status. It is intentionally conservative: a feature can be useful in the demo and still remain `partial` until every required surface is present and verified.

## Status Key

- `verified`: implemented or generated locally with current evidence.
- `partial`: implemented on at least one surface, with named gaps or manual proof still required.
- `scaffold`: designed or generated as a proposal, but not yet runtime-complete.
- `blocked`: waiting on human review, physical device proof, credentials, or another external condition.
- `unknown`: not enough current evidence to claim a state.
- `deprecated`: intentionally replaced or no longer part of the active path.

## Matrix

| Capability | API | CLI | UI | Data source | Auth | Verification | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Project identity and source truth | `hapa.manifest.json`; board project state | `python3 -m json.tool hapa.manifest.json` | README and operator scene labels | `README.md`; `AGENTS.md`; `TESTING.md`; manifest | No credentials | Tier 0 docs and manifest check | `verified` |
| Fleet overview and core ship spawn | Generated fleet manifest consumed by Unity loaders | `generate_fleet_manifest.py`; data hub check | Unity fleet scene with node ships | `fleet_manifest.json`; `ship_cards_draft.json` | No credentials | Unity batch smoke and data hub check | `verified` |
| Focus, recenter, and selected-node state | `HapaInputRouter` command route | Unity batch smoke; generated reports | Focus mode and selected ship HUD | runtime scripts; scene wiring reports | No credentials | scene hardening report and Unity smoke | `verified` |
| Walkable ship interiors | Runtime interior loaders and generated room maps | Unity batch smoke and generated room panel checks | Interior/cockpit panels in Unity | `room_panel_presets.json`; interior pass sidecars | No credentials | scene hardening and interior reports | `verified` |
| Node telemetry panels | Generated runtime state and telemetry sidecars | data hub check; telemetry dashboard check | operator HUD and room panels | `node_runtime_state.json`; telemetry dashboard | Read-only local state | telemetry dashboard generator and board smoke | `verified` |
| Overwatch board coordination | board state, events, telemetry, review endpoints | `overwatch-kanban.mjs smoke`; move/review commands | board at `http://127.0.0.1:5181/` | append-only event log | No secrets in events | board smoke and Review Gate projection | `verified` |
| Generated data hub | Unity-facing generated JSON and schema copies | `generate_unity_generated_data_hub.py --check` | data hub operator HUD | `unity_generated_data_hub.json`; Unity data copies | No credentials | generated-data hub check | `verified` |
| Phone deck and WebSocket controls | phone bridge health, pairing, WebSocket commands | `npm run smoke:controls`; `npm run smoke:motion`; `npm run smoke:authority` | phone deck at `http://127.0.0.1:5192/`; Unity acknowledgements | phone bridge app; input scripts | Session pairing only; no secrets in UI | bridge smoke plus physical phone acceptance pack | `partial` |
| Physical phone 6DOF controller | phone motion and orientation bridge | phone motion smoke | phone as second-screen controller | phone bridge session state | User device access | requires attached physical-device evidence | `blocked` |
| Live telemetry control plane | board control-plane endpoint and generated sidecar | control-plane generator check | board operator panel and Unity data hub | `phase5_live_telemetry_control_plane_alpha.json` | Scoped local loopback only | generator and board smoke | `verified` |
| Ship card deck builder | generated deck and card definitions | ship-card generator checks | Unity/operator card deck surfaces | `phase5_ship_card_deck_builder_alpha.json` | No credentials | deck builder generator check | `partial` |
| Agent crew ops console | generated crew console sidecar and board route | crew console generator check | board and Unity operator surfaces | `phase5_agent_crew_ops_console_alpha.json` | No credentials | crew console generator and board smoke | `partial` |
| Node workboard interiors | Browser/phone render and navigate selected-node Kanban state; Unity has mirrored generated-data target but no runtime panel yet | `generate_phase9_node_workboard_interiors.mjs`; board and browser smokes | Browser interior DOM and 3D room screen; Unity panel planned | `phase9_node_workboard_interiors.json`; board event log | Read-only projection; no task mutation | Phase 9 browser/live/phone/content reports plus Unity parity plan | `partial` |
| Release and rollback smoke suite | generated authority and rollback manifests | rollback smoke suite generator check | release candidate board surfaces | `phase5_release_rollback_smoke_suite.json`; rollback manifests | Authority grant required for writes | generated smoke suite and rollback notes | `partial` |
| Content capture pipeline | generated capture route and privacy rules | capture pipeline generator check | content capture board surface | `phase5_content_capture_pipeline_alpha.json`; screenshots | No credentials; avoid private terminals | capture report and board evidence | `partial` |
| Fleet-scale source inventory | Quest Keeper boards and node inventory | source inventory generator check | future fleet expansion views | `phase5_fleet_scale_source_inventory.json` | No credentials | source inventory report | `verified` |
| Hapa Space feature parity matrix | this document as repo-local standards surface | feature parity matrix generator check | docs viewer now exposes matrix in Unity | `docs/FEATURE_PARITY.md`; generated proof sidecar | No credentials | `generate_phase5_hapa_space_feature_parity_matrix.py --check` | `verified` |
| Unity README and docs viewer | safe read-only runtime HUD via `HapaDocsViewerHud` | docs viewer proof and stack parity audit | F1/F2 docs HUD with source-copy affordance | README, AGENTS, TESTING, feature matrix, generated proof | No credentials | `generate_phase5_unity_docs_viewer_surface.py --check`; gap card `phase5-gap-unity-docs-viewer-surface` | `verified` |
| First-party Unity tests | no direct runtime API | Unity Test Runner EditMode command and first-party tests | not visible in UI; proof in docs/data hub | `Assets/HapaBlackHorizon/Tests`; `TESTING.md`; Unity package manifest; generated proof | No credentials | `generate_phase5_first_party_unity_tests.py --check`; gap card `phase5-gap-first-party-unity-test-folder` | `verified` |
| One-command operator launch | local helper services and checks are coordinated by `operator_alpha_launch.py` | `python3 $HAPA_SPACE_ROOT/scripts/operator_alpha_launch.py`; optional `--start-services --open-unity` | launch menus, local URLs, health checks, and Unity command plan | README, AGENTS, TESTING, manifest, launch helper, generated proof | No credentials | `generate_phase5_one_command_operator_launch.py --check`; gap card `phase5-gap-one-command-operator-launch` | `verified` |
| Direct API parity map | direct Unity runtime, Overwatch board API, phone bridge API, generated-data contracts, and future Janus/Anvil/Lance boundaries are mapped | `generate_phase5_direct_api_parity_map.py --check`; board and phone CLI checks | Unity runtime command surface is documented as the direct API lane | `docs/API_PARITY.md`; `phase5_direct_api_parity_map.json`; input scripts, board server, phone bridge | No credentials; future writes stay authority-gated | `generate_phase5_direct_api_parity_map.py --check`; gap card `phase5-gap-direct-api-parity-map` | `verified` |
| Canon orbit and artifact match loop | generated match/orbit sidecars | match loop and orbit generators | Unity orbit scene and match feedback | `orbit_epic_clock.json`; match loop sidecars | Canon promotion requires review | canon and match reports | `scaffold` |
| Deprecated prototype card-table browser demo | file and Vite demos exist as earlier exploration | local browser prototype commands | old browser scene, not current MVP authority | `hapa-card-table-prototype` | No credentials | not part of current Operator Alpha path | `deprecated` |
| Unknown external fleet production state | external services may evolve outside this repo | no current live production fleet command | not represented as verified Unity state | future source inventories | Credential scope would be explicit | no current evidence | `unknown` |

## Current Gap Links

- `phase5-gap-unity-docs-viewer-surface`: build or prove a safe Unity README, Protocol, Docs, or Help surface. Current state: implemented and ready for review.
- `phase5-gap-first-party-unity-test-folder`: add first-party Unity tests or record an explicit runtime-smoke-only exception. Current state: implemented and ready for review.
- `phase5-gap-one-command-operator-launch`: wrap Unity, board, phone bridge, generated-data checks, and smoke status into one operator-safe command. Current state: implemented and ready for review.
- `phase5-gap-direct-api-parity-map`: document which capabilities are direct Unity runtime, companion board API, phone bridge, or future Janus endpoints. Current state: implemented and ready for review.
- `phase5-physical-phone-controller-alpha`: collect physical device proof for phone controller acceptance.
- `phase9-unity-workboard-parity-plan`: convert the browser-proven node workboard contract into a Unity loader/HUD/panel implementation. Current state: plan and generated-data mirror ready for review.

## Safety Notes

- This matrix does not grant authority by itself. Authority-crossing work still needs the human grant, Overwatch evidence, secret redaction, rollback notes, and verification.
- No raw credentials, tokens, private headers, `.env` contents, or paid service actions should appear in this document or the generated parity proof.
- Generated proposal artifacts stay proposal-only until a review or promotion artifact explicitly changes that status.
