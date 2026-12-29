# Six owner orders of 29 December 2026

No save version change. Seen in the game window by automated runs, not hand-played.

## Farms in the desert

"cannot build farms on desert until later in the game with the right technology". Desert could never be farmed before. It opens with **Engineering** for the player, automatic Workers and rivals alike (`World.DesertFarmTech`, `WorldContent.cs`; `DesertFarmChecks.cs`).

## The mine

"the mine sprite is too blurry, oversized and doesnt keep with the current aesthetic". A new picture (`Resources/Look/mine-0.png`, made in SpriteCook; original `mine-original.png`), drawn sharp at `MineWide` 33 of a tile's 64, 25 on a hill (`ImprovementArt.cs`). The ore heap stands beside it (`OreBesideMine`). It must also lie in a build's `ParadigmRealm_Data/Look` folder.

## Ruins and landmarks on the mini-map

"there should be another option here to find old world ruins, gates etc". A ninth layer, `MiniMapPlaces.cs`: what the player has discovered, never more. A gateway is called one only once it is explained.

## Ruins and ancient roads

"player cannot build on ancient ruins, if a civ wants to build on an ancient road, they should be made aware that it gives a +3 to movement. roads build toward it merge onto it. warkers cannot build roads on top of an ancient road running paralel on top of it".

- Nothing is built on a ruin, not even a road; planned roads go round the ruins their owner knows (`roadPlanning` in `World.Route`). Roads already laid through one in an older save stay.
- `OldRoadRules.cs`: an ancient road is a road for everyone, without the Wheel or upkeep. **Ask `World.Paved(tile)`, not `tile.road`, whether a tile can be used as a road**; `tile.road` means only "someone built and pays for one here".
- A land unit that begins its turn on one has +3 movement that turn (`OldRoadBonus`).
- No road is laid on top; a road on the next tile joins it, also in the picture (`OldRoadJoins`). Roads laid on one before are lifted on loading.
- A farm covers it and puts it out of use until the farm is gone; mines, forts, camps and towns stand beside it. The player is asked first (`DrawOldRoadPrompt`), also when founding; Workers left to themselves keep their fields off it.

## The look of the ancient road

"please improve the look of the ancient road, look to chat gpt for inspiration". ChatGPT's design, "the Broken Spine": two broad ribbons of worn concrete with the land growing back between them (`OldRoadGround.cs`, `ancient-road.png`). Taken: the build-up across the road, the palette, large slabs close in tone, broken joints, forked cracks, about nine tenths left, ends that break off in steps. Changed: a road running level across the picture is painted a little wider (`Level`), because at its true slant it was two thin rows of blocks, which is what the owner had complained of. Still no painted lines.

## Highways and water

"the highways sprite should not overlap water. unless its the remnants of an ancient mega bridge, or an ancient dam". The road's picture used to fill its tile while the painted shore wanders into it. Now it stops a little inland of the shore itself (`OldRoadGround.Washed`, by `SeaGround.IsSea`); `OldRoadRuleChecks` asks this of every such pixel of a world. Where a highway's line runs straight on into a sea, a lake or a river, the ruin of a great bridge stands in the water (`OldBridge.cs`, `bridges.png`): from both shores with the middle fallen, or from one with bare piers further out. Concrete only: steel and cables would not have lasted. Drawing only: nobody crosses on it and ships pass. A bridge remembered out of sight goes by the town the player remembers there, and a road picture painted for an older shoreline is not shown. None is drawn where a road, a field or a town stands, or where the river runs along the highway. New worlds have none to nine. No dam was made.

## Boats

"boats need to be scaled down 30%, the current animation shows the boat appearing two tiles on and then the sprite of the boat follows until it merges with the new position". `DrawTileFolk` showed the ship in place of her passengers at sea without asking whether she was still under way, so a second boat waited at the end of every voyage. Now a sailing ship, and whoever is aboard, is drawn on her way and nowhere else. `FigureSize.Ships` is .56 (it was .80), seven tenths at every zoom. The little boats moored at the jetties are unchanged: they were already a sixth of a tile. `-harbourOnly` sails a loaded boat and asks in every frame where she was drawn.

## Checks

ChatGPT designed the road and reviewed twice; its seven points were right and are mended (a Worker could hang for ever on a road plotted into water; a plotted road betrayed unseen highways; work begun before the order went on; a ruin found under way; a bridge in the fog; an old picture on a new coast; a check that proved nothing). 30 rule sets, the long checks (only the known grassland-tones failure), tutorial, harbour, ground and setup runs (only its two known failures) on the installed build.
