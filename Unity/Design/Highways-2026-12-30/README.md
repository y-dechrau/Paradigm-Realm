# Free roads and paid highways (30 December 2026)

The owner, with pictures of the mini-map and the map at Ninth Well: "why does the mini map show that the capital isnt connected but the
main map clearly shows a road running from red shelf to ninth well?. do you think that certain roads should be highways? they are the main
arteries of the empire and should cost, but smaller roads shouldnt". Then: "Both: roads count over unclaimed land; free roads, paid
highways, economy tested".

## Rules

- **A road joins towns over the people's own land and over land nobody owns** (`TradeRules.RoadJoins`), unless an enemy unit stands on it.
  Rivers counted on own land only until later that day (`Map-Speed-2026-12-30`). In the owner's save this joined four of five cut-off towns.
- **Roads are free to keep**, bridges too.
- **A highway** (`Highways.cs`, `Tile.highway`, Worker job 7) is a road the player chooses to make one, from Engineering, in 2 turns a tile.
  - It costs 1 gold a turn for a tile and 2 for a bridge. The land's owner pays; on land nobody owns, its builder.
  - A land unit that begins its turn on one has +2 movement, unless it is at war with whoever pays. An ancient highway still gives +3 and is free.
  - A town joined to the capital by highway all the way (ancient stretches count, an enemy's do not) makes 25% more Trade, at least 1.
  - The player can turn a stretch, from town to town, back into plain road at once.
- **The game never makes a road of the player's into a highway.** Automatic workers lay roads only to a town, a port or a resource.
- Rivals plan one highway at a time, only if its trade pays for it and their budget has it to spare. A rival with no gold and a loss gives
  its highways up, stops work on any and plans none for 25 turns.
- A plan shows only what the player knows: land out of sight counts as it was last seen.

## Balance

Two costs replace the old road upkeep:

- the +1 Trade of a road on flat land comes from highways only (it would have paid to pave every field);
- the cost of a large empire is doubled (`ExpansionCost`: 6 towns 2 gold, 10 towns 14, 15 towns 44).

The owner's save at turn 150 (15 towns, 5 soldiers):

| | income | net a turn | trade | towns cut off |
|---|---|---|---|---|
| old rules | 239 | -17 | 209 | 5 |
| new rules, no highways | 253 | +123 | 208 | 1 |
| new rules, highways to every town they can reach (68 tiles, 74 gold) | 310 | +106 | 272 | 1 |

Automatic games, 160 turns, averages at turn 160 (old rules 9 player seats and 37 rivals, new rules 9 and 34):

| | towns | net a turn | gold held | technologies |
|---|---|---|---|---|
| player's seat, old | 4.6 | 12.2 | 558 | 18.2 |
| player's seat, new | 3.8 | 9.8 | 546 | 17.4 |
| rivals, old | 6.6 | 13.7 | 95 | 15.9 |
| rivals, new | 6.6 | 23.9 | 122 | 15.7 |

The automatic player built no highway by turn 160, and rivals very
few (0.6 gold a turn each), so a game with many highways is measured on the owner's save only. A large empire with few soldiers is still
clearly richer than before.

Six games of rivals alone, 170 turns: Warriors were 48% of all soldiers before and 37% after, and worked resources left unconnected fell from
36 to 12. `EmpireChecks` now judges rival armies over three games, because one alone swings widely (`-ecoWar` with `-ecoProbe`).

`-ecoProbe <folder> [-ecoSave <save>] [-soakTurns N] [-soakGame g] [-soakShift s] [-highwayBot]` repeats it.

## Screens

H plots a highway (H again: a plain road), also under "All orders" of a Worker; the panel beside the pointer tells tiles, turns, gold a turn
and the trade it would bring. On the map a highway is half as wide again as a road, with kerbs, in six looks by age. On the mini-map's Trade
routes it is a cream line, and a town's line follows it.

## ChatGPT

It reviewed the code, read-only, and named twelve faults. Eleven were mended: cost kept after land changed hands; an enemy's highway helping
in war; plans telling of land out of sight (two); rivals resuming after giving up; the Worker's own tile left out of the estimate; the trade
foretold being too high; resource roads never crossing a gap of unclaimed land; a lone highway tile not meeting the road beside it; tutorial
words; a bridge called a fort. A second look at the mending found five more: four were mended (a course crossing itself could leave a free
highway behind; the trade foretold betraying an enemy out of sight; a resource road doing the same; hill work reckoned too short).
Not taken: a highway's own picture on the old square maps, which no new game has, and saving a rival's 25-turn rest from highways, which a
reload forgets.

## Checks

`HighwayChecks.cs` (`-ruleChecks <folder> -only highways`); pictures `-hudShot <folder> -blurOnly -blurSave <save> -blurHighway`.
Not hand-played.
