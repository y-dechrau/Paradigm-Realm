# The city screen's darkened land (29 Dec 2026)

Two orders the same day: "Remove them" (thin yellow hexagon lines on the darkened land), then "Smooth it" (the bright land round a city ended in a stepped, tile-shaped edge).

**Causes.** Each tile outside the city's own land got a dark see-through sheet. The next tile's ground, drawn a pixel over its neighbour, covered the sheet's edge, so the hexagons showed as lines; and whole tiles were either dark or bright, so the edge was a hexagon staircase.

**Now.** All the ground is drawn first, then the roads, then one sheet for the whole view (`DrawCityShade`), then the scenery row by row (`LookCityLand`).
- The sheet's edge comes from the border's own field (`BorderGround.Shade`), so where the bright land is the kingdom the shade begins on the border line itself. Where the whole city fits the view, one ring of tiles beyond its territory is bright too, as before.
- It is larger than the view and only moves on a small scroll; it is painted anew when the view leaves its sheet (about 60 pixels spare each way), a new zoom, or a change of land. The slowest measured took 24 ms.
- Trees, animals and hills outside keep their full colour, as before. The old diamond view keeps its sheets.

(For a few hours the land was tinted tile by tile, `LandShade`; that is gone.)

Checks: `FarmFieldsChecks.CityShade`. See it with `-hudShot <folder> -cityZoomOnly`. Seen in the game window at 50%, 100%, 150% and 200%, not hand-played.
