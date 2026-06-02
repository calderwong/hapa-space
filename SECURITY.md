# Hapa Space Security

## Sensitive Data And Assets

`hapa-space` is a Unity project for the Hapa Black Horizon MVP. It can include purchased asset-store content, generated Unity data, operator telemetry, screenshots, recordings, scene/prefab changes, board-derived runtime sidecars, and local service bridge details. Treat those as source-controlled only when the project docs or a review task explicitly say they are safe to publish.

## Never Commit

- Credentials, `.env`, local service tokens, API keys, auth headers, or private board/export data.
- Unity `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, memory captures, recordings, or app bundles.
- Generated screenshots/videos/captures that include private desktop, board, chat, or node state.
- Raw imported assets whose license does not permit public redistribution.
- Paid/vendor kit files outside the intentionally licensed Unity project boundary.

## Unity Publication Boundary

GitHub-safe material should be limited to source scripts, scenes/prefabs intended for publication, generated schemas/manifests that are review-approved, docs, tests, and small fixtures. Heavy art, private generated media, local telemetry captures, and transfer bundles belong in `hapa-vault`.

Before publishing a scene or prefab change, confirm:

- The asset path is intended to be source-controlled.
- Any third-party kit license permits the chosen visibility.
- Generated data does not include local absolute paths, private tokens, or private operator notes.
- The related Overwatch card has evidence and rollback notes for authority-crossing actions.

## Verification Gate

```bash
git status --short
git ls-files | grep -Ei '(^|/)(\\.env($|\\.)|\\.node_token$|.*\\.pem$|.*\\.key$|id_rsa|id_ed25519|.*credentials\\.(json|yaml|yml|toml|ini)|.*secrets\\.(json|yaml|yml|toml|ini))'
node $HAPA_COMPILER_WORKSPACE/hapa-overwatch-kanban/bin/overwatch-kanban.mjs smoke hapa-black-horizon-mvp
```

Run the Unity batch smoke from `README.md` before promoting runtime or scene changes.
