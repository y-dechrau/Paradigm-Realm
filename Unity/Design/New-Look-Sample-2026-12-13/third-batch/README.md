# New look, third batch of art, 13 December 2026

The owner played version 0.29 and wrote: "mangrove and grassland dont match the same aesthetic will all the new changes" and
"savanah does not match the new aesthetic".

- `sheets/`: two sheets from SpriteCook (model gemini-nano-banana-3, pixel mode, the owner's picture as the style reference,
  18 credits each; 2,760 left afterwards): `savanna`, `mangrove`.
- `pieces-as-cut/`: the 12 pieces cut from them by connected shape.
- `cut.ps1`: cuts the sheets and writes the game's copies, exactly as cut, into `Unity/Assets/Resources/Look`.

| Pictures | Used for |
| --- | --- |
| `savanna-0..5` | savanna: a lone acacia, a clump of three, a baobab, acacias in dry grass, dry grass and thorn, a clump of four; two or three to a tile |
| `mangrove-0..5` | mangrove, as a canopy like the other woods |

Grassland has had the new trees since the first batch; what changed for it here is the ground, which is drawn further towards
the meadow green, as savanna's is towards dry gold and olive (`PixelArt.LookGrade`). Desert, tundra, dry steppe and volcanoes
still have their earlier pictures.
