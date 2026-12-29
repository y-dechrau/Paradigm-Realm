# The Earth as a map (29 Dec 2026)

Owner: "add a accurate scale earth as a map option. populate the biomes exactly as earth. resource distribution the same. ruins should also be placed in accurate areas".

New Game, Land, **Earth**. Always a globe; it keeps its own climate, and choosing Flat leaves it. Every tile takes its land from its own latitude and longitude, so shapes and distances are true at the size of a tile: about 1.2 degrees across on Colossal, 3.3 on Large, 10 on Tiny. Small maps have to simplify narrow lands, seas and islands. The land is the same in every game; the seed chooses who starts where, the smaller deposits and the wildlife.

## What is measured and what is painted by hand
- **Survey data** (Natural Earth 1:50m, public domain): coasts, lakes, rivers, glaciers, mountain ranges, and the named deserts, plains and basins.
- **By hand, from general knowledge:** the vegetation belts between those regions, which ranges are peaks and which are worn hills, the regions of the 88 resources, the straits kept open, the valleys where peoples can begin, and the places of the old cities. It is the real pattern at the scale of a tile, not a survey of every field and mine.
- **Changed for play:** passes through the ranges, one-tile rivers, two foods and copper, stone and iron near each start, sites moved up to about two and a half tiles where the true tile is taken. Sky elevators were never built: they stand on the equator, where one would have to.

## How it works
- `EarthData.cs`: the packed picture (720 by 360 cells) and river lines. Made by `prep.pl <folder with the five ne_50m files> <out>`; `draw.ps1` draws it. The downloads themselves are not kept in the project.
- `EarthWorld.cs`: the ground, straits and land bridges, volcanoes, rivers, reefs and rocky coasts. `EarthPlaces.cs`: starts, resources, about 165 sites of the old world.
- A ruin has its look-name until its people know what it was; then the card also gives the old name, for example "(London)". `earthRuins` is saved.
- Not used here: LevelUplands, HarmoniseBiomes, PlaceBalancedResources.

## Checked
`EarthChecks.cs` on Tiny, Medium and Large: known places have the right land, Europe-Asia-Africa and the Americas are each joined and apart, the Mediterranean and Black Sea can be entered by ship, every resource lies in its own region except beside the first towns, every ruin lies where the place lay, a save keeps the names, the coasts are identical in every game. All seven sizes are built and valid (`-earthProbe`): 0.4 seconds for Colossal. Not played through by a person.
