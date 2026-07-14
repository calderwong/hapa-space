# Stem Fleet Arena — Foundation AA Visual and Motion Contract v1

Status: frozen Foundation contract
Date: 2026-07-11
Owner: Hapa Arena + Design Guild
Canonical design parent: Hapa Neoblade / NeonBlade Operator v1.3
Machine contract: `foundation-aa-visual-motion-contract-v1.json`

## 1. Purpose and authority

This contract governs every Foundation Season renderer, asset, animation, VFX treatment, camera behavior, UI surface, capture fixture, and quality tier. It owns presentation semantics, not match truth.

The deterministic Arena state and event stream remain authoritative. Presentation may interpolate, emphasize, summarize, or skip. It may never reorder, invent, suppress, or mutate authoritative outcomes. When presentation and state disagree, state wins and the renderer must expose a recoverable error.

## 2. Lovable experience promise

At tactical overview, a player must be able to answer these questions without opening a manual:

1. Which team owns each Avatar and Ship?
2. Which Front and objective are currently threatened?
3. What is previewed, privately drafted, publicly intended, locked, resolving, and complete?
4. Which resource is constraining an action and what will fail?
5. Why did a movement, Skill, Ship choice, score, or recovery resolve that way?
6. Which Ship belongs to which sponsoring Avatar?
7. Where can the player act next?

Spectacle is successful only when those answers become easier and the Avatar/Stem relationship feels more meaningful.

## 3. Visual channel ownership

| Channel | Owns | Must never imply |
| --- | --- | --- |
| Geometry and position | occupancy, range, Front, facing, formation, objective bounds | hidden intent or unconfirmed outcome |
| Shape and line style | actor class, telegraph kind, state family | team identity by itself |
| Hue | record/system identity and team/front reinforcement | sole status or accessibility meaning |
| Motion | active verb, urgency, transition, relationship beat | authoritative ordering not present in events |
| Intensity | immediate priority and danger | rarity or permanent power |
| Text and icon | exact state, value, source, recovery, explanation | unsupported canon claims |
| Audio | attention, rhythm, weight, confirmation | information unavailable visually |

All critical states require at least two non-color channels. P0 danger, resource failure, lock, disable, and scoring outcomes require three.

## 4. Render layers and occlusion order

Back to front:

0. `BACKGROUND`: sky, horizon, distant civilization, noninteractive ambience.
1. `TERRAIN`: Front shells, rotation corridors, boundaries, quiet zones.
2. `OBJECTIVES`: objectives, Guardposts, Core, resource sites.
3. `ACTORS`: Avatars and Ship Wings.
4. `STATE`: health, selection, sponsor link, formation, status anchors.
5. `INTENT`: public intent, own-seat preview, target and path geometry.
6. `CONSEQUENCE`: hit, disable, recall, repair, capture, score delta.
7. `OPERATOR_UI`: HUD, inspector, modal, captions, settings.

Higher layers may occlude lower layers only inside their allocated contrast envelope. No decorative effect may cross layers 4–7 at greater opacity than a critical telegraph. UI panels may cover battlefield only in explicit planning/inspection modes; overview always retains a clear tactical center.

## 5. Semantic color contract

Canonical Neoblade tokens are inherited exactly where applicable:

- Canvas `#02040a`; raised surface `#09111f`; primary ink `#f8f3e7`; muted ink `#aeb9ca`.
- Protocol/live cyan `#00f3ff`; Avatar magenta `#ff00ff`; Skill/healthy green `#39ff14`; resource gold `#f6c96d`; agent/memory violet `#9d74ff`; node/truth blue `#4facfe`; danger red `#ff4d6d`; lore rose `#ff6d9a`.

Arena overlays add these scoped semantics:

- Team A uses cyan plus left-chevron/continuous-line grammar.
- Team B uses magenta-red plus right-chevron/dashed-line grammar.
- Forge uses orange plus angular/vent geometry.
- Artifact uses violet plus radial/concentric geometry.
- Archive uses cyan-blue plus layered/stack geometry.
- Preview uses low-opacity dotted geometry.
- Public intent uses medium-opacity segmented geometry.
- Locked action uses solid high-contrast geometry with lock icon and text.
- Resolved consequence uses a single bounded flash followed by a stable state marker.

Team, Front, card type, resource, status, and rarity colors never substitute for one another. Rarity cannot determine combat intensity.

## 6. Contrast and density budgets

### 6.1 Contrast envelopes

