# Hapa Design Audit — Stem Fleet Arena Foundation AA Visuals (2026-07-11)

Auditor: Codex · Standard: HAPA_DESIGN_SYSTEM.md v1.3 · Scope: Unity Foundation Muster, match HUD, battlefield, reveal, maximum-density, Why, accessibility, and replay surfaces.

Entry files:

- `Assets/HapaArena/Editor/HapaArenaGreyboxBuilder.cs`
- `Assets/HapaArena/Presentation/ArenaGreyboxMatchPresenter.cs`
- `Assets/HapaArena/Presentation/ArenaMusterPanel.cs`
- `Assets/HapaArena/Presentation/ArenaPlanningPanel.cs`
- `Assets/HapaArena/Presentation/ArenaGameFeelPanel.cs`

## Scorecard

| Surface | A Tokens & Identity | B Cards & Components | C Motion | D Operator Functionality | E Protocol Gates | Total | Grade |
|---|---:|---:|---:|---:|---:|---:|---|
| Foundation Unity client | 1 | 0 | 1 | 1 | 2 | 5/10 | C |

## What already works

- Deep neutral base, cyan/magenta team contrast, gold objective language, and a functional operator-first first screen.
- Keyboard and pointer controls, explicit planning/lock/reveal/replay states, inspectable Why, reduced-motion/mute proof, and authority agreement.
- Simulation remains external; the client does not invent scores, outcomes, emotion, canon, or hidden information.

## Findings

### P0 — Readability and accessibility

- Final and maximum-density states clip or obscure critical score, resource, planning, replay, and Why text. The fixed coordinates share one canvas without protected HUD regions. Evidence: `outputs/unity-greybox/unity-greybox-final.png`, `outputs/unity-greybox/unity-gamefeel-max-density.png`; builder layout begins at `HapaArenaGreyboxBuilder.cs:68`.
- Legacy bold text at small sizes produces soft, crowded readouts and weak hierarchy at 1600×900. Evidence: `HapaArenaGreyboxBuilder.cs:174-181` and all five audit captures.

### P1 — Identity, fantasy, and visual language

- Avatars and civilization Ships are geometric primitives, so role, sponsor, lineage, ship class, colossal scale, and emotional continuity are not readable. Evidence: `ArenaGreyboxMatchPresenter.cs:122-143`; `outputs/unity-greybox/unity-greybox-midmatch.png`.
- Muster renders five empty navy rectangles with centered labels rather than Hapa Cards. There is no art/sigil zone, state light, loadout anatomy, Ship relationship, visible provision curve, or selected-card detail surface. Evidence: `outputs/unity-greybox/unity-muster-ready.png`; `HapaArenaGreyboxBuilder.cs:104-116`.
- Three Fronts are undifferentiated slabs. Forge, Artifact, and Archive do not have distinct architecture, navigation landmarks, resource language, or objective silhouettes. Evidence: `ArenaGreyboxMatchPresenter.cs:122-130`.
- Current color assignments collide semantically: gold is both resource/objective language and a broad team/Ship color, while shape/icon/text redundancy is incomplete.
- The giant-Avatar/drone-capital-Ship fantasy is asserted in copy but not compositionally proven through environment scale cues, camera, atmospheric perspective, or Ship detail.

### P2 — Motion, feedback, and interaction clarity

- Replay frames snap to their next transforms. The intended anticipation → simultaneous resolve → impact → consequence rhythm is labeled but not consistently animated.
- Formation changes do not visibly recompose Wings with authored paths, spacing, sponsor link, or arrival/hold/recall choreography.
- Movement/target lines are thin and visually similar; range, path, target area, timing band, uncertainty, collision, interrupt, and fallback need distinct grammars.
- No world-space nameplate/status stack communicates Avatar, role, Ship sponsor, formation, integrity, cooldown, or disabled/recall state.
- Camera remains a single static overview. It lacks operator zoom/focus, Front framing, turning-point emphasis, sponsor/Ship intimacy, and reduced-motion alternatives.
- Materials are flat URP Lit colors with minimal surface response. No dedicated trim/emission/material library, global Volume, restrained bloom, ACES grade, atmosphere, decals, or contact-lighting pass is active.
- UI is a field of independent texts/buttons rather than protected top bar, planning rail, battlefield viewport, resident Why inspector, and replay transport.

### P3 — AA production polish

- Add event-bound VFX grammar: deploy, move, impact, shield, repair, scan, jam, disable, recall, return, objective capture, Orbit win, Core breach.
- Add audio/visual/haptic timing matrix, mix ducking, screen-reader/caption-safe event emphasis, and fatigue budgets.
- Add environment kit, sky/Artifact backdrop, Front-specific ambience, silhouettes, surface decals, and transition states.
- Add screenshot-diff, contrast, safe-zone, maximum-density, performance, and reduced-motion visual regression gates.

## AA design principles

1. **Read the match at three distances:** silhouette across the room; Front/intent at normal view; exact cause in the resident inspector.
2. **Identity before spectacle:** a Ship must be nameable by silhouette and behavior before it receives bloom or particles.
3. **One semantic channel per job:** hue identifies category/team; shape identifies role/state; motion identifies verb; intensity identifies urgency.
4. **Cinematic presentation cannot outrank legal state:** paths, target areas, timing bands, score, and Why remain above effects.
5. **Protected screen regions:** top status, left planning, center battlefield, right Why, bottom replay never compete for the same pixels.
6. **Event-derived motion only:** animation begins from recorded presentation events and may compress or skip without changing result order.
7. **Formation is composition:** every Formation must be recognizable from spacing and behavior, not a text label or numeric bonus.
8. **Ships are cared-for partners:** distress, recall, repair, and return show continuity without inventing emotion or civilian harm.
9. **AA means authored density:** polish comes from coherent asset families, material hierarchy, animation timing, and information architecture—not glow quantity.
10. **Quality ladders preserve truth:** Low/Accessible reduces shadows, particles, animation density, and post; never silhouettes, telegraphs, captions, score, Why, or authority.

## Recommended sequence

1. Freeze visual tokens, protected HUD regions, role/Front/formation grammar, and quality budgets.
2. Build one AA reference slice: Muster → one Pulse → turning point → Why → replay, with two Avatars and four Ships at authored quality.
3. Validate readability/accessibility/performance before scaling the asset family to 15 Avatars and 30 Ships.
4. Complete environment, camera, VFX, animation, audio synchronization, onboarding, and release regression passes.

## Human evidence boundary

This is an expert visual/architecture audit based on captures and source inspection. First-time comprehension, emotional attachment, delight, motion comfort, disability-cohort usability, and target-hardware performance after AA upgrades remain `NOT_OBSERVED` until measured.
