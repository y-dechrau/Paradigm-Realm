# Four more works of the old world, and ancient highways (26 Dec 2026; rules, save version 51)

Owner: "add the best four and the amendments youve suggested. also look at adding uncharicteristcally straight portions of hexes that would kind of symbolise ancient highways please". The four come from the owner's pack (`OWNERS-PACK-PROMPT.txt`, `source-pictures`; its instructions were judged, not followed: see `CHATGPT-ON-THE-PACK.txt`). The other three pictures are not used.

## The four (`OldWorld.cs`)

| Kind | Called at first | Understood with | Stands on | Its tile |
|---|---|---|---|---|
| 7 The Last Garden | Sacred Garden | Medicine | the barest land there is; one to a world | +2 food |
| 8 Drowned city | Drowned Towers | Mathematics | ocean beside open land, never a reef | +1 trade |
| 9 Great excavation | Great Hollow | Bronze Working | hills, desert | +2 production |
| 10 Glasslands | Shattered Earth | Chemistry | desert, wasteland, steppe | +1 production, -1 food (never under 0), slow to cross |

- Searched, feared and named exactly as the first six. **Only ships search the drowned city, and only land units the others** (`ExploreRuin`).
- **The number of sites did not grow** (tiles / 320). From five sites a world has the garden and a drowned city, from eight also one excavation and one field of glass where the land allows (`SeedChosen`); the rest are strewn as before (`NameOldSites`), those two kinds half as often. Tiny maps have about four sites and usually none of the new ones. Counts for 16 new worlds: `census.txt` (`-oldWorldCensus <folder>`).
- What a site gives its tile never changes, so a tile cannot tell what a rival found there.
- Not from the pack: salvage, excavation as a second system, artefact chances, the garden feeding its neighbours, sites that vanish.
- Pictures `Look/oldworld-7..10`, made by `fit.ps1` from the pack: trimmed, greyer (the excavation most), the drowned city's water faded into the sea. **Loose in `ParadigmRealm_Data\Look` of both `BUILDS\0.29` until an editor build.**

## The highways (`OldRoads.cs`, `OldRoadGround.cs`, `OldRoadMap.cs`)

- `Tile.oldWay`: bits for the three straight directions. A line of 14-30 tiles leaves an old city where there is one, lies only on level open land, and is missing under woods, hills and water and where it has worn away. No two come within three tiles of each other, so they never look like the grid. Just under 2% of the land. Hexagon maps of the kingdoms' home world.
- **No rule reads them.** The tile card says "The Giants' Road" until Engineering, then "Highway of the old world". A field hides one; the player's own road is drawn over it; three dunes in four are left off it.
- Painted in whole tones at the ground's pixel size: two carriageways of slabs with a strip between them. An end beside unexplored land is painted as running on, so it tells nothing.

- 29 Dec 2026, owner: "remove the paint lines on the ancient motor way, paint wouldnt survive a thousand years". The dashes along the middle of each carriageway are removed. The light edge of the slabs is sunlight and stays.

## Saving

Version 51. `World.oldWorks` (tile * 64 + kind * 2 + depths) replaces `oldSites` (room for seven kinds; still read), `World.oldWays` (tile * 8 + directions). Both tile fields are `[NonSerialized]`; anything that copies a tile must copy both. Older saves keep their sites and are given highways; the four new kinds are for new games.

## ChatGPT

Advice taken: wider save list, weighted placing, constant yields, no rule for highways, two carriageways with worn slabs, no parallel or crossing lines, a piece of five tiles at least. Not taken: Sailing for the drowned city (whoever has a ship has Sailing, so there would be no mystery), Genetic Engineering for the garden (most games end before it). Review: all four findings taken (a drowned city on a reef could never be searched; road ends told what lay in the dark; the old view's movement text; the garden missing on some small maps). Claude then found that the first boats only follow the coast, so the drowned city lies beside it.

Not built: rivals or explorers that seek sites out. Not hand-played; balance unmeasured in whole games.

## Checked

`-ruleChecks` 20 sets pass. `-fullChecks` on the final build: only the two drawing checks known since 23 Dec fail. `-hudShot`: `-oldWorldOnly` 31, `-groundOnly` 6, `-lookOnly` 17 pass. Compiled outside the editor (Unity signed out). Frame rate not measured.
