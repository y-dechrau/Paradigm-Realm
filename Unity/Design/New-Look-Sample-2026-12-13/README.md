# New look sample, 13 December 2026

The owner attached a picture of the look wanted (a dense, saturated pixel-art world map: forests as one canopy, snowy mountain
ranges, walled blue-roofed towns, deep blue sea with turquoise shallows) and asked how hard it would be to make the game look
like it, then asked for a sample built inside the game. This folder holds what the sample was made from. The owner's picture
itself is not stored here: it is not the project's art and stays out of the public backup.

**From version 0.29 (the same day) this is the game's look and the switch is gone** (the owner: "merge the two but keep the new
appearence"). What follows describes the sample as it was first built.

**The sample is a switch, off by default.** Start the game with `-newLook` to see it. Without the switch the map is drawn
exactly as before. Nothing in the rules reads it, saves are the same either way, and no existing picture was changed.

## What is here

- `sheets/`: the seven sheets as SpriteCook returned them (model gemini-nano-banana-3, pixel mode, the owner's picture as the
  style reference). 114 credits; 2,940 left afterwards.
- `pieces-as-cut/`: the 31 pieces cut from the sheets by connected shape (`slice.ps1`).
- `cut-pieces-overview.png`: all 31 on one sheet.
- `town-contrast.ps1`: lifts the five town pictures (more contrast and colour) from `pieces-as-cut` into
  `Unity/Assets/Resources/Look`. The other 26 pieces are in the game exactly as cut.

## In the game

- Pictures: `Unity/Assets/Resources/Look` (`tree-0..5`, `wood-0..5`, `massif-0..3`, `ridge-0..3`, `foot-0..5`, `walled-0..2`,
  `open-0..1`).
- Code: `LookSample.cs` (draw order, forests, mountains, towns), `PixelArt.LookGrade` (ground and sea colour), the split of
  the tile painter in `IsoRenderer.cs`, the test in `LookShot.cs`.
- Pictures of the result, old beside new: `Unity/Documentation/New-Look-Sample-2026-12-13`.

## Second batch, the same day

After playing the sample the owner asked for towns that suit the early ages, no grass inside a town, snowy and marsh trees in
the green trees' style, hills in the mountains' style and taller mountains. That art and how it is used is in
`second-batch/README.md` (41 more pieces; `open-0`, `open-1` and `walled-0..2` were replaced by it).

## What the sample does not cover

Desert, savanna, tundra ground, mangrove, volcanoes, farms, roads, resources, units, the city screen, the other worlds and the
interface keep the art they have. Towns after the Medieval Age keep the medieval pictures. The new trees do not sway. No cliffs (the owner's rule of 10 November:
only the rocky coastline has a cliff).

## To take it out

Delete `LookSample.cs`, `LookShot.cs`, `Resources/Look`, `LookGrade` and `NewLook` in `PixelArt.cs`, and the `-lookOnly` line in
`HudShot.cs`; in `IsoRenderer.cs` the hooks are `LookRows`, `LookOnMap`, `LookScenery`, `TownRect`, `TownPlateY` and
`lookPhase`, and in `VisualOverhaul.cs` `DrawLookTown`. Or simply never use the switch.
