# No tile outlines on the city screen's darkened land (29 Dec 2026)

Owner: "Remove them" (thin yellow hexagon lines on the darkened land outside the territory).

**Cause.** Each tile outside the city's own land got a dark see-through sheet. The next tile's ground, drawn a pixel over its neighbour, covered the sheet's edge, so the hexagons showed as bright lines; where two sheets overlapped they showed as dark dots.

**Now.** The land itself is painted darker (`LandShade`, a tint passed to `DrawTileGround` and `DrawTileRoad` as `shaded`), so overlapping ground is the same shade everywhere. Shaded land has no moving grass or water marks: they have colours of their own and would shine. The old diamond view keeps its sheet.

See it with `-hudShot <folder> -cityZoomOnly`. Seen in the game window at 50%, 100% and 200%, not hand-played.
