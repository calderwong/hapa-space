# Hapa Space Publication Boundary

Last reviewed: `2026-06-02T05:37:56Z`

This repo is the source boundary for the Hapa Black Horizon Unity app. It should stay small enough for public Git review while remaining understandable to humans and AI agents.

## Git-Owned Material

- Hapa-owned Unity scripts, tests, scenes, prefabs, materials, `.meta` files, and project settings needed to open the prototype.
- Docs, node manifests, feature/API parity maps, and security notes.
- Lightweight generated JSON contracts that are already redacted and path-tokenized for review.
- JSON schemas and tiny fixtures used by first-party EditMode tests.

## Companion/Vault Material

- Purchased/vendor kit source assets under `Assets/Creepy_Cat`.
- Screenshots, videos, recordings, captures, app bundles, and memory dumps.
- Raw generated data exports that include private absolute paths, local board paths, credentials, private operator notes, or DB-derived payloads.
- Heavy transfer bundles prepared for Hypercore or other local-first asset transfer.

Use `$HAPA_VAULT_ROOT` for the companion asset location and `$HAPA_COMPILER_WORKSPACE` for the local Black Horizon compiler/board workspace.

## Runtime Path Hints

Portable docs and manifests use tokens instead of private machine paths:

| Token | Meaning |
| --- | --- |
| `$HAPA_SPACE_ROOT` | This Unity project root. |
| `$HAPA_COMPILER_WORKSPACE` | Local Black Horizon compiler, phone bridge, and Overwatch workspace. |
| `$HAPA_OVERWATCH_KANBAN_ROOT` | Local Overwatch Kanban repo/root. |
| `$HAPA_DESKTOP_ROOT` | Local Hapa desktop/repo root collection. |
| `$HAPA_VAULT_ROOT` | Private companion asset and generated-artifact root. |
| `$CODEX_HOME` | Local Codex configuration root. |

`scripts/operator_alpha_launch.py` resolves the project from `HAPA_SPACE_ROOT` or its own location. `OverwatchEventLogLoader` resolves `$HAPA_OVERWATCH_KANBAN_ROOT` or `HAPA_BLACK_HORIZON_EVENT_LOG` when local board event replay is needed.

## Reviewed source packages

The public `source/arena-client-20261130` branch at `40402ac` carries the
Arena Client and wire contracts. The native feature checkpoint `b242338`
also has source packages in local custody:

| Package | Source commit | Verification |
| --- | --- | --- |
| Arena runtime, Editor and test source | `30563a2` | All seven assemblies compiled |
| Black Horizon runtime, Editor and test source | `8bf8a5d` | All three source groups compiled |
| Black Horizon authored JSON schemas | `6906c5a` | Changed JSON parsed and source scan passed |

Use the local repository onboarding handoff to recover the corresponding
Git bundles and exact Second Brain guide receipts. The three packages
remain candidates. Keep generated project data, companion assets and
operator artifacts in the owning checkout. Resolve scene and package
references there before claiming a usable Unity project or runtime acceptance.

## Pre-Publish Gate

Before pushing or assembling this repo into the Hapa source package:

```bash
git status --short --ignored
python3 -m py_compile scripts/operator_alpha_launch.py
python3 -m json.tool hapa.manifest.json >/tmp/hapa_space_manifest_pretty.json
rg -n '/U[s]ers/|file:///U[s]ers/|BEGIN (RSA|OPENSSH|PRIVATE)|Authorization: Bearer|api[_-]?key|\\.env' README.md AGENTS.md SECURITY.md TESTING.md docs hapa.manifest.json scripts Assets/HapaBlackHorizon
```

Run Unity EditMode or batch smoke checks when Unity is available and the local generated-data workspace has been restored.
