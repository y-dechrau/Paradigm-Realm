# Lesser mountains, 19 December 2026

The owner asked for "an intermediatary sized mountain. something inbetween a hill and the current mountain sprite", and, after
seeing a smaller copy of the tall peak, said "Paint a new one".

- `sheets/`: three SpriteCook sheets of four low, broad mountains each (model gemini-nano-banana-3, the game's own `peak-0`,
  `peakdry-0` and `peakpine-0` as style references). `mounts-snow-1024` and `mounts-dry-1024` are the detailed (non-pixel)
  sheets as they came, `mounts-snow` and `mounts-dry` those halved to the scale of the game's peaks; `mounts-pine` came at
  512 x 512 from the pixel step. The first two tries at snow and desert came back on a 256 grid, too coarse beside the peaks,
  and are not kept. 84 credits in all; 1,966 left.
- `pieces-as-cut/`: the twelve pieces. `cut.ps1` halves, cuts and writes the game's copies into `Unity/Assets/Resources/Look`.

| Pictures | Used for |
| --- | --- |
| `mount-0..3` | a lesser mountain in snowy grey-rock ranges |
| `mountdry-0..3` | a lesser mountain in dry country: bare red rock |
| `mountpine-0..3` | a lesser mountain in pine-clad ranges |

A lesser mountain is one with at most one mountain neighbour (`LookPeakPlan` in `LookSample.cs`): 1.26 tile widths standing
alone, 1.36 at the end of a range (`MountAlone`, `MountEnd`). Drawing only; it is a mountain in every rule.

Their `.meta` files were written by hand (Unity's licence had lapsed), copied from `peak-0` with `nPOTScale: 0` so the editor
keeps their true shape. Until an editor build is made, the two `BUILDS\0.29` folders carry the pictures as loose files in
`ParadigmRealm_Data\Look`, which `LookArt` reads when the build's own resources lack a picture (`LooseLook`).
