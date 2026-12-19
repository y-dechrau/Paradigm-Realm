# Other worlds locked out; elves, orcs and dwarves on the home map (19 Dec 2026)

Owner decisions, 19 Dec 2026: "lock out all the other worlds and look at adding one by one", then "focus on the fantasy
world first, with the orcs, dwarves and elves in them ... think of a way I can play it through with these civilisations".

## What a new game is now

- **The home world alone.** No other world is made, none of its peoples, and no gateway stands on the map.
- **Older saves are untouched** and keep the worlds they were made with.
- **One switch per world**: `World.WorldsInPlay` in `Realms.cs`, one bit to a world (`World.WorldBit(r)`), all off. Adding a
  world's bit brings that world, its gateway and its peoples back into new games. `-allWorlds` on the command line gives
  every world again for development runs. `World.New` called alone still makes all seven, so older checks and the editor
  probes behave as before.

## Playing with the elves, orcs and dwarves

- **New Game, first page:** four pages of cards, Kingdoms, Elves, Orcs, Dwarves. Each species page shows its ten
  civilisations with their portraits, traits, ability, unit, building, weakness and lore. Choose one to play as it.
- **New Game, world page:** "Rivals: Kingdoms / Elves, orcs and dwarves" (where the sealed worlds' slider was). Choosing a
  species civilisation switches it to elves, orcs and dwarves; it can be switched back, and a kingdom can be played
  against them. Rivals are dealt one species in turn, so six rivals are two of each.
- **They are full home civilisations:** they found cities, research, trade, make pacts, go to war, can be conquered and can
  win, exactly as the kingdoms do. They keep the ability, unit, building and weakness written for them.
- **Unit pictures:** each species has its own Settler, Worker, Scout, Warrior, Archer, mounted soldier and siege engine.
  Every other unit (Spearman, ships, Priest and so on) wears the ordinary picture.

## Measured (rules only, outside Unity, Large map, 6 home civilisations, same seed)

| Turns | All seven worlds (76 civilisations, 100,872 tiles) | Home world alone (6 civilisations, 12,420 tiles) |
|---|---|---|
| 1-50 | 150 ms a turn | 6 ms a turn |
| 50-100 | 457 ms a turn | 24 ms a turn |
| 100-150 | 624 ms a turn | 32 ms a turn |

Drawing and the screen's share of End Turn are not in these figures. Save size was not measured (it needs Unity); the map
a save holds is an eighth of the size.

## Checked

- `WorldsLockedChecks` (new): a locked-out game is the home world alone; elf, orc and dwarf rivals are home civilisations,
  count for conquest, found cities and research; eighty turns stay valid; one world switched back on makes only that world.
- `EmpireChecks`, `DimensionChecks`, `FaithRealmChecks`, `TutorialChecks` pass against the same code outside Unity.
- `-hudShot <folder> -setupOnly`: 40 probes pass, among them the three species pages, the rivals choice and a game begun as
  an orc civilisation with elf, orc and dwarf rivals. Pictures in this folder.
- ChatGPT reviewed the code read-only: no rule regressions found. Taken: a people already at home is not also placed in its
  world; the Realms screen and New Game count only worlds that exist. Not taken: making the development photo run work
  under `-allWorlds`.

## Not checked, and known gaps

- Unity was signed out, so the full Unity checks (`RealmTools.Checks`, with `ContentChecks` and `GateSiteChecks`) did not run
  and the build carries a compiler-made `Assembly-CSharp.dll`.
- Not hand-played. In the eighty-turn check game one elf civilisation was conquered by a neighbour before turn 80.
- The elf, orc and dwarf civilisations were written for other worlds: their abilities are unbalanced against the kingdoms.
- In a game with no other world these stay as they are and do nothing: the Realms entry on the left (it shows the world
  map), the Gatekeeper's Key wonder (never offered, it needs a gateway nearby), the Court's painted backdrop.
- The tutorial skips "Strange places" in order, but the lesson book still lists it.

## Walk-through pictures

The `walkthrough` folder holds eleven pictures in play order, taken by `-hudShot <folder> -setupOnly` in a copy of the build: the main menu, the Kingdoms, Elves, Orcs and Dwarves pages, the world page with the Rivals choice, an orc capital at turn 26, orc units close up (one of each kind with its own picture, set down by the test), the capital's city screen, a dwarf rival's town seen by a Scout the test set beside it, and the Court with that rival's leader. The world page picture shows the settings the test had pressed, not the defaults.
