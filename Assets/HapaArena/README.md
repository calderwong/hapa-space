# Hapa Arena Unity Presentation Boundary

`Assets/HapaArena` is the named Unity client boundary for Black Horizon: Stem Fleet Arena.

## Authority

- The headless `hapa-arena-node` owns authoritative rules, state transitions, events, scoring, replays, and Why evidence.
- Unity consumes pinned contracts, snapshots, and events. It presents them; it does not decide match truth.
- Canonical Hapa Cards remain source records. Arena projections are versioned child/sidecar records.

## Legacy isolation

- `Assets/HapaBlackHorizon` remains the existing Black Horizon MVP and regression source.
- Hapa Arena code must not silently take ownership of `HapaBlackHorizonFleetMVP.unity`, `PlayableMatchLoopV3Controller`, or legacy fleet bootstrap behavior.
- Integration with legacy presentation is explicit through adapters and separately reviewed scene composition.
- Existing modified and untracked Black Horizon assets are preserved until their owners reconcile them.

## Module layout

- `Contracts/` contains generated transport DTOs and has no Unity dependency.
- `Client/` contains pure event/order ports and read-model projection state.
- `Content/` contains authored static presentation mappings only.
- `Presentation/` contains thin Unity composition and view bridges.
- `Editor/` contains scene creation and validation support only.
- `Tests/EditMode` and `Tests/PlayMode` own separate test assemblies.

## Dependency direction

`Hapa.Arena.Editor -> Hapa.Arena.Presentation -> Hapa.Arena.Client -> Hapa.Arena.Contracts`

`Hapa.Arena.Presentation -> Hapa.Arena.Content -> Hapa.Arena.Contracts`

The runtime assembly must not reference legacy Black Horizon runtime assemblies unless a recorded architecture decision introduces a narrow adapter. No Arena assembly may contain server authority, balance constants, arbitrary Card execution, secret access, repository mutation, or canon promotion.
