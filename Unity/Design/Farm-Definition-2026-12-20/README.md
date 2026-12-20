# Farms with more definition (20 December 2026)

Owner: "the farms need more definition like the rest of the map. look at aerial photos and use these as a template but
design the aesthetic like the rest of the game. work with chat gpt".

## What aerial photographs show

Looked at: aerial photographs of English patchwork farmland (picture search, not kept in the repository).

- The country is drawn by its **boundaries**, not its crops: thick dark hedgerows, with separate round trees along them.
- Every hedge and tree has a lit side and throws a shadow.
- Fields are mostly four-sided and of very different sizes.
- A headland runs round each field; the rows inside are faint and follow one side of the field.

## What changed (drawing only; no rule or save change)

All in `Assets/Scripts/FarmFields.cs`, painted as before at the screen's own pixels on worker threads.

- **Hedges** are 2 to 3 design pixels wide (were about 1.4), with the map's near-black green line along each side, a
  sunlit side and a dark side (`Hedge`), and a shadow on the field to their lower right. Farmland's outer hedge is
  painted on both sides of its line.
- **Hedgerow trees** (`Tree`, dealt in `Lay`): round crowns 5 to 9 design pixels across in the map's tree greens, lined,
  lit from the upper left, each with a shadow. More along some hedges than others; now and then one alone in wheat,
  stubble or pasture. None on a bank, in a gateway, or where a road is known in a tile its crown would reach
  (`Site.road`, `RoadBy`), so a road never cuts through a crown.
- **Fields** are squarer (`At` measures nearness with a fourth-power metric in a frame leaning 12 degrees) and differ in
  size (about one plot in five is one field with the plot to its east). Rows run along a side of the field.
- **Crops** are quieter: row contrast about halved and rows wider; a headland without rows round each field. Stooks and
  orchard trees are lit and shadowed the same way.
- The grid that says how far water is reaches 10 pixels round a tile (`Room`, was 7), so neighbouring tiles agree about
  a tree near a shore.

Unchanged: which tiles have fields, where they stop (water, hills, rivers, gateways), roads keeping to the hedges
(`Crops`), the gust on wheat and green crops (`Grows`, now also clear of trees and headlands), hill terraces.

## ChatGPT (Codex, read-only)

- **Plan review, taken:** hedges 2-3 wide with a broken dark olive line and not a black double outline; tree crowns
  5-8 across with lower-right shadows; row contrast halved; improve stooks and orchards first. **Not built on its
  advice:** sheep and ponds.
- **Picture and code review, taken:** hedges 20% straighter; 15% fewer hedgerow trees; the tile a point lies in now
  follows the hexagon exactly (`Slant` 1.8475; it suggested 1.789, the sides give 1.8475); trees keep off roads in
  neighbouring tiles too; the water grid widened; seam checks for mixed farmland and roads.
- **Noted, not changed:** on a world of odd width three plots can join at the seam (harmless; checked at width 41).

## Checked

- `FarmFieldsChecks` (8 checks, three new: slanting sides, the dark line, mixed farmland and roads) pass outside Unity.
- Offline: 2 million overlapping pixels of neighbouring tiles identical with mixed farms and roads, world widths 0, 40
  and 41. Painting a tile at the owner's zoom takes about 6 ms on a worker thread (was about 2.5).
- `-hudShot -lookOnly` on a copy of the build: 17 probes pass, 0 fail.
- **Not checked:** Unity's own checks, an editor build (Unity signed out: csc-built `Assembly-CSharp.dll` in both
  `BUILDS\0.29`), hand play.

## Pictures

- `before-after.png`: the same farmland before and after, at the owner's zoom (offline render over plain green).
- `close-up.png`: the new look enlarged.
- `in-game-128-fields.jpg`, `in-game-64-fields.jpg`: farmed country in the game at two zooms.
- `in-game-128-farm-road.jpg`: a town's farms with roads. Its fields look soft because the shot was taken before the
  pictures for that zoom were ready; they sharpen within a second.
