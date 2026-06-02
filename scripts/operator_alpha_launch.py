#!/usr/bin/env python3
"""Operator Alpha launch and readiness check for Hapa Black Horizon.

The default mode is intentionally read-only: it verifies the operator surfaces,
prints the URLs/commands needed for the demo, and writes a JSON report when
asked. Starting helper services or opening Unity requires explicit flags.
"""

from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
import time
import urllib.error
import urllib.request
import xml.etree.ElementTree as ET
from dataclasses import dataclass
from pathlib import Path
from typing import Any


UNITY_PROJECT = Path(os.environ.get("HAPA_SPACE_ROOT", Path(__file__).resolve().parents[1])).expanduser()
COMPILER_ROOT = Path(
    os.environ.get(
        "HAPA_COMPILER_WORKSPACE",
        Path.home() / "Documents/Codex/2026-05-27/can-you-generate-me-some-concept",
    )
).expanduser()
UNITY_EXECUTABLE = Path(
    os.environ.get(
        "UNITY_EXECUTABLE",
        "/Applications/Unity/Hub/Editor/6000.4.9f1/Unity.app/Contents/MacOS/Unity",
    )
).expanduser()
MANIFEST = UNITY_PROJECT / "hapa.manifest.json"
PRIMARY_SCENE = UNITY_PROJECT / "Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity"
PRIMARY_SCENE_ASSET = "Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity"
UNITY_SKILLS_URL = os.environ.get("UNITY_SKILLS_URL", "http://127.0.0.1:8090")
UNITY_DEMO_MENU = "Hapa/Black Horizon/Launch MVP Demo"
EDITMODE_RESULTS = Path(os.environ.get("HAPA_SPACE_EDITMODE_RESULTS", "/tmp/hapa_black_horizon_editmode_tests.xml"))
UNITY_BATCH_REPORT = Path(os.environ.get("HAPA_SPACE_BATCH_REPORT", "/tmp/hapa_red_green_scene_wiring_report.json"))
BOARD_URL = os.environ.get("HAPA_OVERWATCH_BOARD_URL", "http://127.0.0.1:5181/")
PHONE_URL = os.environ.get("HAPA_PHONE_DECK_URL", "http://127.0.0.1:5192/")
PROJECT_ID = "hapa-black-horizon-mvp"


@dataclass
class CheckResult:
    id: str
    label: str
    ok: bool
    detail: str
    command: str | None = None

    def as_dict(self) -> dict[str, Any]:
        return {
            "id": self.id,
            "label": self.label,
            "ok": self.ok,
            "detail": self.detail,
            "command": self.command,
        }


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Launch/check Hapa Black Horizon Operator Alpha.")
    parser.add_argument("--start-services", action="store_true", help="Start board and phone helper servers if not reachable.")
    parser.add_argument("--open-unity", action="store_true", help="Open the Unity project after checks.")
    parser.add_argument("--run-heavy-unity-smoke", action="store_true", help="Run the batch Play Mode smoke command.")
    parser.add_argument("--skip-generated-checks", action="store_true", help="Skip compiler/board generated-data checks.")
    parser.add_argument("--json", type=Path, help="Write a machine-readable report to this path.")
    parser.add_argument("--timeout", type=int, default=30, help="Per-command timeout in seconds.")
    return parser.parse_args()


def load_json(path: Path) -> dict[str, Any]:
    if not path.exists():
        return {}
    return json.loads(path.read_text(encoding="utf-8"))


def run_command(command: list[str], cwd: Path, timeout: int) -> tuple[bool, str]:
    try:
        completed = subprocess.run(
            command,
            cwd=str(cwd),
            text=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.STDOUT,
            timeout=timeout,
            check=False,
        )
    except subprocess.TimeoutExpired as exc:
        return False, f"timeout after {timeout}s: {exc}"
    except OSError as exc:
        return False, str(exc)

    output = completed.stdout.strip().splitlines()
    detail = output[-1] if output else f"exit {completed.returncode}"
    return completed.returncode == 0, detail


