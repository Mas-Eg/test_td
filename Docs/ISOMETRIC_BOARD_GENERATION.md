# Isometric board generation

This branch contains a visual/runtime improvement to the existing MVP grid. It does not alter the logical grid coordinates, Manhattan adjacency, road path representation, combat systems, or the main branch.

## Implemented

- Every cell receives a procedural, full-footprint ground slab. The slab is generated from a unit square mesh and scaled to the configured cell size; imported GLB mesh bounds no longer determine the dimensions of the playable ground.
- Ground, road, and swamp surfaces use the shared URP role materials from `ModelMaterialBinder`. Road and swamp overlays sit above the persistent grass base, so changing a cell never exposes gaps between neighboring cells.
- Trees, rocks, and towers remain separate 3D content objects and are fitted to their cell footprint, then grounded using their combined renderer bounds.
- The Citadel is no longer treated as a flat ground tile. It is fitted as a 3D structure with a larger footprint and a controlled maximum height.
- The isometric camera keeps the existing 45-degree yaw / 35.264-degree pitch and calculates orthographic zoom from the projected board corners and current Game-view aspect ratio.
- The existing deterministic spawn-to-Citadel route and environment reservation rules are retained.

## Coordinate and rendering model

The gameplay grid remains an orthogonal XZ grid. The camera projection turns the square cell footprints into the familiar isometric diamond presentation. This keeps pathfinding, Manhattan neighbor checks, clicking, and world-to-cell conversion consistent with the current gameplay code.

Each cell owns a permanent ground surface and at most one content overlay. Roads are surface overlays rather than replacements for the underlying ground. 3D scenery uses the normal depth buffer; no 2D Y-sort workaround is applied to the 3D GLB scene.

## Unity validation

1. Open the project in Unity 6.3 LTS and wait for script compilation.
2. Run **Chrono-Loop → Build MVP Test Scene**.
3. Open `Assets/ChronoLoop/Scenes/ChronoLoop_MVP.unity` and enter Play Mode.
4. Confirm the ground forms one continuous board with no thin strips or holes.
5. Confirm the road is continuous from spawn to the Citadel and is drawn above the ground.
6. Confirm the Citadel is visibly upright, grounded on its endpoint cell, and does not replace or flatten the board.
7. Check tree/rock/tower placement and camera framing at both wide and tall Game-view aspect ratios.
8. Verify that clicking cells and building a road still use the original grid coordinates.

GitHub-side static inspection cannot replace Unity import/render validation. GLB importer behavior, URP material availability, lighting, and final visual acceptance must be checked in the Unity Editor.