- Selected actor: strongest persistent actor outline in its local region.
- Hostile P0 danger: strongest temporary battlefield contrast.
- Objective: stable mid-high contrast; dims locally during critical telegraphs.
- Environment: never brighter than an unselected actor.
- Decorative ambience: never brighter than terrain boundaries.
- Text: WCAG AA minimum; critical labels target 7:1 where practical.

### 6.2 Maximum-density policy

The Foundation maximum fixture is 10 Avatars, 20 manifested Ships, 3 Fronts, 10 paths, 10 target areas, 4 resource states, 3 score readouts, and one open inspector.

Per Front at overview:

- At most 2 high-salience animated effects.
- At most 4 medium-salience state effects.
- Additional effects collapse to contour, icon, event marker, and count.
- Sponsor links render only for selected, threatened, disabled, or inspected Wings.
- Nonselected health/status anchors collapse to one state light plus critical exception icons.
- Repeated impacts aggregate within 180 ms into one readable event.

Overflow is a deterministic presentation rule and must produce the same summary for the same event set.

## 7. Silhouette requirements

### 7.1 Avatars

- Vanguard: wide, forward mass, shield/crest profile.
- Controller: tall, radial/halo profile.
- Support: protective lateral wings or shelter profile.
- Carry: narrow, directional weapon/spine profile.
- Roamer: compact, asymmetric, motion-ready profile.

At overview zoom, role, team, facing, selected state, disabled state, and sponsor socket must remain readable. Proxies and final assets use the same hierarchy: root, presentation pivot, body, identity core, state anchor, sponsor anchor, VFX sockets, audio anchor, selection/threat base.

### 7.2 Ships

- Escort: compact forward motion and local autonomy.
- Specialist: recognizable functional module and side-oriented tool silhouette.
- Capital: larger span, slower visual cadence, signature sponsor relationship.

Ship role and formation must read before labels. A Ship manifestation may be disabled, recalled, repaired, or remanifested; presentation must never imply civilian death or destruction of the source civilization vessel unless canon explicitly authorizes that claim.

## 8. Camera grammar

### 8.1 Required rigs

- `TACTICAL_OVERVIEW`: all Front relationships and rotation corridors visible.
- `FRONT_FOCUS`: one Front plus both adjacent rotation exits visible.
- `ACTOR_INSPECT`: selected Avatar, sponsor Wing, immediate threat and objective visible.
- `REVEAL`: event-aware framing that never hides a simultaneous critical event.
- `MUSTER`: five Card stations and forecast visible without scrolling.
- `DEBRIEF`: turning point, evidence, Return Lesson, and quick rematch visible.

### 8.2 Rules

- User control wins immediately over automatic direction.
- The director cannot cut more than once per 1.2 seconds during resolution.
- A camera move cannot cross the tactical orientation axis without an establishing transition.
- Screen shake is local, bounded, optional, and never affects UI.
- P0 action targeting remains visible in every camera mode.
- Reduced-motion mode uses cuts or short eased translations only; no shake, roll, orbit, or forced zoom.
- Skipping choreography lands on the exact stable authoritative result.

## 9. Motion grammar

| Verb | Foundation treatment | Duration | Reduced-motion fallback |
| --- | --- | ---: | --- |
| Hover | border/intensity change, no layout shift | 180 ms | instant border |
| Select | ring + core emphasis | 240 ms | static ring |
| Commit | line resolves from segmented to solid + lock mark | 280 ms | line/style swap |
| Launch | sponsor-to-formation path with controlled ease | 550 ms | start/end dissolve |
| Move | event-timed interpolation along authoritative path | configurable | stepped position |
| Attack | anticipation, action, consequence | 420–700 ms | target marker + consequence |
| Interrupt | concise snap and causal icon | 180–260 ms | causal icon |
| Disable | loss of thrust, contour change, distress state | 450 ms | static distress contour |
| Recall | traceable return path, never disappearance-only | 550 ms | endpoint transfer marker |
| Repair/return | stable reconstruction and sponsor acknowledgment | 550–700 ms | state change + caption |
| Score | contribution delta, Front result, decisive cause | 400–650 ms | static delta stack |
| Triumph | one gold burst, finite | ≤700 ms | gold frame |

Animation follows event time, is skippable, speed-adjustable, and cannot hold input after authority is ready. Idle loops use phase variation, run slowly, and stop outside relevance range.

## 10. VFX contract

Every gameplay VFX declares:

- source event and event ID;
- semantic family;
- render layer;
- start, peak, stable-end, and disposal time;
- maximum concurrent instances;
- pooling policy;
- contrast envelope;
- low-effects and zero-particle fallback;
- whether it is critical, explanatory, relational, or decorative.

