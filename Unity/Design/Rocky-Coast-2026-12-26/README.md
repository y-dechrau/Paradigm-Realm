# The rocky coast's ground, and names for the ruins (26 Dec 2026)

Two orders from the owner the same day.

## 1. The rocky coast (drawing only)

"the rocky coastline aesthetic, where its heavily pixelated in the background, please apply the same method as you have for the grass and desert aesthetic".

- Terrain 18 has a painted ground of its own (`LandGround.Crag`, `Bedrock`, `Slab`), at the pixel size of the grass and sand (`SandGround.Texel`) and in whole tones: salt turf, a little greyer than the meadow, with weathered bedrock showing through in low broken slabs. A pale edge to the upper left, a dark foot and shadow to the lower right, open cracks in about one joint in three (more looked like cobblestones), grass in the hollows, flecks of lichen.
- The ground under it, which shows where the painting thins out at a tile's edge, is the same rock (`PixelArt.LookBase`), and the low cliff at the water is whole tones in broad blocks (`LandGround.CliffTone`). The old squares are gone from both. Square maps keep the old ground.
- `SandGround.Noise` now takes a whole number of steps round the world, so the tones of a painted ground meet themselves at the ends of a round world (the desert's single loose grains still do not: the check that has failed since 23 Dec).
- The boulder pictures are unchanged.

## 2. What the ruins are called (words only)

"the ruins should be named like "Fallen Sky Elevator" as the civilisations dont know what it is at this time in history". Read by Claude as: a ruin is not named for what it truly is before a people could know. The owner was told of this reading.

| Until it is understood | Understood with | Then |
|---|---|---|
| The Buried Towers | Writing | Old-world city under the sand |
| The Hollow Towers | Engineering | Ruined city of the old world |
| The Door in the Stone | Education | Sealed vault of the old world |
| The Great Stump | Industry | Fallen sky elevator |
| The Giants' Kettles | Electricity | Old-world power station |
| The Fallen Star | Flight | Crashed space station |

`OldWorld.Folk`, `FolkSeen`; `World.OldSiteKnown`, `OldSiteCalled`. **Any player text about a site must use these.** The world editor keeps the true names.

## ChatGPT

`CHATGPT-ADVICE.txt`, `CHATGPT-REVIEW.txt`. Taken: warmer greys, broad slabs with few cracks, a calm cliff face, no needless work for each tile, noise that closes round the world, wording that suits plural names, a stricter check that no true name is given away. Not taken: true names hidden in the world editor (a tool for the owner). Left: at the very seam of a round world the thin rim under the painting may not match.

## Checked

`-ruleChecks` 20 sets pass (one asks that no true name is told before its technology). `-fullChecks`: only the two drawing checks known since 23 Dec fail. `-hudShot`: `-groundOnly` 6 (neighbouring rocky tiles and the two ends of a round world paint the same pixels; about 15 ms a tile on a worker thread, grass about 10), `-oldWorldOnly` 20, `-lookOnly` 17. Frame rate not measured. Compiled outside the editor (Unity signed out). Not hand-played.
