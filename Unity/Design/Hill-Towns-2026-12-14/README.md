# Hill towns, wooded hills and the world's geography (owner orders, 14 Dec 2026)

The owner sent four screenshots of version 0.29 with these orders:

1. "if a player/ai builds a city on a hill the hill should remain and the city should adapt to the hill. use sprite cook to
   design multiple options of an organic town/city developing on a hill. use examples like machu pichu".
2. "make these symbols smaller and fainter. use civilisation as a guide" (the tile yields), and "integrate woodland onto
   suitable hill designs use spritecook".
3. "rocky coastline can only exist where land meets an ocean. approach this as if you are the worlds greatest geographer".
4. "hills dominate the vast majority of the map which isnt the case for the world in real life".

## What is in this folder

- `sheets/`: the first eleven SpriteCook sheets as they came (model gemini-nano-banana-3, 18 credits each, 198 in all).
- `sheets-same-hill/`: the crown design redrawn on one hill, which is what the game uses (five more sheets, 90 credits;
  2,310 left). The medieval sheet is a time-lapse of a single hill; the classical and dawn sheets are edits of it with only
  the buildings changed. `rejected/` holds two tries where the hill still grew. The first crown sheets in `sheets/` are unused.
- `cut.ps1`: cuts the sheets into pieces and writes the ones the game uses to `Assets/Resources/Look`. It uses
  `..\New-Look-Sample-2026-12-13\slice.ps1`.
- `pieces-as-cut/`: every piece before it was fitted.
- `options/`: the two designs that are **not in the game**, kept for the owner's choice.
- `overview-crown.png`, `overview-terraced.png`, `overview-ring.png`: the three hill-town designs side by side.
- `overview-wooded-hills.png`: the four kinds of wooded hill.
- `screens/`: the build's own screenshots (`-hudShot <folder> -hillOnly`).

## Three designs of a town on a hill

| Design | Idea | In the game |
| --- | --- | --- |
| **Crown** | The town climbs the hill and crowns it: a keep or temple on the summit, houses on ledges below, a path winding up. Hill forts, acropolis towns, Mont-Saint-Michel. | Yes, in all three ages |
| **Terraced** | Stone terraces cut into the slope with houses and plots on each step, stairways between. Machu Picchu, Pisac. | No: in `options/terraced-*` |
| **Ring** | Walls ring the hill in bands, one above another, the town between them. Ring forts, Italian hill towns. | No: in `options/ring-*` (one piece, `ring-open-2`, came back clipped at the top and would need redrawing) |

Each design has the three ages the flat towns have: dawn (huts and palisades), classical (white walls, red tile, a temple)
and medieval (blue roofs, grey stone), in the sizes and walled forms the game already uses. **The owner chooses**: one
design for every hill town, or a mix (for example by region or by civilisation). Swapping is a matter of renaming files:
the game loads `hilltown-<age><open|walled>-<n>`.

## How the game draws it