def http_json(url: str, timeout: int = 3) -> tuple[bool, str, dict[str, Any] | None]:
    try:
        request = urllib.request.Request(url, headers={"accept": "application/json"})
        with urllib.request.urlopen(request, timeout=timeout) as response:
            raw = response.read().decode("utf-8", errors="replace")
        payload = json.loads(raw) if raw else {}
    except (urllib.error.URLError, TimeoutError, json.JSONDecodeError, OSError) as exc:
        return False, str(exc), None
    return bool(payload.get("ok", True)), "reachable", payload


def post_json(url: str, payload: dict[str, Any], timeout: int = 10) -> tuple[bool, str, dict[str, Any] | None]:
    data = json.dumps(payload).encode("utf-8")
    try:
        request = urllib.request.Request(
            url,
            data=data,
            headers={"accept": "application/json", "content-type": "application/json"},
            method="POST",
        )
        with urllib.request.urlopen(request, timeout=timeout) as response:
            raw = response.read().decode("utf-8", errors="replace")
        parsed = json.loads(raw) if raw else {}
    except (urllib.error.URLError, TimeoutError, json.JSONDecodeError, OSError) as exc:
        return False, str(exc), None
    success = parsed.get("success")
    if success is None and parsed.get("status") == "success":
        success = True
    normalized = parsed.get("result") if isinstance(parsed.get("result"), dict) else parsed
    return bool(success if success is not None else parsed.get("ok", False)), "executed", normalized


def start_service(name: str, cwd: Path, port: int) -> CheckResult:
    log_path = Path(f"/tmp/hapa_operator_alpha_{name}.log")
    with log_path.open("a", encoding="utf-8") as log:
        subprocess.Popen(
            ["node", "server.mjs"],
            cwd=str(cwd),
            stdout=log,
            stderr=subprocess.STDOUT,
            start_new_session=True,
            env={**os.environ, "PORT": str(port)},
        )
    return CheckResult(
        f"start_{name}",
        f"Started {name} helper",
        True,
        f"started in background; log={log_path}",
        f"node server.mjs (cwd={cwd})",
    )


def wait_health(url: str, attempts: int = 20) -> tuple[bool, str, dict[str, Any] | None]:
    last_detail = "not checked"
    for _ in range(attempts):
        ok, detail, payload = http_json(url)
        if ok:
            return ok, detail, payload
        last_detail = detail
        time.sleep(0.25)
    return False, last_detail, None


def wait_unity_skills(timeout: int) -> tuple[bool, str, dict[str, Any] | None]:
    deadline = time.time() + timeout
    last_detail = "not checked"
    while time.time() < deadline:
        ok, detail, payload = http_json(f"{UNITY_SKILLS_URL}/health", timeout=2)
        compilation = (payload or {}).get("compilation") or {}
        if ok and not compilation.get("isCompiling") and not compilation.get("isUpdating"):
            return True, detail, payload
        last_detail = detail if not payload else json.dumps(compilation, sort_keys=True)
        time.sleep(1)
    return False, last_detail, None


def unity_skill(skill: str, payload: dict[str, Any] | None = None, timeout: int = 15) -> tuple[bool, str, dict[str, Any] | None]:
    return post_json(f"{UNITY_SKILLS_URL}/skill/{skill}", payload or {}, timeout=timeout)


def check_editmode_results() -> CheckResult:
    if not EDITMODE_RESULTS.exists():
        return CheckResult(
            "unity_editmode_results",
            "Unity EditMode test evidence",
            False,
            f"missing {EDITMODE_RESULTS}",
        )
    try:
        root = ET.parse(EDITMODE_RESULTS).getroot()
    except ET.ParseError as exc:
        return CheckResult("unity_editmode_results", "Unity EditMode test evidence", False, str(exc))

    total = root.attrib.get("total")
    passed = root.attrib.get("passed")
    failed = root.attrib.get("failed")
    result = root.attrib.get("result")
    ok = result == "Passed" and failed == "0"
    return CheckResult(
        "unity_editmode_results",
        "Unity EditMode test evidence",
        ok,
        f"result={result} total={total} passed={passed} failed={failed}",
    )


