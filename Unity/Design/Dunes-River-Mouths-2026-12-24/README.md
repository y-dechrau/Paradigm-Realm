# Dunes that keep to their ground, river mouths that join the water (24 Dec 2026)

Two owner reports with pictures, drawing only (no rule or save change).

## Dunes

Owner: "the dunes over run into the sea and overlap each other".

**Before:** a tile of the sand sea had two dune pictures up to 44 design pixels wide laid over each other and over the next
tile's, and only the middle of each was held back from a watery side.

**Now** (`DuneRoom.cs`, called from `LookDesert`):

- Tile middles lie 64 apart along a row and 30 between rows, so the boxes 64 x 30 round them cover the map like bricks. A dune's
  whole picture stays inside its tile's box; a tile with two shares the box out, a broad part and a narrow one. No dune can
  touch another.
- Where the player knows water beside the tile, the painted sea itself is asked (`SeaGround.IsSea` through `ShoreMaskOf`),
  not the tile's edge. A dune that would lie on water is moved inside its part of the box, then drawn smaller, and left out
  if nothing fits. Mesas, stones and scrub of the other desert styles are left out where they would stand on water.
- Kept per tile until what the player knows round it changes.

**ChatGPT's review.** Taken: a mesa left out at the shore no longer leaves its shadow; the low dune of open desert keeps
inside its tile from side to side. Noted, not changed: the shore is asked every second design pixel, so a dune can touch
the foam by a pixel.

## River mouths

Owner: "the rivers outline doesnt make sense, how it blends into the sea/lake ... it does look like distinct blocks meeting".

**Before:** the river was painted to its tile's edge (`RiverGround`), the sea to its wandering shore (`SeaGround`), and
between them showed the old mouth of the ground picture (`PixelArt.RiverMouth`), 64 x 40 pixels enlarged: blue squares.

**Now:** the mouth is the painted sea's own (`SeaGround.MouthAt`): a funnel of water through the shore, as wide as the river
15 pixels upstream of the middle of the shared side, about twice that at the open water, uneven banks, rounded end. It
counts as water when the shore is measured, so depth, foam and beach follow it round; inside it the river's tones
(`RiverGround.ToneAt`) fade into the sea's or lake's, and the beach beside it is shingle. Worked out from the place in the
world and the shared side alone, so the river tile and the water tile paint the same mouth. A river tile's sea picture is
drawn after its river picture (`IsoRenderer.cs`). The old mouth is drawn in the Depths only (`Skin==2`).

**ChatGPT's review.** Taken: the funnel reaches 24 pixels out (the shore wanders up to 17 from the side, and at 13 a strip
of beach could be left across the outlet); the content check now asks the painted sea. Not taken: a third tile beside the
mouth does not know of it and could differ by a tone at the shared corner (not seen in the pictures).

Also: `PixelArt.flowAlong`/`flowCore` are one pair to a thread. A test run failed once where the sand's painter asked for a
river's shape on a worker thread while the map drew another. `hexRivers` is still an ordinary dictionary used from both.

## Checked

`-hudShot <folder> -lookOnly -lookDunes` (the new switch makes every desert of the styles pictures a sand sea): 17 probes
pass on a csc-built DLL; pictures here. `-fullChecks`: see `full-checks.txt`. Not checked: frame rate, play by hand.
