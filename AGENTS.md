# Hapa Space Agent Protocol

<!-- HAPA_ECOSYSTEM_AGENT_CONTEXT_START -->
## Ecosystem stage and claim discipline

- Treat this repository's Hapa-facing work as **First Pass / Prototype Stage** unless the owning docs explicitly declare a narrower, evidence-backed maturity for the capability in scope. Never imply a general stability, compatibility, availability, support, or production-readiness guarantee.
- `Core` means important to current ecosystem operation, not production-ready. Preserve explicit local states such as released, verified, MVP, scaffold, deprecated, or archive/reference, and keep each claim bounded to its evidence.
- Use Hapa as an artist kit: apps/nodes are work surfaces or specialized paints, Cards/Decks are reusable swatches and recipes, agents are paintbrushes, and protocols keep the canvas attributable and reversible. Begin from the nearest existing app, Card, agent pattern, or protocol as a jump-off point; inspect it, adapt it, verify it, and write useful evidence back.
- Preserve origin ownership, custody, authority, privacy, licenses, upstream attribution, and lineage. Hapa presence or integration never transfers upstream ownership.
- The open invite to for-profit and nonprofit teams is exploratory. Do not imply partnership, endorsement, acceptance, compatibility, decentralization, funding, nonprofit status, commerce capability, or commercial terms without separate evidence and explicit human approval.
- Canonical guidance: `$HAPA_FRONT_DOOR_ROOT/docs/ECOSYSTEM_STAGE_AND_PARTICIPATION.md` ([public copy](https://github.com/calderwong/hapa/blob/main/docs/ECOSYSTEM_STAGE_AND_PARTICIPATION.md)).
<!-- HAPA_ECOSYSTEM_AGENT_CONTEXT_END -->

This file is the first local protocol note for agents working inside `$HAPA_SPACE_ROOT`.

## Project Identity

- Node id: `hapa-space`
- Role: Unity simulation and operator-viewer for the Hapa Black Horizon MVP.
- Primary scene: `Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity`
- Node manifest: `hapa.manifest.json`
- Coordination board: `http://127.0.0.1:5181/`

## Before Changing Anything

1. Check the Overwatch board for the current task and evidence expectations.
2. Read `README.md`, `hapa.manifest.json`, and the relevant generated data under `Assets/HapaBlackHorizon/Data/Generated`.
3. Preserve unrelated user or Unity-generated changes.
4. Prefer runtime/generated-data changes over prefab or persistent scene writes when a prototype can be proven that way.
5. Read `docs/PUBLICATION_BOUNDARY.md` before staging assets, generated data, captures, or vendor kit material.

## Unity Conventions

- Keep Hapa runtime code under `Assets/HapaBlackHorizon/Scripts`.
- Keep generated data under `Assets/HapaBlackHorizon/Data/Generated`.
- Keep generated schemas under `Assets/HapaBlackHorizon/Data/Schemas`.
- Keep purchased/vendor assets traceable under their original vendor paths unless a promotion task authorizes a copied Hapa-safe prefab library.
- Keep raw vendor kit assets, captures, recordings, app bundles, and private/generated exports outside public Git unless a publication review explicitly promotes them.
- Use the existing runtime bootstrap/loaders before adding new scene-only singletons.
- Use editor helpers in `Assets/HapaBlackHorizon/Scripts/Editor` for launch and smoke verification.

## Authority Rules

The human authorization grant allows scoped credential access, live service calls, dataset writes, prefab/scene writes, canon promotion, and generated asset promotion for Black Horizon work. The grant is not a reason to be casual.

Every authority-crossing action must:

- Have an Overwatch task or checkpoint.
- Avoid logging raw secrets, tokens, headers, `.env` contents, or private credentials.
- Prefer a read-only probe before a write.
- Record evidence and rollback notes.
- Verify before marking the work review-ready.

Do not run destructive cleanup, paid external actions, broad asset rewrites, or unrelated repo mutations unless the human explicitly asks for that action.

## Launch And Smoke

Operator Alpha one-command check:

```bash
python3 $HAPA_SPACE_ROOT/scripts/operator_alpha_launch.py
```

Operator Alpha one-command launch:

```bash
python3 $HAPA_SPACE_ROOT/scripts/operator_alpha_launch.py --start-services --open-unity
```

Open the project:

```bash
/Applications/Unity/Hub/Editor/6000.4.9f1/Unity.app/Contents/MacOS/Unity -projectPath $HAPA_SPACE_ROOT
```

Editor menu launch:

```text
Hapa > Black Horizon > Launch MVP Demo
```

Batch smoke:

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

Generated-data and board checks live in:

```text
$HAPA_COMPILER_WORKSPACE
```

Use:

```bash
python3 hapa-fleet-compiler/generate_unity_generated_data_hub.py --check
python3 hapa-fleet-compiler/generate_operator_telemetry_dashboard_v1.py --check
node hapa-overwatch-kanban/bin/overwatch-kanban.mjs smoke hapa-black-horizon-mvp
```

## Completion Commit Protocol

- Source or documentation work is not complete until relevant checks pass and the intended changes are captured in a focused commit.
- Inspect `git status` and the staged diff; stage only task files and reviewed generated sidecars that belong to Hapa Space.
- Never commit credentials, runtime databases, logs, captures, raw vendor kits, build output, private payloads, `graphify-out/`, or workstation-specific absolute paths.
- Preserve the configured Git identity; never rewrite global identity. Push what you commit, at once. Code and documentation always sync to this repository's home on GitHub, public or private, and nobody asks Calder about it. Data that a running copy made follows `.hapa/sync.json`; without a rule it stays. Keys never go. Never force. The rule: [Code, documentation and data](https://github.com/calderwong/hapa/blob/main/docs/CODE_DOCS_AND_DATA.md).
- If required verification fails, record the exact blocker and leave the repository reviewable instead of calling the work complete.
