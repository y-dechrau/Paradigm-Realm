# The volcano as a painted picture (22 Dec 2026)

Owner, with a picture from play: "look at the environment it doesnt blend naturally it looks like two diffrent art style medling
into one another. the hill is obscurring a volcano. how does that make sense?"

## Cause

The new look gave mountains painted pictures (13 and 19 Dec) and hills a raised surface (17 Dec). The volcano (terrain 17) got
neither: it was still the cone the old look painted into the ground of its tile. Two things followed.

- Two styles side by side: a code-drawn cone beside painted mountains and soft raised hills.
- A hill over a volcano: the hills counted a volcano as high ground and rose towards it, and since the cone was only paint on
  the ground, the raised hill was drawn on top of it.

## What changed (drawing only; no rule, no save change)

- Two volcano pictures in the lesser mountains' style, `Resources/Look/volcano-0`, `volcano-1` (SpriteCook,
  gemini-nano-banana-3, `mount-0` as the style reference; 36 credits, 382 left). `as-made/` holds them as they came;
  `crop.ps1` crops them and writes the game's copies.
- `LookSample.cs`: `LookVolcanoHere`, `LookVolcanoPlan`, `LookVolcano`. A volcano stands on its tile as a lone mountain does
  (1.22 tile widths), in the row order, so only land in front of it can cover its foot.
- `PixelArt.VolcanoPainted`: with the pictures, the ground under a volcano is plain dark rock, not the old cone.
- `HillReliefMap.cs`: hills no longer count a painted volcano as high ground. They slope down to it; before, they ended in a
  cut face at its tile.
- Smoke, embers and glow (`AmbientTerrain.Volcano`) now rise from the picture's crater. They were not shown at all in the new
  look before.
- The Depths' Magma fields share terrain 17 and are unchanged (`source.realm==3`, `PixelArt.Skin==2`).

Unity is signed out, so the two pictures are also loose files in `ParadigmRealm_Data\Look` of both `BUILDS\0.29`; delete them
after an editor build.

## ChatGPT

Asked to check the plan against the code (`CHATGPT-ADVICE.txt`). Taken: the tile needs a stand-in picture or it is skipped
before the scenery is asked for; read the realm from the real tile, not the remembered copy; anchor the smoke to the picture;
keep the old cone if the pictures are missing. Not taken: keeping the volcano as high ground for the hills (it left a square
of bare ground round the volcano where the hills were cut off), and carrying the choice through the ground cache key (the
caches are already cleared when the world on screen changes kind).

## Checked

`-hudShot <folder> -volcanoOnly` (3 probes, three zooms; `-oldVolcano` shows it as it was). `-hillOnly`, `-peakOnly`,
`-lookOnly`, `-infernalOnly`, `-cityZoomOnly` and the 18 rule-check sets still pass. `pictures/` has the result. csc-built
DLL; not hand-played. Square-map saves and land under the mist keep the old cone.