- A town whose tile is a hill, on the grey-rock or grassy hill art, is drawn with a hill-town picture
  (`LookSample.cs`: `LookHillTown`, `LookTownArt`, `LookTownWidth`, `LookTownRect`). No flat clearing or hearth smoke is
  drawn under it. **The hill never changes size** (owner, 14 Dec: "it doesnt make sense that as the city grows so does the
  hill"): all eighteen pictures show the same hill at the same scale, and a larger town covers more of it, from the summit
  down to the foot. Each is sized by its own pixels (`LookTownRect`), so do not scale hill towns by population. Every age
  has a large unwalled town on the hill (`LookHillTownName`).
- A town on a hill in dry or snowy country keeps the flat-town picture for now: there is no ochre or snow hill-town art
  yet. That is a decision for the owner (two more sheets each).
- A town the player only remembers (under the mist) is drawn as before, now with its hill beneath it.
- Wooded hills are one picture with the trees growing on the hill (`hillwood-`, `downwood-`, `hillsnowwood-`,
  `hilljungle-`, six of each), in place of three tiny stands of trees set on top.
- Tile yields: icons 8 units at normal zoom (were 13), drawn at 74% strength on a 16% shade (was a dark plate). A row that
  would be wider than its tile is given in figures.

## Geography (new worlds only; saved games keep their land)

- **Rocky coastline.** A cliffed, rocky shore is cut by ocean waves into hard, high ground. It is now placed only where
  the land has the open ocean beside it (a body of at least a sixtieth of the map, never a lake, a river or a small
  enclosed sea), with high ground at its back (hills, mountains, a volcano, or land that itself stands high), and mostly on
  headlands with ocean on two or more sides. Low muddy coasts (bog, mangrove) have none. Cold coasts scraped by ice may be
  rocky without high ground. Checked last of all in `World.New`, after starts and land bridges have changed the shore.
- **Hills.** Before: 21% of land on average (up to 34%), in unbroken blocks of up to 879 tiles. Now 9.9% (5.5% to 15.4%
  over 30 worlds), largest block 121 tiles. Hills are kept in three places: foothills beside a mountain range, the worn
  stumps of old ranges, and rare lone outliers. Other high land becomes the level land of its climate (plateau, steppe,
  tundra). Peaks are held to about 6% of land. Rivers still rise on what was high ground.
- No percentages of real-world landforms are quoted: a search found no dependable figures, so the targets are judgement.
- Measured with `Assets/Editor/TerrainCensus.cs` (`-executeMethod ParadigmRealm.TerrainCensus.Run -probeOut <file>`).

## Not changed, for the owner to decide

- **The Ashen Waste** (the orcs' world) has rocky ground with no ocean. Two orc peoples are written round it ("Coast of
  Teeth", "Pans of the Burned Shore"), so it was left alone.
- **Flat (square) maps** from older saves and checks keep their old scatter of hills; only their rocky coast rule changed.
- Fewer hills change how games go. In the two long test games the checks play, a rival was conquered by another earlier
  than before, and an undefended stand-in player was conquered at turn 112. No whole-game playtest was run (owner's rule).

## ChatGPT's review (read-only)

Taken: the rocky-coast rule is applied last, after starts and land bridges; the coast is judged from a snapshot so tile
order cannot change it; lakes and oceans are grouped the same way (sea, coral and sea ice are one body); foothills are
not counted across water; a row of yield icons wider than its tile becomes figures; the hill is drawn under a remembered
town; a wrong comment fixed. Not taken: counting hills near every city site and gateway sites (the checks that depend on
them pass); a decision on jungle against snow on a hill (snow wins, as cold country does elsewhere).

## Late ages: Industrial and Modern towns (owner, 14 Dec: "what would a late game city look like?")

Until now every town from feudalism on wore the medieval picture, however advanced its owner. Now:

- **Industrial Age** (`industrial-*`, `hilltown-industrial-*`): red-brick terraces with slate roofs, mills and smoking
  chimneys, a town hall with a clock tower, a railway station in the largest.
- **Modern Age and the Dimensional Age** (`modern-*`, `hilltown-modern-*`): houses and apartment blocks, blue glass towers
  and skyscrapers, asphalt streets, a stadium in the largest.
- Six pictures each, on the hill and on level ground: three sizes without walls, three with. A town that has walls keeps
  them as old stone walls round the newer town.
- The hill sets are edits of the medieval same-hill sheet, so the hill is still the identical hill.
- The age is the owner's completed ages (`World.Era` 3 and 4 or more; `LookLateAge`, `LookTownName` in `LookSample.cs`).
  Nothing else changes: drawing only.
- Sheets in `sheets-late-ages/`; `overview-late-level.png` shows the level-ground sets. SpriteCook's pixel mode returned
  the modern level-ground sheet too small three times (`rejected/` has the first); the one used was drawn full size
  (`modern-level-2048.png`) and scaled down, so it is a little smoother than the rest.
- Seven sheets, 126 credits; 2,184 left.
- Checked in `-hudShot <folder> -hillOnly` (`hill-64-industrial`, `hill-64-modern`, `hill-128-*`). Not hand-played: no
  game has been played into those ages to see the change happen.
- Not done: the city screen's own pictures and towns remembered under the mist still use the older art.
