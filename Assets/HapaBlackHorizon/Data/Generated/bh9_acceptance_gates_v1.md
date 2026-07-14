# BH9 Acceptance Gates v1

Generated: 2026-06-24T01:34:00Z

## Minimum Scope

- Nine locations represented as Hapa ships or stations.
- At least five demo-polished interiors before final review.
- Phone bridge and desktop/no-phone fallback both work.
- Proof comes from the built macOS standalone app, not Unity Editor play mode.

## Review Labels

- `PASS`: evidence meets the gate and the card can move to done.
- `PROTOTYPE`: functional but visibly rough; acceptable for baseline/spike cards only.
- `NEEDS_LOVE`: mechanical path works, but visual clarity or delight fails.
- `PERF_RISK`: CPU, RSS, build size, or measurement proof is missing or over budget.
- `TRUTH_RISK`: lore/capability claims are unsourced, overstated, or not marked as interpretation.
- `BLOCK`: breaks launch, phone/desktop control, interior swapping, or route completion.

## Required Gates

| Gate | Pass Bar |
| --- | --- |
| Standalone Build Launch | Build succeeds with zero errors; built app launches; player log loads BH9 manifest with 9 nodes. |
| Nine Location First Read | Exterior reset view reads as a designed nine-location showroom, not a debug scene. |
| Interior Polish | Five interiors have readable panels, purposeful lighting, no cropped side panels, and clean enter/look/exit. |
| Phone/Desktop Parity | Phone and desktop can select, enter, look, exit, and recenter; duplicate commands are skipped. |
| Performance Budget | Focused runtime applies 24 fps/vSync off/shadows off; post-route CPU <180%, RSS <3.5G. |
| Lore Truth Labels | Verified facts and presentation interpretation are clearly separated. |
| Human Love Pass | Human can understand and enjoy the premise quickly; no required screenshot has incoherent overlap/cropping. |

## Current Baseline Assessment

Passes now: build launch, phone/desktop parity, performance, lore truth labeling.

Prototype only: nine-location first read and interior polish.

Not ready: final human love pass.

Decision: continue with acceptance gates visible while draining Janus and Overwatch exterior/interior/action cards.
