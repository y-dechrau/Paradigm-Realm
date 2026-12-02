# Twelve terrain-specific gateways: handover, 1 Dec 2026

Owner brief: `Claude-Gateway-Prompt.md` in this folder (with the archive's panels in `Gateways/`). Implemented in the 0.28 Unity project, save version 47. Not hand-played.

## What changed

- **One rule** decides whether a design may stand on a tile, facing an edge: `World.DesignFits(design, tile, facing)` in `Scripts/GateSites.cs`. Generation, the valley demonstration, the screenshot run, the checks, save migration and terrain edits all go through it.
- **Placement** (`Realms.PlaceGateways`): both ends of a gateway must have at least one fitting design (`GateSiteFits`). It keeps the old spacing rules: 10 tiles between home gates, 8 from any Settler start, never on a river, village, ruin or resource.
  - **Home end:** with no eligible home tile, the world gets no home gate, as when land ran out before. This is recorded in `World.gateShortfall`.
  - **Far end:** if nothing eligible is found, the far end uses the world's recovery and becomes a jungle clearing (grass ringed by jungle), so it always fits the Jungle Blades.
  - **Choosing a design:** where several fit, it is picked from the world seed and the tile alone (`ChooseSite`, `SiteHash`), so the same seed gives the same places, designs and facings.
- **Saved data:** each end's design and facing are in `World.gateSites` (cell, design, facing).
  - **Older saves (46 and before):** `UpgradeSave` calls `ResolveGateSites(true)`. It tries the gate's own coordinate first. If nothing fits there, it moves the end to the nearest free tile of its own world within 6 tiles that does fit (ties broken by the seed hash). If no such tile exists, it lists the end in `World.unresolvedGates`, keeps the save, and draws the plain fallback gateway.
  - **Repeated loads:** saved sites are never chosen again.
- **Moving a gate end** (`MoveGateEnd`) updates everything that names its cell or its pair in one step:
  - `gateLink` on both ends, and units standing on the gate;
  - `openedGates`, `gateStates`, `gateStudies`, `Colony.gate`;
  - `gatesFound`, `gateHints`, agreements and requests.
  - It also clears the cached gate list and passage keys.
- **Terrain that changes later:** two things can change terrain during play.
  - Workers clearing forest (`JobReason` refuses it with a reason; completion checks again).
  - The rift's landing (`ShapeLanding`).
  - Both now ask `TerrainEditAllowed`, which refuses any edit that would make a nearby site stop fitting.
- **Gameplay is unchanged.** The interaction tile is always passable land, so units, AI errands, travel (`GatewayTravel`), discovery, study, activation costs (`GateNeed` still reads the gameplay `GateStyle`), seals and fog rules work as before. A homeworld campaign never has to touch gateways.

## Terrain-ID mapping (from `World.TerrainNames`)

0 Grassland, 1 Forest, 2 Hills, 3 Desert, 4 Ocean, 5 Mountains, 6 Lake, 7 River, 8 Arctic tundra, 9 Bog, 10 Desolate wasteland, 11 Jungle, 12 Coral reef, 13 Arctic forest, 14 Ice sheet, 15 Glacier, 16 Savanna, 17 Volcanic terrain, 18 Rocky coastline, 19 Mangrove, 20 Dry steppe. Hill woods are `Tile.woods` (1 forest, 2 jungle) on Hills. Rivers are whole tiles (7), and hex edges are 0 E, 1 SE, 2 SW, 3 W, 4 NW, 5 NE.

"Land" below means a gate tile a land unit can stand on: not 4, 5, 6, 12, 14 or 15, and not a river (7).

| Design | Rule |
|---|---|
| 01 Broken Arch, 07 Old Shaft | Forest (1) with at least 2 Forest neighbours. Jungle, arctic forest and mangrove are not temperate. |
| 02 Sunken Steps | Hills (2) without hill woods, with a flat grassy neighbour (0, 16 or 20) for the visible slope, and no desert, tundra, waste or ice neighbour (3, 8, 10, 14, 15). |
| 09 Unsealed Barrow | Hills without hill woods, with at least 3 neighbours that are grassland, hills, savanna or steppe (0, 2, 16, 20), and the same harsh-land exclusion. |
| 03 Mountain Shutter | Open land (not wooded terrain, no hill woods) with Mountains (5) on the NW or NE edge. The art leans onto that face. |
| 12 Weightless Seal | The same, with Mountains on both the NW and the NE edge (a sheer face). |
| 04 Broken Ring | Desolate wasteland (10) or Dry steppe (20). |
| 11 Deep Lift | Wasteland or Dry steppe with a rocky neighbour (2, 5, 10 or 17). |
| 08 Buried Frames | Desert (3) with at least 2 Desert neighbours. |
| 05 Jungle Blades | Jungle (11) with at least 3 jungle or mangrove (11, 19) neighbours, or a Grassland clearing ringed by at least 4. |
| 06 Shoreline Iris | Changed 2 Dec 2026 (owner request): it stands in the water. An Ocean (4) or Lake (6) tile becomes land a unit can stand on, drawn as that water (`GateSite.sea`, `World.ShownTerrain`, save version 48). Either out at sea (six water neighbours) or a spit (five water neighbours and one of land a unit can stand on). No facing. New maps offer out-at-sea sites only on the home world, within 3 tiles of land, one water tile in four; beyond a gate only spits, since no ship crosses a gateway. Rivals do not ferry units to a gate out at sea. An Iris from an older save (on a shore tile) is sited again on loading. |
| 10 Drowned Passage | Hills (2) or Rocky coastline (18) with a River (7) tile on the E, SE, SW or W edge. Mirrored for SW and W. A lake does not count. |

Plain Grassland, Savanna, Bog, Tundra, Arctic forest, Mangrove, Volcanic terrain and the Coral reef host no design of their own. Bog and grassland can still host the Iris beside a lake or sea, and grassland the Jungle clearing.

## Art

`Resources/Gates/gate-NN-dormant`, `-active` and `-glow` are cut by `gate_cut.py` (this folder) from the same box of each dormant and active panel:
- a soft superelliptic edge;
- the baked warrior painted out where a box caught it (11 Deep Lift);
- the glow is the active picture only where it differs from the dormant one, so it covers the aperture alone (15 to 52% of the cut).

The ground point of each cut is in `gate_meta.json` and in `GateArt.GateAnchorX/Y`. Both states share one rectangle (`GateSiteRect`), so opening never moves or enlarges a site. Leaning designs are drawn after the mist and the land they lean over (`DrawLateGates`).
- **When open and in sight:** the glow breathes at 18 to 50% alpha on its own beat.
- **Out of sight:** the gate is dimmed and the glow is never drawn.
- **Waking gate** (your people working on it): its glow fades in faintly.

The whole panels (`gate-NN-panel-dormant/active`) illustrate the discovery screen and the gate panels; they are never tile sprites. The old nine-style art (`Sprites/gate-sealed/open-0..8`, `Visuals/gate-scene-0..8`) is out of the build, kept unchanged in `Design/Gateway-Art-Retired-2026-12-01`. Notes and screens name a gate by its design (`GateDisplayName`).

## Checks and results (1 Dec 2026)

`Unity.exe -batchmode -executeMethod RealmTools.Checks` passes. `ContentChecks` runs `GateSiteChecks`:

- **Positive and negative cases on real tiles:**
  - plain grass versus grassy hills;
  - a hill beside desert;
  - forest versus jungle;
  - sandy desert versus stony waste;
  - a hill by a river versus by a lake;
  - inland rock under one mountain versus two;
  - a lake on the west versus the east edge (mirrored);
  - sea on the south-west;
  - deep open water touching land at one point;
  - rocky-coast cliffs;
  - water and mountain tiles never being gate tiles.
- **Terrain edits:** an edit that would spoil a site is refused, an edit elsewhere is allowed, and the worker is told why.
- **Seeded maps:** three seeded hex maps (811, 2207, 4413). Every committed end fits its design, stands on land, and is linked both ways. Each world has a home gate or a recorded shortfall, and repeating a seed gives identical sites.
- **Saving:** a save round trip keeps every site, and loading twice changes nothing.
- **A version-46 save** with an open, studied, found gate on plain grass:
  - it is given sites, the same on each load;
  - the gate moves to the nearest fitting free tile;
  - its opening, study and discovery go with it;
  - no end is left unresolved;
  - a warrior then walks through it to the far world.
- **The rift check** now expects the landing reshaped except the far gate's own setting.

Screenshots (`Documentation/Gateways-2026-12-01`, from `ParadigmRealm.exe -hudShot <folder> -gateOnly` at 1920 x 1080, zoom 96 and 128):
- every design, dormant and active, on a real tile of a real game map (none had to be shaped; see `gate-shot-log.txt`);
- the Iris mirrored on an east shore;
- fog shots for the Arch, the Iris and the Seal.

28 probes pass, including "the open gate keeps the dormant gate's place and size" for each design and "out of sight once the warrior leaves".

## Limits

- **Not hand-played.**
- **Not photographed:** the discovery screen and gate panels with the new panel art (the code path is compiled and simple), and travel through a gate in the built game (it is checked in `GateSiteChecks`).
- **Grassland:** a world with mostly plain grassland can have fewer eligible sites. A home shortfall is recorded, not forced. The three seeds tested had none.
- **Non-hex maps** (old diamond saves) use the same rules through `Step`, but the art lean is laid out for hex screens.
- **Unresolved ends:** an old save whose gate can find no fitting free tile within 6 is kept as unresolved and drawn as the plain fallback gateway.
- **Development scenes:** the old `-lookShot` gate scenes repaint terrain under gates, so those gates now show the fallback. They are development scenes only.
- **Shallow and deep water:** the game has no separate shallow-water terrain. "Shallow" is read as water that is part of a shore.