def check_unity_batch_report() -> CheckResult:
    if not UNITY_BATCH_REPORT.exists():
        return CheckResult("unity_batch_report", "Unity batch smoke report", False, f"missing {UNITY_BATCH_REPORT}")
    report = load_json(UNITY_BATCH_REPORT)
    edit_failures = ((report.get("editMode") or {}).get("failures")) or []
    play_failures = ((report.get("playMode") or {}).get("failures")) or []
    ok = not edit_failures and not play_failures
    return CheckResult(
        "unity_batch_report",
        "Unity batch smoke report",
        ok,
        f"editFailures={len(edit_failures)} playFailures={len(play_failures)}",
    )


def quick_checks(timeout: int, skip_generated: bool) -> list[CheckResult]:
    checks = [
        CheckResult("manifest", "Hapa manifest", MANIFEST.exists(), str(MANIFEST)),
        CheckResult("unity_executable", "Unity executable", UNITY_EXECUTABLE.exists(), str(UNITY_EXECUTABLE)),
        CheckResult("unity_project", "Unity project", UNITY_PROJECT.exists(), str(UNITY_PROJECT)),
        CheckResult("primary_scene", "Primary scene", PRIMARY_SCENE.exists(), str(PRIMARY_SCENE)),
        check_editmode_results(),
        check_unity_batch_report(),
    ]

    if skip_generated:
        checks.append(CheckResult("generated_checks", "Generated checks", True, "skipped by flag"))
        return checks

    commands = [
        (
            "generated_data_hub",
            "Generated data hub",
            ["python3", "hapa-fleet-compiler/generate_unity_generated_data_hub.py", "--check"],
        ),
        (
            "operator_telemetry",
            "Operator telemetry dashboard",
            ["python3", "hapa-fleet-compiler/generate_operator_telemetry_dashboard_v1.py", "--check"],
        ),
        (
            "feature_parity",
            "Feature parity matrix",
            ["python3", "hapa-fleet-compiler/generate_phase5_hapa_space_feature_parity_matrix.py", "--check", "--sync-wiki"],
        ),
        (
            "docs_viewer",
            "Unity docs viewer proof",
            ["python3", "hapa-fleet-compiler/generate_phase5_unity_docs_viewer_surface.py", "--check", "--sync-wiki"],
        ),
        (
            "first_party_tests",
            "First-party Unity tests proof",
            ["python3", "hapa-fleet-compiler/generate_phase5_first_party_unity_tests.py", "--check", "--sync-wiki"],
        ),
        (
            "stack_parity",
            "Stack parity product audit",
            ["python3", "hapa-fleet-compiler/generate_phase5_stack_parity_product_audit.py", "--check", "--sync-wiki"],
        ),
        (
            "board_smoke",
            "Overwatch board smoke",
            ["node", "hapa-overwatch-kanban/bin/overwatch-kanban.mjs", "smoke", PROJECT_ID],
        ),
    ]

    for check_id, label, command in commands:
        ok, detail = run_command(command, COMPILER_ROOT, timeout)
        checks.append(CheckResult(check_id, label, ok, detail, " ".join(command)))
    return checks


def run_heavy_unity_smoke() -> CheckResult:
    command = [
        str(UNITY_EXECUTABLE),
        "-batchmode",
        "-projectPath",
        str(UNITY_PROJECT),
        "-executeMethod",
        "HapaBlackHorizon.EditorVerification.HapaBlackHorizonBatchVerifier.RunRedGreenSceneWiring",
        "-logFile",
        "/tmp/hapa_black_horizon_unity_batch.log",
    ]
    ok, detail = run_command(command, UNITY_PROJECT, 240)
    return CheckResult("unity_heavy_smoke", "Unity Play Mode batch smoke", ok, detail, " ".join(command))


