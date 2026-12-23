# Two prototypes of things that conform to the land (23 Dec 2026, late)

The owner: "objects are placed on the world but a hill/river/mountain/coast line etc is just a flat plain, so any tile
improvements/cities just paste onto it rather than conform to it", then "Prototype both" (one riverside town, one hillside
mine; ChatGPT's suggestion, its advice is in `../Lone-Mountain-Hill-Farms-2026-12-23/CHATGPT-ON-CONFORMING.txt`). Drawing only.
**Prototypes for the owner to judge, not a finished system.**

- **A town on a river follows its banks** (`RiverTown.cs`): separate buildings (the hill towns' `build-<age>-N` pictures) on
  dry ground of the tile's own river picture (`PixelArt.RiverBanks`: distance to the water for each pixel): the great house on
  the driest spot, the rest along both banks, never on water. Replaces the shrunken whole-town picture and far-bank hamlet on
  hexagon maps; that older drawing is the fallback. Not drawn yet: walls, quays, a bridge of the town's own.
- **A mine is dug into its hill** (`HillRelief.Site.mine`, set in `ReliefOf` at the place `HillSpot` stands the picture): a
  ledge of trodden earth, the dark face of the cut above it, a tip of spoil below. Colour only: the land's height is not read
  from the mine.

Not built: the shared description of each tile's land that both should read (height, slope, banks, dry level ground), forts,
camps, coasts, mountainside mines. No ChatGPT review of this code.

Checked: csc build; `-hudShot -peakOnly` (8 probes, two new: every river-town building on dry ground), `-improveOnly`,
`-hillOnly` (10), `-lookOnly` (17); pictures here. `-ruleChecks` not re-run. Not hand-played.