Critical telegraphs use geometry/decals/lines and never particles alone. Transparent overdraw is bounded. No gameplay VFX is unbounded, nondeterministically seeded, or allowed to alter physics, colliders, navigation, targeting, scoring, or event order.

## 11. UI safe zones and hierarchy

At 16:9 Foundation layout:

- Top ribbon: match phase, Orbit/Pulse, Front scores, four resources.
- Left rail: own-seat intent, exact order, cost preview, lock and recovery actions.
- Right rail: resident Why/inspect detail with selected source and causal chain.
- Bottom transport: reveal/replay phase, captions, play/pause/step/speed.
- Center: protected tactical viewport; no persistent panel may cover its central 45% width.

Panels collapse before overlapping the tactical center. At narrower layouts, the inspector becomes a drawer and selection explicitly reveals it. Selection-to-detail visibility is mandatory. Controls are at least 38 px, keyboard/controller focus is visible, and all long operations expose working/success/error states.

## 12. Asset quality tiers

### PLAYABLE

Canonical Card face, stable portrait/sigil, unique labeled silhouette, role/team identity, required Skill/Protocol icons, state anchors, provenance, and fallback-safe presentation.

### EXPRESSIVE

Full-body or production proxy, locomotion, basic action, Skill hooks, disable/recall, sponsor interaction, voice/sound identity, and readable formation behavior.

### LOVABLE

Signature entrance, Ultimate sequence, relationship line/beat, emotional Ship response, victory/defeat closure, musical motif, inspectable lore vignette, final material/VFX treatment, and complete accessibility fallbacks.

### BLOCKED

Missing source identity, rights/consent uncertainty, silent substitution, malformed Card reference, unavailable required gameplay cue, or unreviewed unsafe asset.

Published Foundation content cannot contain unlabeled primitives, blank cards, debug text, silent identity substitution, or generated imagery presented as canon.

## 13. Accessibility contract

- Critical state uses shape/icon/text plus optional color/audio.
- High-contrast, color-vision-safe, reduced-motion, reduced-effects, animation-speed, subtitles/captions, scalable text, keyboard, and controller paths are first-class modes.
- Photosensitivity: no more than three flashes per second; high-area luminance pulses are forbidden.
- Reduced motion is behaviorally complete, not merely slower.
- Reduced effects preserves all target, range, timing, collision, lock, resource, and score information.
- Captions name speaker/source and important non-speech gameplay audio.

## 14. Performance contract

Presentation declares budgets per target tier for CPU frame time, GPU frame time, batches, triangles, animation rigs, UI rebuilds, transparent overdraw, VFX instances, memory, and load time.

- Pool repeating effects and transient markers.
- Share material instances unless state requires a property block.
- LOD by information importance, not distance alone.
- Quality tiers may reduce particles, shadows, reflections, post effects, environment motion, and secondary animation.
- Quality tiers may not remove tactical information, source/provenance, captions, input feedback, or Why evidence.
- Maximum-density and reduced-effects fixtures are release gates.

## 15. Forbidden patterns

- Color-only status, team, danger, or resource communication.
- Bloomed text, illegible holograms, or environment brighter than actors.
- Camera spectacle that hides objectives, telegraphs, or simultaneous critical events.
- Random effect timing that changes replay interpretation.
- Gameplay logic in animation callbacks, renderer scripts, Timeline, VFX Graph, or camera state.
- Blank Card placeholders or unrelated identity substitution.
- Unbounded particles, coroutines, tweens, materials, audio voices, or idle loops.
- Permanent screen-space clutter for transient information.
- Hidden inspector updates after selection.
- Damage/death language for recalled manifestations without canonical authorization.
- Rarity, biography completeness, or asset richness expressed as raw competitive power.

## 16. Review and evidence gates

Each visual task must provide:

1. Before/after capture at the pinned 1600×900 fixture.
2. Maximum-density capture.
3. Reduced-motion/effects capture when relevant.
4. Automated validation for deterministic bindings and safe fallbacks.
5. Performance delta or explicit deferral to the performance gate.
6. Canonical Card/source IDs for embodied content.
7. Known limitations and claims explicitly NOT_OBSERVED.

The AA reference slice must pass this contract before 15-Avatar, 30-Ship, or three-Front content scaling begins. Release candidate status additionally requires accessibility certification, performance certification, deterministic visual regression, content polish audit, and human comprehension/delight evidence.