def service_checks(start_services: bool) -> list[CheckResult]:
    checks: list[CheckResult] = []
    services = [
        ("overwatch_board", BOARD_URL, COMPILER_ROOT / "hapa-overwatch-kanban", 5181),
        ("phone_deck_bridge", PHONE_URL, COMPILER_ROOT / "hapa-phone-deck-bridge", 5192),
    ]
    for name, base_url, cwd, port in services:
        ok, detail, payload = http_json(f"{base_url}health")
        if not ok and start_services:
            checks.append(start_service(name, cwd, port))
            ok, detail, payload = wait_health(f"{base_url}health")
        checks.append(
            CheckResult(
                f"{name}_health",
                f"{name.replace('_', ' ').title()} health",
                ok,
                detail if not payload else json.dumps(payload, sort_keys=True),
            )
        )
    return checks


def open_unity() -> CheckResult:
    command = [str(UNITY_EXECUTABLE), "-projectPath", str(UNITY_PROJECT)]
    try:
        subprocess.Popen(command, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, start_new_session=True)
    except OSError as exc:
        return CheckResult("open_unity", "Open Unity project", False, str(exc), " ".join(command))
    return CheckResult("open_unity", "Open Unity project", True, "launched in background", " ".join(command))


def launch_unity_demo_scene(timeout: int) -> CheckResult:
    wait_seconds = max(60, timeout * 4)
    ok, detail, payload = wait_unity_skills(wait_seconds)
    if not ok:
        return CheckResult(
            "unity_demo_scene_launch",
            "Unity demo scene launch",
            False,
            f"UnitySkills unavailable after {wait_seconds}s: {detail}",
            f"{UNITY_DEMO_MENU} via {UNITY_SKILLS_URL}",
        )

    mode = (payload or {}).get("currentMode", "unknown")
    menu_ok, menu_detail, menu_payload = unity_skill(
        "editor_execute_menu",
        {"menuPath": UNITY_DEMO_MENU},
        timeout=timeout,
    )
    if not menu_ok:
        return CheckResult(
            "unity_demo_scene_launch",
            "Unity demo scene launch",
            False,
            f"menu failed in UnitySkills mode={mode}: {menu_detail}; payload={menu_payload}",
            f"{UNITY_DEMO_MENU} via {UNITY_SKILLS_URL}",
        )

    time.sleep(3)
    scene_ok, _, scene_payload = unity_skill("scene_get_info", timeout=timeout)
    scene_path = (scene_payload or {}).get("scenePath", "")
    if not scene_ok or scene_path != PRIMARY_SCENE_ASSET:
        load_ok, load_detail, load_payload = unity_skill(
            "scene_load",
            {"scenePath": PRIMARY_SCENE_ASSET, "additive": False},
            timeout=timeout,
        )
        if not load_ok:
            return CheckResult(
                "unity_demo_scene_launch",
                "Unity demo scene launch",
                False,
                f"scene load failed: {load_detail}; payload={load_payload}",
                f"scene_load {PRIMARY_SCENE_ASSET}",
            )
        time.sleep(1)

    state_ok, _, state_payload = unity_skill("editor_get_state", timeout=timeout)
    already_playing = bool((state_payload or {}).get("isPlaying")) if state_ok else False
    if already_playing:
        play_ok, play_detail, play_payload = True, "already playing", state_payload
    else:
        play_ok, play_detail, play_payload = unity_skill("editor_play", timeout=timeout)
    if not play_ok:
        return CheckResult(
            "unity_demo_scene_launch",
            "Unity demo scene launch",
            False,
            f"play failed: {play_detail}; payload={play_payload}",
            "editor_play",
        )

    playing = False
    final_scene_path = scene_path
    for _ in range(max(5, timeout)):
        state_ok, _, state_payload = unity_skill("editor_get_state", timeout=timeout)
        scene_ok, _, scene_payload = unity_skill("scene_get_info", timeout=timeout)
        playing = bool((state_payload or {}).get("isPlaying")) if state_ok else False
        final_scene_path = (scene_payload or {}).get("scenePath", "") if scene_ok else final_scene_path
        if playing and final_scene_path == PRIMARY_SCENE_ASSET:
            break
        time.sleep(1)

    return CheckResult(
        "unity_demo_scene_launch",
        "Unity demo scene launch",
        playing and final_scene_path == PRIMARY_SCENE_ASSET,
        f"scene={final_scene_path or '<unknown>'} playing={playing} unitySkillsMode={mode}",
        f"{UNITY_DEMO_MENU} via {UNITY_SKILLS_URL}",
    )


