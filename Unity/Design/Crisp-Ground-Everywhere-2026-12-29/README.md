# Crisp ground everywhere (29 Dec 2026)

**Owner's order**, with a picture of a farmed hill by the sea: "there are areas of tiles that are blurry please fix".

## What was wrong
Open lands had the crisp painted ground since 23 to 27 Dec. Hills, mountains, volcanoes and all the woods still lay on the old soft ground, hills
were smoothly shaded and faded out at the foot like smoke, their fields were stretched and faded, and a soft strip ran along every shore. Drifting
cloud shadows laid grey smears over all of it.

## What was done (drawing only: no rule, no yield, no save change)
- **Every land has the painted ground.** `LandGround.cs` has ground for forest, jungle, snow forest, mangrove, downs and peaks. A hill or mountain
  stands on the ground of the country round it (`GroundKindOf`, `SandGroundMap.cs`).
- **Hills** (`HillRelief.cs`, `HillReliefMap.cs`) are painted with that very ground, pixel for pixel, under light in whole steps, solid to the foot.
  Pictures are made for the zoom they are seen at. Farms on hills use the level tiles' own fields and hedges.
- **Shores:** the land that wanders into a water tile is painted there too, with a narrow two-tone beach (mud, snow or sand). The rocky coast keeps
  its own rock face. The first pixel water is untouched.
- **Cloud shadows are off** (`CloudsDrift`, `IsoRenderer.cs`): blurred by nature, and the owner's rule is no weather.
- **The Infernal Depths:** Magma fields have the painted volcano and crisp ground like volcanoes elsewhere, and hills slope down to them. (Until now
  they were left as they were; on crisp ground their soft cones were the last blurred tiles.)

## ChatGPT (read-only, two looks)
All five findings were taken: trees on a hill cleared out of sight stay until seen again (`Tile.woodsKnown`, not saved: after loading, a hill is
shown as it is); a water tile that loses its shore drops the old picture; a mountain counts its neighbours once; roads built out of sight no longer
change the hedges.

## Checked
All 26 rule sets; ground, river mouth, hill town, hill and mountain, volcano and Depths picture checks; every land in the home and
fantasy worlds looked at on a copy of the owner's save, and the farmed hill at five zooms. `-hudShot <folder> -blurOnly -blurSave <save>
[-blurAt "x,y" [-blurZooms] | -blurLands [-blurFantasy]]` takes such pictures again (`BlurShot.cs`; works on a copy of the save).

Mist over woods and marsh, smoke and the fog of war are still soft; they are meant to be.

Drawing speed, old build against new on a full world (frame time in ms): 8.0 / 8.1 at the usual zoom, 20.7 / 20.7 right out, 3.8 / 3.7 close in, 12.7 / 13.1 while the map moves.
