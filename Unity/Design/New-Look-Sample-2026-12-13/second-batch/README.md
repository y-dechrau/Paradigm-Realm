# New look, second batch of art, 13 December 2026

The owner played the sample and wrote: "i like the new design, but this look isnt suitable for the prehistoric ancient times.
its more suited for the medieval times, plus it doesnt make sense that there should be grass in between the buildings within
the city"; "the snowy trees and marsh need to have the same style as the green trees"; "the hills art style is different to the
mountains"; "the mountains should be taller".

## What is here

- `sheets/`: eight sheets from SpriteCook (model gemini-nano-banana-3, pixel mode, the owner's picture as the style reference,
  18 credits each, 144 in all; 2,796 left afterwards): `snow`, `marsh`, `jungle`, `hills`, `peaks`, `dawn`, `classical`,
  `medieval-open`. The Stone Age sheet (`dawn`) came back from SpriteCook's pixel step as a 34 x 34 smudge, so its untouched
  2048 x 2048 original was reduced to 512 x 512 here (`cut.ps1 -shrink`); that original is not kept (8 MB).
- `pieces-as-cut/`: the 41 pieces cut from the sheets by connected shape.
- `cut.ps1`: cuts the sheets and writes the game's copies into `Unity/Assets/Resources/Look`. Trees, marsh plants, hills and
  peaks go in exactly as cut. Town pictures are lifted a little (contrast 1.14, colour 1.2), as the first batch's were. The
  first batch's three walled medieval towns (`../pieces-as-cut/walled-0..2`) had see-through ground inside their walls, which
  let the tile's grass show between the houses: `FillYards` fills it with earth (the palisaded village) or cobbles.

## In the game (only with `-newLook`)

| Pictures | Used for |
| --- | --- |
| `snow-0..5` | arctic forest, as a canopy like the green woods |
| `jungle-0..5` | jungle, the same way |
| `marsh-0..5` | bog: willows, swamp trees, reeds and rushes, thinner than a wood |
| `hill-0..5` | hills, in the mountains' rock under grass |
| `peak-0..3` | the heart of a range and lone mountains (the first batch's `massif` and `ridge` on the flanks) |
| `dawn-open-0..1`, `dawn-walled-0..2` | towns before bronze: hide tents, thatched huts, log palisades |
| `classic-open-0..1`, `classic-walled-0..2` | towns with bronze or iron: mud brick, tiled roofs, temples, sandstone walls |
| `open-0..2`, `walled-0..2` | towns from feudalism on: the blue-roofed medieval towns, now on cobbles and earth |

Where two kinds of wood meet, each lends the other some of its trees, so the line between them is not a tile's edge. A town in
a wood keeps trees behind it. The Industrial Age and later have no town pictures of their own yet and keep the medieval ones.
Mangrove, savanna, desert, tundra, volcanoes and the rocky coast still have their old pictures.

Pictures of the result in the three ages, and of the land talk changed the same day:
`Unity/Documentation/New-Look-Sample-2026-12-13/second-batch`.