def build_report(args: argparse.Namespace) -> dict[str, Any]:
    checks = []
    checks.extend(quick_checks(args.timeout, args.skip_generated_checks))
    checks.extend(service_checks(args.start_services))
    if args.run_heavy_unity_smoke:
        checks.append(run_heavy_unity_smoke())
    if args.open_unity:
        checks.append(open_unity())
        checks.append(launch_unity_demo_scene(args.timeout))

    manifest = load_json(MANIFEST)
    failed = [check for check in checks if not check.ok]
    operator_script = UNITY_PROJECT / "scripts/operator_alpha_launch.py"
    report = {
        "ok": not failed,
        "projectId": PROJECT_ID,
        "nodeId": manifest.get("nodeId", "hapa-space"),
        "mode": {
            "startServices": args.start_services,
            "openUnity": args.open_unity,
            "runHeavyUnitySmoke": args.run_heavy_unity_smoke,
            "skipGeneratedChecks": args.skip_generated_checks,
        },
        "urls": {
            "board": BOARD_URL,
            "phoneDeck": PHONE_URL,
            "phonePairing": f"{PHONE_URL}pairing",
            "phoneQr": f"{PHONE_URL}pairing-qr.svg",
        },
        "commands": {
            "operatorCheck": f"python3 {operator_script}",
            "operatorLaunch": f"python3 {operator_script} --start-services --open-unity",
            "unityOpen": f"{UNITY_EXECUTABLE} -projectPath {UNITY_PROJECT}",
            "unityMenu": "Hapa > Black Horizon > Launch MVP Demo",
            "unityAutoLaunch": f"{UNITY_DEMO_MENU} through UnitySkills {UNITY_SKILLS_URL}",
            "unityBatchSmoke": (
                f"{UNITY_EXECUTABLE} -batchmode -projectPath {UNITY_PROJECT} "
                "-executeMethod HapaBlackHorizon.EditorVerification.HapaBlackHorizonBatchVerifier.RunRedGreenSceneWiring "
                "-logFile /tmp/hapa_black_horizon_unity_batch.log"
            ),
        },
        "checks": [check.as_dict() for check in checks],
        "summary": {
            "totalChecks": len(checks),
            "passed": len(checks) - len(failed),
            "failed": len(failed),
            "failedIds": [check.id for check in failed],
        },
        "safety": {
            "defaultModeReadOnly": not args.start_services and not args.open_unity and not args.run_heavy_unity_smoke,
            "credentialAccessUsed": False,
            "datasetWritesMade": False,
            "unityPrefabWritesMade": False,
            "unityPersistentSceneWritesMade": False,
            "canonPromotionsMade": False,
            "generatedAssetPromotionsMade": False,
            "destructiveCleanupMade": False,
            "paidExternalActionsMade": False,
        },
    }
    return report


def main() -> int:
    args = parse_args()
    report = build_report(args)
    rendered = json.dumps(report, indent=2, sort_keys=True)
    if args.json:
        args.json.parent.mkdir(parents=True, exist_ok=True)
        args.json.write_text(rendered + "\n", encoding="utf-8")
    print(rendered)
    return 0 if report["ok"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
