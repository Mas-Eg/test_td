# Chrono-Loop Bastion — MVP Foundation

Unity 2022.3 LTS / Unity 6, 2D URP. Copy `Assets` into a new 2D URP project.

## Included source foundations
- ScriptableObject definitions for tile, tower, enemy and wave data.
- 12x8 grid model, orthogonal neighbors and synergy evaluation hook.
- Run economy (mana, gold, memory shards) and entropy threshold events.
- Deck draw, five-card hand, play and burn operations.
- Enemy health/armor, tower targeting/upgrades, wave configuration runner.
- Citadel HP, day/night Light2D interpolation, game speed and generic object pool.

## Setup
1. Install Universal RP, TextMeshPro and Input System.
2. Copy `Assets/ChronoLoop` and `Assets/ChronoLoopBastion` into the Unity project.
3. Create assets via `Assets > Create > Chrono Loop`.
4. Add GridSystem, ResourceManager, DeckController, DayNightCycle, CitadelHealth and WaveDirector to scene objects.
5. Assign ScriptableObject assets, prefabs, Light2D and route transforms in Inspector.

## Scope / honest status
This is an architecture and gameplay-code foundation, not a finished playable build. The route in WaveDirector is currently a two-point placeholder. Full road-graph generation, cycle/dead-end validation, card drag-and-drop previews, complete neighbor buff aggregation and tile transformation, barracks squad AI/respawn, rift spawning, boss extraction, meta-progression/save data, full projectile/AOE pooling, damage popups, and production UI remain to be implemented. The generic pool is scaffolding and is not yet wired into enemy/tower lifecycle. GameSpeed currently uses the legacy keyboard API as a temporary pause input; wire Input Actions for production Input System support.

## Recommended build order
1. Road graph and route validation.
2. Reversible synergy modifier aggregation.
3. Drag/drop card UI and placement previews.
4. Pool integration and combat projectiles/AOE.
5. Barracks squad blocker AI.
6. Rift thresholds and elite spawn logic.
7. Boss, extraction/reward settlement and HUD.
8. Outpost progression, persistence, tests and profiling.

Keep gameplay rules in plain C# where possible; MonoBehaviours should coordinate scene objects and presentation.
