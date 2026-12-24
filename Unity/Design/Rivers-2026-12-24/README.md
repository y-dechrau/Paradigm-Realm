# Painted rivers (24 Dec 2026)

Owner: "please move on to the rivers" (after the sea and the shoreline).

**Before:** the river was part of the tile's 64 x 40 ground picture, enlarged, so on screen it was a chain of dark blue squares.

**Now** (`RiverGround.cs` paints, no Unity types; `RiverGroundMap.cs` `DrawRiver` caches one picture per river tile and zoom
on worker threads, laid over the old river in `DrawTileGround`): the rules' own channel (`PixelArt.RiverShape`: bends, joins,
widths) is read as a smooth shape (how deep inside the water or how far outside every place is), bent a little by the world's
noise, and painted at the screen's pixels in whole tones: a dark bank lip, pale wet shingle, three tones of the sea's shallows
(palest at the banks), short ripples that travel towards the outflow. Three frames played round with the sea's clock.
Drawing only; the Depths keep the old river.

**ChatGPT's review** (`CHATGPT-REVIEW.txt`). Taken: sampling held at the tile's edge; the shape worked out once for the three
frames. Not taken: neighbouring tiles each measure from their own channel, so a join can differ by a pixel (not seen in the
pictures); a finished picture for an old zoom may show for a moment; the river mouth's old art in the sea tile is unchanged
(a small blocky patch remains there); shoreline towns on narrow inlets.

Checked: `-hudShot` peak 11, look 17, sea 6 probes pass on a csc-built DLL; pictures here. Not checked: frame rate, the
rule checks (drawing only), play by hand. Not done: river mouths, varying width beyond the rules' two widths, roads.
