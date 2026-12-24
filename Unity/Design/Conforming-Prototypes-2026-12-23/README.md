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

## Extended the same night ("Yes, extend it")

- **The river town's own ground** (`RiverTownGround` in `RiverTown.cs`): one picture for each river shape, age, size and wall,
  laid under the houses: trodden streets, a timber quay where houses come down to the water, up to two jetties, one bridge
  between houses on opposite banks, and for a walled town **a wall round the houses that is open where the river runs through**.
- **Tried and taken out: a pier for towns beside the sea.** It was aimed at the tile's edge, but the painted shoreline
  (`SeaGround`) does not lie there, so it did not show. A coastal town needs the shoreline's real shape first: that is the
  shared land description still to be built.

Streets and quay are mostly hidden under a large town's houses. Checked by `-hudShot -peakOnly` (8 probes) and `-lookOnly`
(17) and the picture `river-town-walled.png`. No ChatGPT review of this code. Not hand-played.

## The shoreline ("Build the shoreline", the same night)

- **Where the shore really is** (`Shoreline.cs` `ShoreNear`, `SeaGround.IsSea`): the sea is painted to a wandering line that is
  not the tiles' edges; anything can now ask, by the same rule the sea is painted by and from the land the player knows, for
  the nearest place on the waterline to a tile's middle, the way out to sea there and how much open water lies that way.
  **Anything that must stand on or keep off a coast should ask `ShoreNear`/`IsSea`, never a tile's edge.**
- **A town by the water keeps to its land** (`ShoreTownRect`): its picture and ground patch are moved back from the shore and,
  if needed, drawn up to a third smaller. Before, the patch was painted over the sea.
- **A pier at the real waterline with a boat at its end** (`DrawTownPier`), laid plank by plank (a turned picture lost its
  place under the map's scaling).

Checked: `-hudShot -peakOnly` (11 probes, three new: the place found has land behind it and water before it), `-lookOnly`
(17), `-seaOnly` (6); pictures `coast-town-*.png`. Not done: hill and river towns by the sea, houses arranged along a shore,
harbours, the town's name plate following the moved picture. No ChatGPT review of this code. Not hand-played.
