# Hapa Black Horizon Fleet MVP

<!-- HAPA_ECOSYSTEM_CONTEXT_START -->
## Hapa ecosystem context

Unless this repository explicitly declares a narrower, evidence-backed maturity for a particular capability, treat its Hapa-facing work as **First Pass / Prototype Stage**. Interfaces and workflows may change. There is no general promise of stability, compatibility, uptime, production support, or fitness for a particular use. A label such as **Core** describes current ecosystem importance, not production readiness; a declared release, verified state, MVP, scaffold, or archive status applies only to the named surface and supporting evidence.

Use Hapa as an artist kit. Apps and nodes are work surfaces or specialized paints; Cards and Decks are reusable swatches, recipes, constraints, and remembered techniques; agents are paintbrushes that apply and combine them; Hapa protocols keep the canvas attributable, bounded, and reversible. Start from the closest existing app, Card, agent pattern, or protocol as a **jump-off point**, adapt that pre-existing wisdom to the new problem, verify the result, and preserve source ownership, custody, licenses, attribution, and lineage.

Calder welcomes **for-profit and nonprofit teams and organizations** to suggest a clearly attributed ecosystem presence, service integration, public-interest pilot, connector, Card/Deck, agent route, or future decentralized-commerce experiment. This is an open invitation to explore, not a promise of partnership, acceptance, compatibility, decentralization, funding, commerce capability, or commercial outcome. Canonical guidance: `$HAPA_FRONT_DOOR_ROOT/docs/ECOSYSTEM_STAGE_AND_PARTICIPATION.md` ([public copy](https://github.com/calderwong/hapa/blob/main/docs/ECOSYSTEM_STAGE_AND_PARTICIPATION.md)).
<!-- HAPA_ECOSYSTEM_CONTEXT_END -->

`hapa-space` is the Unity workspace for the Hapa Black Horizon MVP: a repo-to-ship simulation where Hapa nodes are represented as spacecraft, their runtime state appears as ship telemetry, and operator work is coordinated through the Overwatch board.

## Hapa Ecosystem Context

<p>
  <img src="docs/assets/hapa-ecosystem-context/overview.jpg" alt="Hapa ecosystem context visual showing modular nodes, human and AI-agent interfaces, Hapa Cards, avatar-agents, Second Brain, and wiki enrichment loop" width="100%">
</p>

Hapa is built as a constellation of modular nodes. Each node owns a focused capability, but participates in a shared protocol for provenance, handoff, cards, memory, and operations.

Every node is designed for both human operators and AI agents. The target contract is three surfaces: a UI for direct human review/control, an API for node-to-node and agent calls, and a CLI for scripted runs, audits, and handoffs. Individual repos may be at different maturity levels, but the public contract is that humans and agents can inspect, operate, and verify the node.

Hapa nodes power AI agents and avatar-agents that build new nodes and enhance existing ones. As work moves through the ecosystem, it is mined for utility, wisdom, and repeatable logic, then distilled into Hapa Cards: portable packets of skills, context, memories, and operational patterns.

Humans and AIs use Hapa Cards to discuss, ideate, prototype, and deploy increasingly complex workflows through a playable, card-collecting mechanic. Collaboration history, skills, work artifacts, and canonical decisions are stored in [hapa-second-brain](https://github.com/calderwong/hapa-second-brain), enriched into [Hapa Worldbuilding Wiki](https://github.com/calderwong/hapa-worldbuilding-wiki) entries, and converted back into cards. Avatar-agents can also be combined or specialized into purpose-built identities with their own storage, lore, canon, card decks, skills, and protocols.

## Source Truth

- Unity project: `$HAPA_SPACE_ROOT`
- Primary scene: `Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity`
- Hapa node manifest: `hapa.manifest.json`
- Unity package manifest: `Packages/manifest.json`
- Generated runtime data: `Assets/HapaBlackHorizon/Data/Generated`
- Generated schemas: `Assets/HapaBlackHorizon/Data/Schemas`
- Feature parity matrix: `docs/FEATURE_PARITY.md`
- Publication boundary: `docs/PUBLICATION_BOUNDARY.md`
- Current Overwatch board: `http://127.0.0.1:5181/`
- Phone deck bridge: `http://127.0.0.1:5192/`
- External compiler/work notes: `$HAPA_COMPILER_WORKSPACE`

Generated data is the contract between the local Hapa compiler/protocol work and the Unity runtime. Do not treat generated proposal data as canon, scene persistence, or live service truth unless a review/promotion artifact says so.

Portable source references use `$HAPA_SPACE_ROOT`, `$HAPA_COMPILER_WORKSPACE`, `$HAPA_OVERWATCH_KANBAN_ROOT`, `$HAPA_DESKTOP_ROOT`, and `$HAPA_VAULT_ROOT` instead of private absolute paths. Restore heavy/vendor assets and raw generated exports from the companion asset location before running a full operator demo.

## Stack

- Unity: `6000.4.9f1`
- Render pipeline: Universal Render Pipeline `17.4.0`
- Input: Unity Input System `1.19.0`
- Navigation package: AI Navigation `2.0.12`
- Test framework: Unity Test Framework `1.6.0`
- Unity automation package: `com.besty.unity-skills`
- Purchased scene kit: `Assets/Creepy_Cat/3D Scifi Kit Vol 3`

The purchased kit is intentionally ignored for public Git and should be restored from the operator's licensed local asset vault.

## Launch

Operator Alpha one-command readiness check:

```bash
python3 $HAPA_SPACE_ROOT/scripts/operator_alpha_launch.py
```

Operator Alpha one-command launch for local helper services plus Unity:

```bash
python3 $HAPA_SPACE_ROOT/scripts/operator_alpha_launch.py --start-services --open-unity
```

When UnitySkills is reachable, the launch helper also executes `Hapa > Black Horizon > Launch MVP Demo`, loads `Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity`, and enters Play Mode. If Unity opens to the default blank `Untitled` scene, run `Hapa > Black Horizon > Verify MVP Demo Launch Guard`, then `Hapa > Black Horizon > Launch MVP Demo` after compilation finishes.

Open the project in Unity Hub, or from a shell:

```bash
/Applications/Unity/Hub/Editor/6000.4.9f1/Unity.app/Contents/MacOS/Unity -projectPath $HAPA_SPACE_ROOT
```

In the Unity editor:

1. Use `Hapa > Black Horizon > Open MVP Demo` to open the MVP scene.
2. Use `Hapa > Black Horizon > Launch MVP Demo` to open the scene and enter Play Mode.
3. Use `Hapa > Black Horizon > Verify MVP Demo Launch Guard` if the editor opens a blank/default scene; it validates the scene asset and pins the MVP scene in build settings.

The demo scene can also be opened directly at:

```text
Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity
```

## Smoke Checks

The main Unity batch smoke path is:

```bash
/Applications/Unity/Hub/Editor/6000.4.9f1/Unity.app/Contents/MacOS/Unity \
  -batchmode \
  -projectPath $HAPA_SPACE_ROOT \
  -executeMethod HapaBlackHorizon.EditorVerification.HapaBlackHorizonBatchVerifier.RunRedGreenSceneWiring \
  -logFile /tmp/hapa_black_horizon_unity_batch.log
```

Expected report:

```text
/tmp/hapa_red_green_scene_wiring_report.json
```

In Play Mode, the editor menu `Hapa > Black Horizon > Run Full Smoke Report` writes:

```text
/tmp/hapa_black_horizon_full_smoke_report.json
```

Generated-data checks live in the companion compiler workspace:

```bash
cd $HAPA_COMPILER_WORKSPACE
python3 hapa-fleet-compiler/generate_unity_generated_data_hub.py --check
python3 hapa-fleet-compiler/generate_operator_telemetry_dashboard_v1.py --check
python3 hapa-fleet-compiler/generate_phase5_hapa_space_feature_parity_matrix.py --check --sync-wiki
python3 hapa-fleet-compiler/generate_phase5_unity_docs_viewer_surface.py --check --sync-wiki
python3 hapa-fleet-compiler/generate_phase5_first_party_unity_tests.py --check --sync-wiki
node hapa-overwatch-kanban/bin/overwatch-kanban.mjs smoke hapa-black-horizon-mvp
```

First-party Unity EditMode tests can be run with:

```bash
/Applications/Unity/Hub/Editor/6000.4.9f1/Unity.app/Contents/MacOS/Unity \
  -batchmode \
  -projectPath $HAPA_SPACE_ROOT \
  -runTests \
  -testPlatform EditMode \
  -testResults /tmp/hapa_black_horizon_editmode_tests.xml \
  -logFile /tmp/hapa_black_horizon_editmode_tests.log
```

## Runtime Surfaces

- Fleet generation and node ship spawn: `Assets/HapaBlackHorizon/Scripts/Runtime`
- Input, phone, and WebSocket command routing: `Assets/HapaBlackHorizon/Scripts/Input`
- Demo card/socket behavior: `Assets/HapaBlackHorizon/Scripts/Demo`
- Node card UI: `Assets/HapaBlackHorizon/Scripts/UI`
- Operator launch/check helper: `scripts/operator_alpha_launch.py`
- In-Unity docs viewer: `Assets/HapaBlackHorizon/Scripts/Runtime/HapaDocsViewerHud.cs` (`F1` expand, `F2` cycle docs, copy source path)
- Editor launch and verification helpers: `Assets/HapaBlackHorizon/Scripts/Editor`
- First-party EditMode tests: `Assets/HapaBlackHorizon/Tests/EditMode/Editor`
- Generated data loaded by runtime helpers: `Assets/HapaBlackHorizon/Data/Generated`

## Current MVP Loop

1. Hapa repository/node data compiles into generated ship, card, runtime, room, crew, and authority sidecars.
2. Unity loads those generated artifacts and renders the Black Horizon fleet scene.
3. The operator selects a node ship, focuses it, enters the interior, opens panels, and plays safe duty cards.
4. Phone and WebSocket commands route through `HapaInputRouter`.
5. The Overwatch board records tasks, evidence, review gates, authority boundaries, and next work.

## Related Hapa nodes

- [Hapa](https://github.com/calderwong/hapa) (local path often `~/Desktop/hapa`) — **Primary front-door and onboarding hub** for the entire ecosystem. Humans and agents entering from any direction (including this Unity fleet project) should start here for the node map, quickstart commands, architecture overview, glossary of terms, and how the Black Horizon fleet visualization fits the larger picture. See especially `README.md`, the new `docs/NEW_AGENT_QUICKSTART.md`, `docs/ECOSYSTEM_ARCHITECTURE.md`, `docs/GLOSSARY.md`, and `docs/BLACK_HORIZON_FLEET_OPERATOR_GUIDE.md`.
- [Overwatch](https://github.com/calderwong/overwatch) — Operations source for inventory, runbooks, task state, and review evidence shown in the MVP loop.
- [Hapa Overwatch Kanban](https://github.com/calderwong/hapa-overwatch-kanban) — Per-project board engine backing Black Horizon task panels and evidence flows.
- [Hapa Telemetry Node](https://github.com/calderwong/hapa-telemetry-node) — Runtime discovery and health source for node ship status.
- [Hapa Worldbuilding Wiki](https://github.com/calderwong/hapa-worldbuilding-wiki) — Canon/source context for ships, rooms, cards, and generated proposal data.
- [Hapa AG / Dev Proto](https://github.com/calderwong/hapa-dev-proto-private) — Primary app lineage and source of cards, projections, and local-first interaction patterns.

## Safety And Authority

The project owner has granted scoped authority for Black Horizon work, including credentials, live service calls, dataset writes, prefab/scene writes, canon promotion, and generated asset promotion. Even with that grant:

- Keep secrets out of logs, docs, generated data, frontend state, screenshots, and board comments.
- Prefer read-only checks before writes.
- Record Overwatch evidence for authority-crossing actions.
- Preserve rollback notes for dataset, prefab, scene, canon, or generated-asset promotions.
- Avoid destructive cleanup or paid external actions unless separately requested.
- Do not modify vendor kit assets in place unless a promotion task explicitly calls for it.

## Useful Files

- `hapa.manifest.json` identifies this project as the `hapa-space` Hapa node.
- `AGENTS.md` gives agent-facing rules for future Codex/Unity work.
- `TESTING.md` defines the local runtime/test ladder and current pass/fail evidence.
- `docs/FEATURE_PARITY.md` maps API, CLI, Unity UI, data, auth, verification, and status surfaces.
- `ProjectSettings/ProjectVersion.txt` records the Unity editor version.
- `Packages/manifest.json` records installed Unity packages.

<!-- HAPA_NODE_ATLAS_DEMO:START -->
## See It In Action

<a href="https://calderwong.github.io/hapa-node-atlas/">
  <img src="https://calderwong.github.io/hapa-node-atlas/assets/atalas-hero-loop-poster.jpg" alt="Hapa Node Atlas live demo" width="360">
</a>

[Open the Hapa Node Atlas demo](https://calderwong.github.io/hapa-node-atlas/)
<!-- HAPA_NODE_ATLAS_DEMO:END -->

## License

[MPL-2.0](LICENSE): free to use, also inside closed and paid games. Changes to these files are given back as source when the result is passed on. What you add in files of your own is yours. Who made it, what is in it from others and what is not given: [NOTICE.md](NOTICE.md). Why this license: [Licenses and credit](https://github.com/calderwong/hapa/blob/main/docs/LICENSING.md).
