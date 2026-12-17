# Hills as land (owner, 17 December 2026)

The owner: a hill must not get larger when a city is founded on it, and the hills "dont synergise together ... they look like a
print of something straight on the map". Every hill tile used to be a cut-out picture with its own outline and flat base, so
neighbours could only overlap, and a hill town was one picture on a larger crag of its own.

- **`HillRelief.cs`** works out one height for every point of the map from the hill and mountain tiles round it (summits a little
  off centre, ridges along the region's own direction, low passes across it, spurs, crags, ledges) and paints each tile's share:
  light from the north-west, rock where it is steep, no outline, fading out at the foot. No Unity types; C# 5.
- **`HillReliefMap.cs`** keeps a picture and a set of places per hill tile, painted on worker threads. Trees, a farmhouse and a
  town's buildings stand on the ground at those places. Only land the player has seen is used.
- **Towns** are separate buildings (`Resources/Look/build-<dawn|classic|medieval|industrial|modern>-0..7`: 0-3 houses, 4 a larger
  house, 5-6 lesser civic buildings, 7 the great one), the great one on the summit and more down the slopes as the town grows.
  Walls are painted with the land and follow it. **The height never depends on the town, wall, road or farm**: keep it so.
- **Ground tones** of hills and mountains shade into each other (`PixelArt.HighToneAt`); dry hills take the colour of the country
  round them (sand, savanna, steppe, wasteland).
- **Checks:** `HillReliefChecks` (neighbours share one height; a town changes nothing; farming changes colours only) and
  `-hudShot <folder> -hillOnly` (`range-*`, `found-1-before`, `found-2-after`, `found-3-grown`).
- **Art:** `sheets/` (SpriteCook, 90 credits, 2,094 left), cut by `cut.ps1`.
- The older stamps (`hill-*`, `down-*`, `hilldry-*`, `hillsnow-*`, the wooded ones and `hilltown-*`) are no longer drawn on the map
  but stay in the project.
