# A hundred automated games: errors, glitches and what to improve (12 December 2026)

Owner request: "run a 100 playthroughs both you and chat gpt and find any errors glitches, areas that can be improved."

## What this was, and what it was not

- **100 automated games of 300 turns**, set up as New Game sets them up (hexagon maps, barbarians, wild animals, materials, garrisons, statecraft, the parallel worlds), on Tiny, Small and Medium maps, 2 to 5 rivals, all eight difficulty levels. Tool: `Unity/Assets/Editor/PlaytestProbe.cs`; raw figures in `run/games.csv`, problems in `run/errors.txt`.
- **The player's seat was a simple bot.** It founds cities where the settler adviser suggests, lets cities manage themselves, sets workers to develop and scouts to explore, raises a few soldiers, and answers edicts, the pantheon and the traditions questions. It never uses diplomacy, religion, the city screen or gateways. **Nobody played these games by hand**, and nothing here says how the game feels.
- **ChatGPT cannot run the game** from its read-only seat. Its part was two independent reviews, kept here unedited: one of the rules and their numbers (`CHATGPT-CODE-AND-DESIGN-REVIEW.md`), one of these results (`CHATGPT-READING-OF-THE-RESULTS.md`). Claude checked its claims against the code before acting on any.

## Fixed during the run (all in the build)

| Problem | How it was found | Fix |
|---|---|---|
| **End Turn took 4.5 s** once your units had standing orders to a city ringed by enemies. Proving "no way in" searched the whole map, twice a unit, every turn. | Game 2 of the first run | A short look outward from the destination settles a walled-in goal at once (`GoalWalledIn`); your units plan round other units only within 6 tiles; an order blocked by units stops after 4 turns with a note. 26 s over six turns became 0.1 s. |
| **End Turn took 5 s** when auto-developing workers chose a tile across water, failed, and chose it again every turn. | Game 88 | Your workers only consider land they can walk to, and leave a tile alone for 10 turns after a failed walk. Gone. |
| **A rival's turn took 6.7 s** when 38 archers crowded one city and each searched for a way in. | Game 78 | After two soldiers find no way to a target, the rest stop asking that turn. Now about 1.2 s: better, not finished (see below). |
| **Saves that will not load: a city above size 40.** Nothing stops growth; the save check refused size 41. A rival's city reached 42. | 12 of 100 games | Limit raised to 400 (`MaxCitySize`). |
| **Saves that will not load: a Worker building a timber or stone camp** (job 6; the check allowed 5). | ChatGPT, confirmed | Check allows job 6. |
| **Passengers left standing on water** when an archer or catapult sank their transport. | ChatGPT, confirmed | Ranged kills now drown stranded passengers as melee kills do. |
| **A captured city kept its last owner's payments**: the conqueror inherited a paid building or was refunded another people's gold, timber and stone. | ChatGPT, confirmed | Payments are discarded on capture. |
| **Refitting units could march and fight** inside a stack, or shoot. | ChatGPT, confirmed | Left out of stack moves, attack groups and ranged attacks. |
| Three den faults (cleared by a move that never happened; a civilian leading soldiers did not clear; no animal limit). | ChatGPT, confirmed | Fixed and backed up earlier the same day. |

No game crashed and End Turn never threw an error in 100 games.

## What the hundred games show

Figures are medians across games unless stated.

