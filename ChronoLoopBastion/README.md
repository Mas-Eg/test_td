# Chrono-Loop Bastion — MVP Foundation

Unity 2022.3 LTS / Unity 6. This repository contains a gameplay-code foundation, not a finished playable build.

## Included foundations
- ScriptableObject definitions for tile, tower, enemy and wave data.
- 12x8 XZ grid, orthogonal neighbors and grid placement API.
- Road extension from the current endpoint with orthogonal adjacency and no repeated cells.
- Forest connected-component detection and an Ancient Grove range modifier receiver.
- Run economy, entropy threshold events and five-card deck foundations.
- Enemy health/armor, tower targeting/upgrades, wave configuration runner.
- Citadel HP, day/night Light2D interpolation, game speed and generic object-pool scaffolding.

## Core stabilization on feature/core-refactor
- Replaces legacy UnityEngine.Input keyboard/mouse polling in the ChronoLoop build controller, game speed controller and legacy starter build manager with Input System APIs.
- Validates grid dimensions and endpoint coordinates before creating cells.
- Makes grid coordinate conversion transform-aware and keeps the board on the XZ plane.
- Corrects combat target range measurement to XZ and applies the Ancient Grove range multiplier when a synergy receiver is present.
- Prevents damage from bypassing armor with an unconditional minimum of one damage.

## Setup
1. Use a Unity version compatible with the Input System and Universal RP.
2. Install the Input System package, Universal RP and TextMeshPro as required by the project.
3. Import GLB models into Assets/ChronoLoop/Art/Models with a compatible GLB importer such as glTFast.
4. Generate the board from Chrono-Loop > Generate Grid-Road-Synergy Scene.
5. Assign ScriptableObject assets and combat prefabs in the Inspector.

## Important architecture boundary
There are two grid implementations under different namespaces:
- ChronoLoop.GridSystem — scene-backed XZ board used by GridCell, RoadBuilder and SynergySystem.
- ChronoLoop.Gameplay.GridSystem — data-only card/deck prototype used by the early DeckController.

They do not conflict at the C# type level, but they are not integrated. The card prototype must be migrated to the scene-backed grid before the card UI is considered playable. Avoid adding new gameplay features to the data-only grid.

## Known incomplete systems
The route in WaveDirector is still a two-point placeholder. The current scene generator creates the Grid/Road/Synergy test scene, not the full combat/card scene. Drag-and-drop previews, full synergy aggregation (Ore Vein, Swamp Road, Cemetery at Night), tower-role-specific modifiers, barracks squad AI/respawn, projectile/AOE pooling, enemy registry/spatial targeting, boss extraction, rift spawning, meta progression, save data and production UI remain to be implemented.

## Verification
Changes were reviewed statically through source inspection. Unity Editor compilation and Play Mode tests have not been run in this environment. Open the project in its target Unity version and check the Console for compile errors and missing package references before merging.
