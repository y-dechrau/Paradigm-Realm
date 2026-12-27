# The painted sea (23 Dec 2026)

> **Off since 27 Dec 2026** on the owner's order: the first pixel water is back, and this painter only does the mouths of rivers (see `Jetties-Ships-First-Sea-2026-12-27`).

The owner sent a painted coast and asked: "is it possible to make the sea look like that?", then "Start with the sea".
The picture: pale turquoise shallows, teal, then dark blue far out; white surf following the beach; crests in open
water; a mottled reef. This also settles the water styles offered on 22 Dec: it is the lively one.

## What is in the game

- `SeaGround.cs` paints the sea at the screen's own pixels for the zoom it is seen at, as the sand and the land are.
  `SeaGroundMap.cs` (`DrawSea`, called from `DrawTileGround`) keeps one picture for each tile that is water or has
  water beside it and paints on worker threads. The old low-resolution water stays underneath and shows only until a
  picture is ready.
- The shore is the land's own wandering shore (`PixelArt.CoastWarp`). Depth near land is the true distance to that
  shore; further out it goes by the nearest known land tile, at most `Far` away, so tiles agree where they meet.
- Ocean: eight tones from the edge to the deep, broad light and dark water, long streaks, three broken surf lines,
  foam on the first pace of the beach, a few crests. Coral reef tiles: mottled patches inside the tile. Lakes: paler,
  calm, no surf. Ice, cliffs and rock keep their own foot. A river's mouth keeps its own art on the land side.
- Still, not animated: a turn can be many years. The moving crests and glints of the living countryside are unchanged.
- Only what the player knows is painted: unseen land never shows as shallows.
- The fantasy world takes its own tones (`SkinTone`); the Infernal Depths keep the old water.

## Checked

`-hudShot <folder> -seaOnly` (`SeaShot.cs`): a laid-out coast at three zooms and four probes, among them that two
neighbouring tiles give the same pixels where they overlap. `-ruleChecks` 19 sets pass; `-lookOnly` 17 probes and
`-groundOnly` 4 pass. Built with csc while Unity is signed out: not Unity test runs. Frame rate not measured. Not
hand-played.

## ChatGPT's part

Advised on the plan (taken: a two-ring snapshot to classify the margin, no beach foam on ice, cliffs and rock,
unknown land left out of depth; not taken: a hole in the sea as wide as the river's old silt plume, since the plume is
covered instead) and reviewed the code (all four taken: neighbours at a map's edge, `Far` too wide for the snapshot,
lake shores disagreeing, cache sweep skipped inland). Full text in `CHATGPT-ADVICE.txt`.

## Left

The Resource gallery's sea page still shows the old water. Rivers, roads and towns on rivers are the next steps the
owner asked about. Pictures: `sea-close.png`, `sea-wide.png`, `sea-in-a-game.png`.

## Subtle movement (owner, the same day: "there need to be subtle movement")

Each sea tile in view, at closer zooms, has a second picture (`Site.phase` 1): the surf a little further out and
thinner at the beach, the streaks and crests moved on. The map fades the second in and out over the first once every
`SeaBreath` (7) seconds, the whole sea together, so no tile disagrees with its neighbour. Look only; nothing in the
rules reads it. It follows Settings > Living countryside, and remembered land out of view stays still.
`-seaOnly` now has six probes and saves `sea-move-a.bmp` and `sea-move-b.bmp` half a breath apart. Twice the pictures
for sea tiles in view; frame rate still unmeasured. ChatGPT was not consulted on this small change.

## Moving as the first sea did (owner, later the same day)

The owner, with a second painted coast: "there need to be a simulation that makes it look like that. the original sea
graphics in this game had it. just emulate that in this new style". The first sea played three frames round (ripple
dashes drifting, white marks, foam at the edge, a surf line stepping). The painted sea now does the same in its own
manner, replacing the two-picture fade above: `Site.phase` 0, 1, 2 are three frames and the map plays them round at
`SeaRate` (1.25 a second), each melting into the next.

- Waves roll in: the surf lines stand `Gap` apart and each frame moves them a third of the way to the next, so the
  loop has no jump. They fade with distance from the shore.
- Foam against the shore is thicker, varies along the coast and swells and thins as waves arrive; so does the wet lip.
- `Ripple`: short light and dark dashes over open water, each coming and going in its own time.
- Crests lift and sink.

Everything is still worked out from the place in the world and the frame, the same for all tiles. Three pictures for
each sea tile in view at closer zooms (one when zoomed far out or for remembered sea). `-seaOnly`: six probes,
`sea-move-a.bmp` and `sea-move-b.bmp` about a frame apart. Frame rate unmeasured; the motion was judged from stills,
not watched live. ChatGPT was not consulted on this change.