### 1. Religious victory ends the game far too early
- A rival's faith "won the world" in **33 of 100 games**, median **turn 232** (earliest 132). The only other victory was one conquest. 47 games were still running at turn 300.
- At that point rivals knew about **22 of 99 technologies**. Most of the technology tree, three ages and the Transcendence victory are never reached.
- **Why** (ChatGPT's reading, checked against `Religion.cs` and `FaithWorld.cs`): a faith spreads by plain map distance and the parallel worlds lie two map rows below the home world, so it leaks into sealed worlds nobody has reached. Those converts count towards the faith's institution level (12 cities, 2 civilisations, capitals), while the bar is set only by the few home civilisations. A city converts at 60 pressure and founding gives 300. Victory needs half the home world's people and half the rival capitals (one capital in a three-civilisation game) for 20 turns, with no minimum age.
- The bot never founds or resists a faith, so a person would hold it off longer. The leak and the counting are faults whoever plays.

### 2. The game is very long for what happens in it
- Rivals' technologies: 7 at turn 100, 18 at 200, 29 at 300. Their age: Classical by turn 100, Medieval by about 250.
- Rival cities: 4.5 at turn 100, 6.3 at 300. Population triples over those 200 turns while city count rises by half.

### 3. Timber and stone never matter
- The bot ended with a median of **1,776 timber and 1,744 stone** unspent (up to 6,989). ChatGPT predicted this from the numbers: every city makes 1 of each a turn and a Dawn Granary needs 13 over the 16 turns it takes.

### 4. Gold piles up
- Rivals' treasury: 74 at turn 100, 657 at turn 300, income +31 a turn. No home rival was in debt for a single turn in any game. The bot held 2,458 at turn 300 (it buys nothing).

### 5. Wars are common and decide little
- Rivals began a median of 5 wars with each other per game; only 20 games lost any home rival and one ended in conquest.
- Rival armies are mostly archers (in game 78: 55 of 75 units, and 38 of 57). ChatGPT flagged the Archer as the best-value unit from its numbers: twice a Warrior's attack, the same service cost, and no retaliation at range.

### 6. A peaceful player is conquered at the upper levels
- The bot fell in 19 games: none of 39 at levels 0 to 2, 3 of 12 at Steward, 7 of 12 at Ascendant, median turn 136. It is a weak, passive player, so this says rivals will finish off a weak neighbour, not that the levels are unfair.

### 7. Smaller findings
- **A rival with no city** at turns 70, 170 and 180 in three games: it survives on units alone and never resettles.
- **Settlers standing with nowhere to go**: the bot's settlers waited a median of 22 unit-turns a game, up to 525.
- **Rivals go hungry**: a median of 8 nation-turns short of rations per game, up to 75; city disorder up to 80 city-turns.
- **Parallel-world peoples never die and never change**: all 21 alive in every game.
- **Turn time** after the fixes, measured in the editor without drawing: about 0.25 s at turn 300 on these map sizes; about 1 s with ten peoples to a world.
- Dens and animals behaved: 2 to 3 dens, animals steady at about 60, falling to 45 by turn 300 as the Ice Age kinds die out.

## Second run after the religion fix (55 of the same games)

After the first run the owner approved one fix and a re-run: faith could spread, and count towards a religious victory, in worlds still sealed behind an unopened gateway. `FaithRealms.cs` now stops that (`FaithCanPass`, `HomeWorldCity`; checks in `FaithRealmChecks.cs`). The same hundred games were started again; the owner stopped the run at 55 so other work could go on. The figures below compare those 55 games with the same 55 in the first run. Output is in `run-2/`.

| | First run (games 1 to 55) | Second run (games 1 to 55) |
|---|---|---|
| Rival wins by religion | 23 | 24 |
| Median turn of that win | 235 | 235.5 |
| Earliest | 132 | 132 |
| Still playing at turn 300 | 21 | 21 |
| Bot player destroyed | 10 | 9 |
| Conquest | 1 | 1 |
| "Invalid world" errors | 4 games | none |
| Slow turns (over 4 seconds) | 9, in 5 games | 3, in 2 games |
| Rival alive with no city | 1 game | 2 games |

What this shows:

- **The leak is closed.** No game produced an invalid world, where four of these 55 did before.
- **It was not the cause of the early religious victories.** Rivals win by religion exactly as often and exactly as early. Five games ended differently (two became religious victories, one stopped being one, one moved by 14 turns, one bot survived), which is the ordinary scatter of a changed rule, not a trend. The bar itself is too low: half the home world's people and half the rival capitals, held for 20 turns, is reached by about turn 235 in more than four games in ten. The owner then had it raised (12 Dec): 65% of the people, two thirds of rival capitals rounded up, held for 40 turns. These figures are all from before that change; the next section measures it on 20 games.
- **Slow turns** are fewer partly because some were fixed during the first run, so that row is not a like-for-like comparison. Games 26 and 44 still have turns of about 4.5 seconds.
- **"Rival alive with no city"** still happens (games 42 and 47) and is still open.
- Cities, technologies, treasuries and unspent timber and stone at turn 300 are within a few percent of the first run.

Not covered: games 56 to 100 were not re-run.

## Third run after the bar was raised (the first 20 of the same games)

The owner asked for a short measurement of the raised bar (65% of the people, two thirds of rival capitals, held 40 turns). The first 20 of the same games were played again, 300 turns each. Output is in `run-3/`. No errors and no turn over 4 seconds.

| The same 20 games | First run | Second run (old bar) | Third run (raised bar) |
|---|---|---|---|
| Rival wins by religion | 6 | 7 | 4 |
| Turns of those wins | 194, 201, 205, 206, 232, 280 | 194, 201, 205, 206, 250, 280, 290 | 214, 221, 270, 300 |
| Median | 205.5 | 206 | 245.5 |
| Still playing at turn 300 | 11 | 10 | 12 |
| Bot player destroyed | 2 | 2 | 3 |
| Conquest | 1 | 1 | 1 |

What happened to the seven religious wins of the second run:

- **Four still happen, each exactly 20 turns later** (194 to 214, 201 to 221, 250 to 270, 280 to 300). Twenty turns is the longer hold and nothing else: in those games the winning faith already had 65% of the people and two thirds of the capitals at the moment it had half of each, so those two parts of the raise made no difference there.
- **One was stopped by the higher share or capitals** (game 3, a win at turn 205 before): the game was still being played at turn 300, 95 turns later.
- **One was held off long enough for the game to end another way** (game 15, a win at 206 before): the bot player was destroyed at turn 277.
- **One cannot be told** (game 14, a win at 290 before): with the longer hold alone it would fall at 310, after these games stop.

Reading: religious wins fell from 7 in 20 to 4 in 20 and the usual win moved from about turn 205 to about turn 245. That is better, but a rival's faith still takes the world before turn 225 in two games of twenty, and where it wins it is the hold, not the people or the capitals, that slows it. Twenty games is a small sample: the direction is clear, the exact share is not. Everything else (cities, technologies at turn 300) is within a few percent of the earlier runs; the bot's treasury at turn 300 is about a tenth lower, on twelve games.

If the owner wants religion rarer still, the measurements point at what would bite: a minimum age or number of technologies before a faith can win, or a slower spread, not a higher share of the people.

The owner then asked for the rule to be the player's choice on New Game (12 Dec): Off, Late (the standard bar, not before the Industrial Age), Standard (the bar measured above) and Early (the bar of the first two runs). Late has not been measured in whole games.

## Found by ChatGPT, checked by Claude, not yet fixed

| Finding | Claude's check |
|---|---|
| Catapults and War Galleys never pay their timber (raised on Forces, which charges none). | Confirmed: `Forces.cs` never touches timber. |
| The settler adviser scores resources you cannot use yet. | Confirmed: `AssessSettlement` uses `TileYield`, cities use `EffectiveTileYield`. |
| The treasurer's "lower science" advice ignores the tax change that follows. | Confirmed by reading `DebtAdvice`. |
| A stack can board a ship beyond its capacity; ships sharing a tile take each other's passengers. | Not yet checked. |
| The military share of trade can count twice (a Scout in a city and the national arms line). | Not yet checked. |
| Two separate Workers can put a farm and a mine on one tile. | Not yet checked. |
| Unfed Workers still add work inside a team. | Not yet checked. |

## Design changes worth deciding (both reviews agree on the first four)

1. **Religion:** stop faith crossing sealed worlds; count only home-world cities and capitals towards the institution; then raise the bar (ChatGPT suggests 65% of people, two thirds of capitals, 40 turns, and a minimum number of technologies). Re-run the hundred games afterwards.
2. **Materials:** take timber and stone off basic buildings and keep them for walls, workshops, bridges, ships, siege engines and wonders, where they can be a real choice.
3. **Archers:** give them a cost for shooting at two tiles, or the rivals and the player will field little else.
4. **Something to spend gold on** late, for the player and the rivals.
5. **The opening** (ChatGPT, from the numbers; not measurable with a bot): a second city can make both cities "cut off" at once; Dawn buildings cost double (a Granary is 16 turns at 5 shields); debt bites on the first unpaid turn; hunters come from turn 8 and camps from turn 12 even on the easiest level.
6. **Research cap** (ChatGPT): science above the per-turn cap is thrown away without saying so.
7. **Centralised rule** gives +40% science, shields and gold at up to three cities, which is the size of most early empires.

## Still open

- Rival war moves are still about 1.2 s a turn in the worst game, and "hunting animals" 0.4 s.
- The run should be repeated after any religion change, and to turn 600, recording each victory requirement.
- Nothing here was hand-played.
