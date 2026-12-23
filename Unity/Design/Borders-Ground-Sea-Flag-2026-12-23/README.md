# Soft borders, deeper grass and steppe, a more natural sea, a cloth flag (23 Dec 2026)

The owner, with a screenshot of the map: "i do not want to see the faint outlines of the hex grids, the grass and dry steppe
needs more depth (refer to real world and game examples). the sea needs to still look more natural. work with gpt". Then, of a
unit: "the flags icon on the units pole needs to look more defined, more like a flag". Drawing only; no rule or save change.

## The border (`BorderGround.cs`, `BorderGroundMap.cs`)

The lines in the screenshot were the kingdom's border, drawn just inside each frontier side of each hexagon, and a wash of the
owner's colour over each owned hexagon. On hexagon maps both are gone. The kingdom is a smooth field: every tile's centre pulls
the ground round it (`Pull`), and the owner's share of the pull is the field (`Share`). The border is drawn where that share is
`Level` (a little over a half), so it cuts the grid's corners and runs as a gentle curve, moved a few pixels by the place in the
world. A bright line, a soft dark rim outside, a glow that dies away inside; no wash.

- A tile paints the stretch of its kingdom's border nearest to it (nearest owned centre), so the joins between pictures cross
  the line and never run along it.
- The line may lie a little outside its tile, so it is drawn after the ground of the row below (`DrawLookRows`), or once all
  ground is down (`FlushBorders`: the city screen and the non-row path). Through woodland and hills it is drawn again, fainter.
- Only owners the player knows go to the painter (`KnownOwner` of seen tiles).
- Square maps keep the old border. `PixelArt.HexBorder` stays for the selection outline.
- On the city screen, land outside the city's reach was shaded tile by tile with a bright line between; the shade now overlaps.

## Grass and dry steppe (`LandGround.cs`)

Both have a height that rolls (`Height`), lit from the upper left: slopes facing the light are brighter, those facing away are
in shade. On it (`Lie`): grass is darker and lusher in a few winding hollows and worn to earth in places, with a warm sheen on
lit slopes; the steppe has pale dusty soil, straw on lit slopes and dry gullies with a pale bank. Low rounded clumps (`Mass`)
are lit on their upper left edge and throw a shadow to the lower right. The steppe's tones now melt into each other as the
grass's do. No pointed shapes (owner's rule). After aerial photographs of rolling pasture and steppe, and the ground of
Civilization VI, Humankind and Age of Empires IV.

## The sea (`SeaGround.cs`, `AmbientTerrain.cs`)

- The shelf is wide in one place and narrow in the next, so the colours no longer lie in even ribbons along the shore; the
  palest tone is less white; sand shows through the shallows in places and darker channels run between.
- The foam on the shore is lace with gaps, not a band.
- Waves come in broken arcs, close together on one stretch and far apart on the next (`gap`), and a sheltered stretch has
  almost none. Still three frames played round; each line takes the next one's place.
- Crests come in patches with calm between, each its own length and lean.
- The identical white crescents that rose and fell on open sea (the living countryside's marks) are gone.

## The flag (`UnitFlag.cs`)

A soldier's flag is the owner's own flag design, whole, hung as cloth: pinned at the hoist, rippling more towards the fly,
its folds lit and shaded, a dark line round it. The pole is a wooden shaft with a light side, a brass knob and two ties. Six
pictures of each flag are played round where the living countryside moves.

## ChatGPT

Advice and review are in `CHATGPT-ADVICE.txt`. Taken: the wash named as a second source of the grid; relief from a height
field with a common cause for its layers; the steppe's soft tones, pale soil and gullies; uneven shelf, lace foam, broken
unevenly spaced surf, grouped crests; the cloth flag with fittings; from the review, the pictures' scale less the tiles' pixel
of overlap, and two more surf lines so none pops in. Not taken: a faint tint over the whole kingdom (it would bring the tile
joins back), blurring the edge of unexplored land, replacing the selection hexagon and the settler's site marks (not asked;
raised with the owner), accepting a new border picture only if its signature still matches (the old one shows under a second).

## Checked

Compiled outside Unity (csc); `-ruleChecks` 19 sets pass; `-hudShot` `-borderOnly`, `-groundOnly` (4 probes), `-seaOnly`
(6), `-lookOnly` (17), `-cityZoomOnly` pass and their pictures were looked at (four are in this folder). Not a Unity test run.
Frame rate unmeasured; the flag's and sea's movement judged from stills; not hand-played.

## Rounded off the same night ("Round those off")

- **Chosen tile, hover, settler's site marks, road plotting, city screen highlights:** `SelectionPicture` on hexagon maps is a
  soft gold oval inside the tile (`PixelArt.HexBorder` with `select`), not the tile's six sides. `selection-ring.png`.
- **Edge of unexplored land:** each unexplored tile's black is feathered with a dark soft puff a little wider than the tile
  (`IsoRenderer.cs`, before the mist banks), so the dark ends in a soft edge. `unexplored-edge.png`. It hides a little more,
  never less.

Checked: `-hudShot` border, look (17 probes) and start-metals tests, pictures viewed. `-ruleChecks` not re-run (drawing only).
Still tile-shaped: the land painted for a land talk (`ValleyTalksUI.cs`), where the tiles themselves are what is being chosen.
