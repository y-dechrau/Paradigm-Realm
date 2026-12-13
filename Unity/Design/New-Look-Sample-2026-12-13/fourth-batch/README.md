# New look, fourth batch of art, 13 December 2026

The owner wrote: "working with chat gpt, there should be multiple sprite styles for tiles i.e. hills, deserts, mountains,
steppes".

- `sheets/`: eight sheets from SpriteCook (model gemini-nano-banana-3, pixel mode, the owner's picture as the style reference,
  18 credits each, 144 in all; 2,616 left afterwards): `hills-dry`, `hills-snow`, `hills-downs`, `peaks-dry`, `peaks-pine`,
  `dunes`, `desert-rock`, `steppe`. The pine mountains sheet came back from SpriteCook's pixel step as a 32 x 32 smudge, so
  its untouched 2048 x 2048 original was reduced to 512 x 512 here (`cut.ps1 -shrink -raw <file>`); that original is not kept.
- `pieces-as-cut/`: the 44 pieces cut from them by connected shape.
- `cut.ps1`: cuts the sheets and writes the game's copies, exactly as cut, into `Unity/Assets/Resources/Look`.

| Pictures | Used for |
| --- | --- |
| `hilldry-0..5` | hills in dry country: ochre sandstone |
| `hillsnow-0..5` | hills in cold country: snow over grey rock |
| `down-0..5` | hills elsewhere, in some regions: gentle grassy downs (the first `hill-0..5`, grey rock under grass, in the others) |
| `peakdry-0..3` | mountains in dry country: bare red rock, no snow |
| `peakpine-0..3` | mountains elsewhere, in some regions: grey rock with pines on the lower slopes |
| `dune-0..5` | desert, sand-sea regions; `dune-5` also in open desert |
| `mesa-0..2` | desert, rock regions: mesa, butte, arch |
| `mesa-3..5` | boulders, dry scrub and a rock outcrop: rock regions and open desert; `mesa-3` is the foothill rock of desert mountains |
| `steppe-0..5` | dry steppe: feather grass, grass with flowers, sagebrush, boulders, a wind-bent tree, low shrubs |

## How a style is chosen (`LookSample.cs`, "styles")

1. **Climate**, from the land the player knows round the tile (`LookClimate`): dry beside desert, savanna, dry steppe or
   wasteland; cold beside tundra, arctic forest or ice (cold wins a tie); otherwise temperate. In the heart of a mountain
   range the ring beyond the neighbours is asked. It never reads land the player has not seen, so a style can change as the
   land round it is explored.
2. **Region**, a slow value of the tile's place (`LookMood`), picks between a climate's styles so that a whole range or
   stretch of desert shares one.

Other worlds: the Ashen Waste and the Infernal Depths are always dry (and the Ashen Waste's desert has no scrub); the Stonehold
Deeps keeps grey rock for its hills and snowy grey mountains; the Hive Expanse's steppe is always golden grass.

ChatGPT reviewed the plan (read-only). Taken: steppe tiles were never offered to the new scenery (their old picture is switched
off), climate by known neighbours with a second ring for range interiors, no snow streaming off a desert mountain, the other
worlds' rules above, the test's own patches. Not done: tall scenery in the row in front can still cover a ruin or resource
behind it, as woods and mountains already do.
