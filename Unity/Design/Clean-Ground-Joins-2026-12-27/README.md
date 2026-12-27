# Clean ground, crisp joins, rivers that reach the lake (27 Dec 2026)

The owner, with two marked-up screenshots: "the red arrows show tiny squares in the hatching that shouldnt be there. the blue arrows
show a blurred portion of the tile this doesnt make sense it need to look better", and "the river doesnt blend into the lake".
Drawing only: no rule, no save change.

## What was wrong, and what stands now

- **Tiny squares.** One tone met the next through a chequer of pixels (`SandGround.Weave`). Now the line between tones wanders in small
  clumps (`SandGround.Ragged`), and sand has no lone grains. **Never bring the chequer back to the ground.** Rivers still use `Weave`
  inside their water.
- **Blur between lands.** Each painted land thinned out over the older, soft ground picture. Now one painter (`SandGround.Paint`) paints
  every open land whole, up to a single ragged line (`SandGround.KindAt`) worked out from the place in the world and the six known
  neighbours (`Site.lands`), so both tiles draw the same line; growth shades bare ground at its foot. By water, woods, hills and
  mountains the turf also ends in a ragged edge and is never see-through.
- **River and lake.** The shore wanders, and could leave land inside the water's own tile, where no river was painted. The mouth now
  carries the river over it with its banks and true width (`Site.widths`, two bits a side), and the gap in the foam is as wide as the
  river (it was up to twice that). `SeaGround.MouthAt`.
- Found on the way: a bank of one river tile stood in the water of the next (`RiverGround.Joined`), and old ground showed in small
  squares along the banks (turf now runs on under the river, and waits for the river's picture: `RiverReady`).

`SandGroundChecks` holds the rules (now also in `-ruleChecks`, 24 sets). `-hudShot <folder> -groundOnly` photographs it; with
`-batchmode` (and graphics) it is put together without a window, while the owner's game is open.

ChatGPT reviewed (`CHATGPT-REVIEW.txt`; both faults taken). The checks it asked for found two more: the line between lands could differ
beside unknown land, and grass blades did not meet where a round world closes on itself. Both mended; the long content check of that
seam, failing since 23 Dec, passes again. Still failing there and not touched: "grassland is painted in many tones" (out of date).

**Installed in both builds and seen in a real game window** (`on-screen-*.png`): `-hudShot <folder> -groundOnly` (add `-joinsOnly` for
the joins and river mouths alone) and `-gateOnly` (60 probes; 60 frames a second). Not hand-played.
