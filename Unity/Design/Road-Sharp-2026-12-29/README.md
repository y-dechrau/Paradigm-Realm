# Sharper roads (29 Dec 2026)

Owner: "Sharpen the roads" (roads outside farms to match the newly sharpened farms). The older complaint of 13 Dec, "the roads look extremely pixelated", still holds: fine pixels and a smooth line, never blocks or speckle.

**What was soft or broken**
- Road pictures were painted fine, softened and then smoothed to the zoom, so they were smeared on crisp ground.
- At every tile border a small gap of ground showed: the ground of the next tile was laid over the road's end.
- Hills painted only their own road, so where a hill leans out over its neighbours their roads were cut off.

**What it is now**
- Hex map roads are painted at half a design pixel (`PixelArt.RoadFine = 2`), whole tones only, nothing half clear, drawn without smoothing (`PaintRoad`, `RoadTexel`). ChatGPT's palettes, one shade along the lower right edge, no marks inside a crossroads.
- The six ages: packed earth; paved Roman stone; wagon road with ruts; pale macadam; asphalt with a yellow broken line and a pale edge; the bright future road with a cyan edge.
- A thin mark is measured from the road's line itself, not from the points along it (they made the yellow line look like a bar code).
- Roads are laid after the ground of the row below (`DrawTileRoad`, called by `DrawLookRows` and `LookCityRow`), before trees, borders and towns. A hill carries the roads of the six tiles round it (`HillReliefMap.cs`).
- A milestone stands at the clearest of five spots.

**Found by ChatGPT's review and mended**
- A rival's town founded out of sight changed the look of a remembered road (an old fault): `TownOnRoad` asks what the player knows.
- Hills read the same road pictures back from the graphics card again and again: kept once in `roadPixels`.
- In the city screen, roads on shaded land outside the territory were left bright.

`RoadsChecks.Sharp` asks: whole tones, at most ten of them, both ends of neighbouring tiles meet, six different ages. The old 1:1 picture (`fine == 1`) is unchanged. Rules, routes and saves are unchanged. See it with `-hudShot <folder> -blurOnly -blurSave <save> -blurRoads`. Seen in the game window, not hand-played.
