# Chrono-Loop Bastion

Unity project foundation for an isometric hybrid-graphics Tower Defense / Roguelike Deckbuilder / Citadel builder.

## Pinned toolchain
- Unity **2022.3.62f1 LTS**
- URP 14.x / 2D Renderer
- Input System, TextMeshPro, glTFast
- Visual Studio
- Blender and Krita for the hybrid art pipeline

Open this repository root in Unity Hub. The project assets are under `Assets/`; packages and editor version are pinned in `Packages/manifest.json` and `ProjectSettings/ProjectVersion.txt`.

## Create the MVP test scene
1. Open the repository root in Unity 2022.3.62f1 and wait for Package Manager resolution.
2. In **Edit → Project Settings → Player**, set **Active Input Handling** to **Input System Package (New)** or **Both**, then restart the Editor if prompted.
3. In **Project Settings → Graphics** (and Quality), assign `Assets/Settings/UniversalRP.asset` as the Scriptable Render Pipeline Asset.
4. Wait for the GLB models under `Assets/ChronoLoop/Art/Models` to import.
5. Choose **Chrono-Loop → Build MVP Test Scene**.
6. Open `Assets/ChronoLoop/Scenes/ChronoLoop_MVP.unity` and press Play.

## Controls
- **1–5** — build mode: road, forest, rock, tower, erase.
- **C** — toggle card mode.
- **1–5 in card mode** — select a card in hand.
- **Mouse click** — build on a cell or play the selected card.
- **R** — start the next time loop after a run ends.
- **Space** — pause/resume.
- Build a continuous road from the left spawn to the Citadel. The first wave begins after the route is complete.

## Included foundation
- Single authoritative 12×8 XZ grid and orthogonal RoadBuilder.
- Data-driven road/terrain cards, draw/hand/discard piles and mana economy.
- Ancient Grove forest synergy and tower range bonus.
- Data-driven tower/enemy definitions and sample wave.
- Route-following enemies, Citadel health, tower targeting and upgrades.
- Repeatable time loops: after a run, press R to rebuild the field, reset the run deck/resources and retain world memory, lore, chapter flags and Citadel shards.
- Road construction increases entropy; day/night lighting and pause controls are active in the sample scene.
- Time-loop progression, entropy, persistent world memory and JSON saves.
- Data-driven narrative events, five chapter definitions and three endings.
- Citadel buildings and persistent upgrade currency.
- Temporary debug HUD for MVP validation.

## Limitations
This is a foundation and test slice, not a finished commercial game. Production UI, all five era content, full boss phase logic, projectiles/AOE, barracks AI, advanced enemy behavior, audio, polish and localization remain future work. Static repository edits cannot replace Unity Editor compilation and Play Mode testing; those must be run locally.
