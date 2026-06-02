# Hapa Space Runtime And Test Surface

This file defines the smallest known-good test ladder for `$HAPA_SPACE_ROOT`.

## Current Status

- Unity Test Framework is installed through `com.unity.test-framework` in `Packages/manifest.json`.
- First-party Hapa EditMode tests are present under `Assets/HapaBlackHorizon/Tests/EditMode/Editor`.
- Vendor/sample tests exist under purchased or third-party asset paths; do not count them as Hapa MVP acceptance tests.
- The first-party runtime smoke surface is `Assets/HapaBlackHorizon/Scripts/Editor/HapaBlackHorizonBatchVerifier.cs`.
- The first-party launch helper is `Assets/HapaBlackHorizon/Scripts/Editor/HapaBlackHorizonDemoLauncher.cs`.

## Test Ladder

### Tier 0: Documentation And Manifest Check

Purpose: prove the project has discoverable run/test instructions before launching Unity.

```bash
cd $HAPA_SPACE_ROOT
test -s README.md
test -s AGENTS.md
test -s TESTING.md
test -s docs/FEATURE_PARITY.md
test -s hapa.manifest.json
python3 -m json.tool hapa.manifest.json > /tmp/hapa_space_manifest_pretty.json
```

Expected result: all commands exit `0`.

### Tier 1: Generated Data And Board Check

Purpose: prove Unity-facing generated data, operator telemetry, and board projection are internally consistent.

```bash
cd $HAPA_COMPILER_WORKSPACE
python3 hapa-fleet-compiler/generate_unity_generated_data_hub.py --check
python3 hapa-fleet-compiler/generate_operator_telemetry_dashboard_v1.py --check
python3 hapa-fleet-compiler/generate_phase5_hapa_space_feature_parity_matrix.py --check --sync-wiki
python3 hapa-fleet-compiler/generate_phase5_unity_docs_viewer_surface.py --check --sync-wiki
python3 hapa-fleet-compiler/generate_phase5_first_party_unity_tests.py --check --sync-wiki
node hapa-overwatch-kanban/bin/overwatch-kanban.mjs smoke hapa-black-horizon-mvp
python3 $HAPA_SPACE_ROOT/scripts/operator_alpha_launch.py
```

Expected result: generator checks report `verification ok`, and board smoke returns `"ok": true`.

### Tier 1B: First-Party Unity EditMode Tests

Purpose: prove key Hapa generated-data contracts through Unity Test Framework without entering Play Mode or mutating scenes.

```bash
/Applications/Unity/Hub/Editor/6000.4.9f1/Unity.app/Contents/MacOS/Unity \
  -batchmode \
  -projectPath $HAPA_SPACE_ROOT \
  -runTests \
  -testPlatform EditMode \
  -testResults /tmp/hapa_black_horizon_editmode_tests.xml \
  -logFile /tmp/hapa_black_horizon_editmode_tests.log
```

Expected result: `/tmp/hapa_black_horizon_editmode_tests.xml` reports `result="Passed"`, `total="4"`, `passed="4"`, and `failed="0"`.

### Tier 2: Unity Batch Runtime Smoke

Purpose: open the MVP scene, enter Play Mode, verify spawned ships, generated data, controls, rooms, cards, phone/WebSocket routes, and runtime surfaces.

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

Expected pass condition: both `editMode.failures` and `playMode.failures` are empty arrays.

### Tier 3: Manual Operator Pass

Purpose: confirm the visual/operator experience that cannot be proven by a file-only check.

1. Open Unity with `$HAPA_SPACE_ROOT`.
2. Run `Hapa > Black Horizon > Verify MVP Demo Launch Guard` if Unity opened to a blank/default scene.
3. Run `Hapa > Black Horizon > Launch MVP Demo`.
4. Confirm the fleet overview, focus, interior, node duty, phone bridge, datahub HUD, and board evidence surfaces.
5. For phone proof, open `http://127.0.0.1:5192/` or the LAN QR/session view.
6. Record any visual regressions as Overwatch cards with screenshots or report paths.

## Latest Agent Evidence

This docs pass verified Tier 0 and Tier 1 locally:

- README, AGENTS, TESTING, and `hapa.manifest.json` are present.
- `hapa.manifest.json` parses as JSON.
- Runtime/test command strings are visible in README, AGENTS, TESTING, and manifest.
- `generate_unity_generated_data_hub.py --check` passes.
- `generate_operator_telemetry_dashboard_v1.py --check` passes.
- `generate_phase5_unity_docs_viewer_surface.py --check --sync-wiki` passes when the Unity docs HUD, bootstrap wiring, verifier fields, and required docs are current.
- `generate_phase5_first_party_unity_tests.py --check --sync-wiki` passes when EditMode test results and first-party test files are current.
- Unity EditMode Test Runner passes `4/4` first-party Hapa tests in `HapaGeneratedDataContractTests`.
- `operator_alpha_launch.py` passes `15/15` readiness checks after helper services are reachable; `--start-services` starts the local phone bridge when needed.
- `operator_alpha_launch.py --start-services --open-unity` now verifies the UnitySkills server, opens `Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity`, and enters Play Mode so the editor does not remain in the default blank `Untitled` scene.
- `Hapa > Black Horizon > Verify MVP Demo Launch Guard` validates the target scene and build-settings pin before Play Mode.
- `overwatch-kanban.mjs smoke hapa-black-horizon-mvp` passes.

Tier 1B has current Unity Test Runner evidence in `/tmp/hapa_black_horizon_editmode_tests.xml`. Tier 2 remains the first Play Mode runtime smoke path for scene behavior, phone/WebSocket routes, and visual operator surfaces.

## Safety

These checks do not require credential access, live service calls, dataset writes, prefab writes, persistent scene writes, canon promotion, generated asset promotion, vendor asset mutation, or destructive cleanup.
