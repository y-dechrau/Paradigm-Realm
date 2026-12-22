# World achievements, the fantasy world's creatures, and a comb through both new worlds (22 December 2026)

Owner's order: "the player cannot play as a civilisation from another world until they have become dominant of that world. this
should be an achievement. on achieving the user can then access those civilisations in the new game menu. please go through both
new worlds with a fine tooth comb. recheck everything. look for any glitches and fix. add new wild animals into the fantasy realm
the wild animals in the home world should not appear in any of the other worlds", with a list of fantasy authors as inspiration.

No save version change: `World.masteries` loads as 0, animal kinds are appended.

## 1. Two achievements open the other worlds' peoples (`WorldMastery.cs`)

| Achievement | Earned by | Opens on New Game |
|---|---|---|
| Sovereign of the Fantasy Realm | Leading a people that is not an elf, orc or dwarf people against elf, orc and dwarf rivals: hold at least 3 towns, more than half of all the people in the world's towns, and half the rivals' capitals (rounded up). Winning that game by Conquest also counts. | The Elves, Orcs and Dwarves pages |
| Sovereign of the Infernal Depths | Hold at least 2 towns in the Depths, more than half of all the people in its towns, and half its demon peoples' capitals (at least one). | A new Demons page |

- The rule is `World.MasteryOf(which)` (a `MasteryState` with the counts), reckoned in `World.MasteryCheck()` at the start of
  `CheckVictory`, so it is tested wherever a victory is. What a game has earned is saved in `World.masteries` (one bit each).
- What this computer has earned is kept in PlayerPrefs `RealmWorldMastery` by `RealmGame.MasteryWatch`, which shows the
  achievement panel (`DrawMasteryPanel`) once. A save that had earned one grants it on loading.
- The Victory page lists both achievements with where the game in play stands (`DrawMasteryStatus`).
- New Game (`SetupCivUI.cs`): five pages, Kingdoms / Elves / Orcs / Dwarves / Demons. A locked page has a padlock on its tab,
  shows its ten leaders dimmed, says what the achievement is and how to earn it, and its Next button does nothing.
  `StartGame` refuses a locked people as well. The world page's Rivals choice is untouched: it is how a kingdom reaches the
  fantasy world.
- **A demon people is led as a people settled on the home world** (`Nation.homeBorn`), exactly as the elf, orc and dwarf
  peoples are. Starting the player inside the Depths was looked at and left: starting units, the first turn's sight, conquest,
  religion and the tutorial all assume the player begins in the home world.
- **Development runs never read or write the owner's record**: with `-hudShot` and the like every people is open
  (`masteryOverride`), and the probes try the lock by hand. `-allPeoples` on the command line opens every people for a normal run
  without earning anything; it writes nothing.

Decisions taken here that the owner may want changed: the thresholds (3 towns / 2 towns, more than half the people, half the
capitals); one achievement for the whole fantasy realm rather than one for each of elves, orcs and dwarves; demons starting on
the home world.

## 2. Each world has its own wild creatures (`FantasyCreatures.cs`)

`Fauna.Of(kind)` and `World.FaunaAt(tile)` are the one rule: the home world's animals (0-12) live only on a home map of the
kingdoms, the fantasy world's (20-27) only on a home map that is the fantasy world (`World.FantasyLand`), the Depths' (13-19)
only in realm 3. No other world has any. `AnimalGround` asks it for every step and every spawn.

| Kind | Creature | Attack / defence / moves | Lives on | Nature |
|---|---|---|---|---|
| 20 | Glimmer hart | 0 / 0 / 3 | Glimmer meadow, Lavender heath, Amber fanveld | timid: never fights, runs |
| 21 | Shellback ox | 1 / 2 / 1 | Heather downs, Glimmer meadow, Amber fanveld | grazer |
| 22 | Barrow wolf | 1 / 0 / 3 | Frost heath, Frostlace wood, Lavender heath | hunter, in pairs, has dens |
| 23 | Bellcap strider | 1 / 1 / 2 | the three woods, Glasscap hollow | grazer |
| 24 | Mire lurker | 2 / 2 / 1 | Mirror mire, Stiltroot shallows, Silverrun vale | hunter that never leaves the water's edge |
| 25 | Dusk lynx | 2 / 1 / 3 | the woods, Glasscap hollow, Frostlace wood | hunter |
| 26 | Lantern moth | 0 / 0 / 3 | Glasscap hollow, the woods, Glimmer meadow | timid |
| 27 | Scree drake | 2 / 2 / 2 | Heather downs, Opal sands, Shardfields | hunter |

All are our own: none takes a name, creature or term from the authors the owner listed. What was taken from that kind of
fiction is the tone: a grim wolf of the barrows and a thing in the mire from folklore, shelled beasts of burden and glowing
spirit-like creatures from worlds where nature is strange, a small drake rather than a great dragon. Every existing rule holds:
none is stronger than a Warrior, none enters borders, nothing is paid for hunting them, grazers outnumber hunters three to one.

- Dens in the fantasy world are the barrow wolf's (`DenRules.Den`, `Beasts`).
- **Older saves**: a fantasy game saved before today holds the home world's animals. On loading (`World.SettleFauna`) each
  becomes its counterpart (`Fauna.Instead`: hunter to hunter, grazer to grazer, crocodile to mire lurker) and wolf or hyena
  dens become barrow-wolf dens.
- Pictures: `Resources/Sprites/animal-20..27` (one SpriteCook sheet, 12 credits, 418 left; `cut.ps1`, `sheets`,
  `pieces-as-cut`, `pieces-review.png`). Stills only, no walking or attack clips. **Unity is signed out, so the eight are also
  loose files in `ParadigmRealm_Data\Units` of both `BUILDS\0.29`; delete after an editor build.**

## 3. The comb through both worlds

ChatGPT audited the code of both worlds (its report is the second half of `CHATGPT-ADVICE.txt`); each finding was checked
against the code before anything was changed.

Fixed:

| Fault | Where |
|---|---|
| Demon peoples' starts turned water, peaks and ice beside the capital into terrain 17, which has been Magma fields since the Depths were built: their first Worker and Warrior could stand burning. Now Cinder plains, and no capital on magma. | `Realms.cs` `AddNatives` |
| Clearing Bloodroot forest left the home world's grassland number, shown as "Cinder plains" but unknown to Cinder Husbandry. Now terrain 20. | `World.ClearedAt` |
| The gateway's emergency clearing in the Depths used the home world's grass and jungle numbers. | `Realms.cs`, `GateSites.ClearingForGate` |
| With Satellites every tile of the Depths counted as in view while none of it was learned, and rivals with Satellites "saw" units there for first contact. Satellites now watch the home world only. | `World.SkySees`, visibility cache, `RevealOne`, `DiplomacyDeals` |
| A creature of the Depths could appear exactly 5 tiles from the gateway, and the second cinder hound of a pair anywhere beside the first, past the gateway rule and past the creatures' limit. | `DepthsSpawnGround` |
| The Depths' creatures used up the home world's den budget. | `Dens.cs` |
| Routes kept avoiding magma after Cooled Paths made crossing it harmless. | `World.cs` route cost |
| Research cards still promised research agreements at Writing and defensive pacts at Code of Laws; since 21 Dec they wait for Education and Feudalism. | `WorldContent.cs` |
| Local knowledge listed the Resonant family and the synthesis of both, which a game with only the Depths can never learn. Shown only when the game has such a world or the player already knows something of it. | `DimensionUI.FamilyShown` |
| The gateway report said "1 less for your people" when both discoveries are known and the loss is none. | `DimensionGates.cs` |
| Earth's land names in the fantasy world and the Depths: citizen placing, the Found prompt, "cannot cross", route problems, the old tile line; "volcano" in the burn note and the combat preview (`World.BurnPlace`). | several |
| An elf, orc, dwarf or demon player's game was marked "real world" by its catalogue number. | `World.New` |
| The animal showcase probe placed its soldiers by the size of the whole catalogue. | `RaiderShot.cs` |

Looked at and found sound (ChatGPT's list): the animal tables at their new length, the fourth lore family in the save rules,
fantasy resources never in the Depths, skin caches cleared on changing world, yields of unowned Depths land, start resources,
trade network, barbarians, conquest counting, the world strip, the tutorial, the exchange of maps.

Put to the owner and decided the same day ("Remove it"): **a soldier who kills a wild creature no longer earns a victory
towards promotion**, in any world (`AnimalAttacks`, `FightAnimal` in `Wildlife.cs`). It had been so since November; ChatGPT
asked whether promotion counts as a hunting reward. Victories over raiders and camps are unchanged.

## What ChatGPT advised and what was done with it

Taken: the two achievements and their three conditions, the Conquest route for the fantasy realm, one achievement per world,
PlayerPrefs for keeping it, a memory-only override for development runs, demons led as a home-born people, the fifth page with
a padlock and a disabled Next, re-checking the choice in `StartGame`, one predicate for whose creatures live where, the audit's
findings above.

Not taken, or changed: its eight creatures (among them a "Bellcap Sprite" and a "Mire Hag", small people rather than beasts)
were replaced by eight animals of our own, already painted; it advised no dens in the fantasy world, and the barrow wolf was
given them; it advised removing a fantasy save's home animals on loading, and they are turned into their counterparts so the
map is not left empty; it advised walk and attack clips, which were not painted.

## Checks

- `-ruleChecks`: 18 sets pass, with new `MasteryChecks` (both achievements earned and refused, saved, a demon people led)
  and `FantasyCreatureChecks` (tables, three seeds of a fantasy world and of a kingdoms' world after 30 and 70 turns, older
  saves), and two more lines in `InfernalChecks` (the gateway's five tiles, the limit with pairs).
- `-hudShot <folder> -setupOnly`: presses the five pages, tries the lock, the achievement panel and the Victory page, and
  photographs the eight creatures (`fantasy-creatures.bmp`).
- Not done: no whole game was played to either achievement; nobody has played a demon people; the creatures' numbers are first
  guesses; csc-built DLL, not a Unity test run; not hand-played.

## Second sweep (22 December 2026, evening)

Owner: "do another check for any glitches or errors please be even more methodical". Four separate methods, so that each could
catch what the others miss.

**1. Automated games** (`SoakProbe.cs`, `-soak <folder> [-soakTurns N] [-soakGame g] [-soakShift s]`). Games set up as New Game
sets them up, played in the built game with nothing drawn by the hundred-game probe's bot: a kingdom, an orc people and two
demon peoples as the player, against kingdoms and against elves, orcs and dwarves, on three map sizes; every gateway is opened
at turn 30 and a party of the player's set down in the Depths. After every turn it tests the save rules and about fifty other
conditions (each creature in its own world, none in a town, on water, on a unit or staying inside borders; dens; no people
dealt twice; no barred soldier; land numbers and land names of each world; notes with words that must never appear; the
achievements' reckoning), and every tenth turn saves, loads and compares. 45 games of 130 to 250 turns were played (the first ten before the fixes below, the rest after). It is not
a player and not the hundred-game run.

**2. ChatGPT's second audit** of the two commits (third part of `CHATGPT-ADVICE.txt`) and **3. an independent review by a second
Claude** with no knowledge of the first review. **4. The whole of the engine checks** (`-fullChecks <folder>`, the six sets
Unity's menu runs), which had not been run since Unity signed out on 19 December, and all 33 screen tests (`-hudShot <folder> -<name>Only`).

Faults found and fixed:

| Fault | Found by | Fix |
|---|---|---|
| Demon peoples founded towns on Magma fields (5 of the first 10 games); their own guards burned every turn and never healed. The same was possible on a volcano at home. | games | No town is founded on burning ground (`SiteReason`, so the adviser and rivals never choose it); in a town already standing there nobody burns. |
| A creature that borders grew round stood inside them for good, since no step on owned land is open to it (every game, both worlds). | games | It walks out to the nearest open ground within 4 tiles, or leaves (`World.LeaveBorders`). |
| Development runs were kept off the owner's achievement record by a field of another file of the same class; C# does not promise which is set first, so an editor build could have let a test run write the record. | both reviews | Read from the command line itself (`MasteryAtStart`). |
| An achievement earned while a full page was open was written down only when the map was next drawn. | Claude review | `MasteryWatch` runs before every page. |
| Loading did not remove a creature or den left on water, a peak or in a town (land changed in the world editor). | ChatGPT | `SettleFauna`. |
| Satellites' research line still said "Reveal the whole map". | ChatGPT | "Reveal the whole of the home world". |
| The Depths achievement's wording said "Pass the gateway" and "lie beyond a gateway", before the player has learned what the landmarks are. | ChatGPT | "Find the way into the Infernal Depths", "can be reached in every new game". |
| Four engine checks were out of date and failing: an animal kill expected a victory; the animal limit counted the Depths' creatures; the save check mistook local knowledge's list for an old map list; two counts of offered civilisations predated the Jade Dynasty and Serpent League portraits. | full checks | Checks corrected. |

Looked at and left, for the owner:

- **One engine check still fails, and did before today's work**: in its one old-rules test game on a flat map a home rival has
  a single town at turn 40 (size 3, no gold, building nothing). Ten games set up as the menu sets them up had no rival with
  one town at turn 80, so it was not chased further.
- A rival that has lost every town but keeps a unit is still counted alive (3 of 45 games). Long-standing; Conquest does not
  wait for it.
- ChatGPT: an achievement earned in a game played with `-allPeoples` is kept if that save is later loaded normally; and the
  Conquest route can still give the fantasy achievement after another victory has ended the game and the player plays on.
  Both left: in each the player has in fact done what the achievement asks.
- Creatures of the Depths may wander up to the gateway after appearing 6 or more tiles from it; the rule is about where they
  appear.

Not done: Unity's own test run (signed out); nobody played by hand; the bot never earned an achievement, so that path is
covered by `MasteryChecks` only.

Screen tests: seven of the 33 failed at first. None was a fault in the game: each was a test that an earlier change had left
behind, and each was corrected and now passes (`landmark`: a pair whose far end is an Iris in water is named by that end, since
20 Dec; `makeWay` and `realmMenu`: a game has one gateway and one other world since 19 and 22 Dec; `report` and `valley`: a pact
laid by hand ignored the technology it waits for since 21 Dec; `wood`: the left click on outlying woodland was taken out on
27 Nov, and a click was sent in the wrong units; `stageOne`: the route's goal turned out to be held by another people, so the
unit rightly stopped beside it).

End state: `-ruleChecks` 18 sets pass; `-fullChecks` passes diplomacy, empire, strategy and settlement, and foundation and
content but for the one line above; 33 of 33 screen tests pass.

## The rival that stayed at one town (owner: "Trace it", 22 Dec, night)

The one engine check still failing was traced with a new development switch, `-traceFlat <folder>` (one line a turn on each
home rival of that check's game, under the old rules and under the menu's).

Cause: the rival's capital had 1 spare food, so it stayed at size 1 for sixteen turns and could not train a Settler. Under the
old rules, where a town trains its own soldiers, it trained four Warriors meanwhile. Their upkeep took it to 5 gold a turn of
loss and an empty treasury by turn 17. A one-town people waits for 5 gold before its first Settler, and a people losing gold
with under 15 in hand builds nothing, so it built nothing for good.

Fix (`ShouldTrainSettler`): a people with one town, an empty treasury and a loss each turn no longer waits for the 5 gold. The
rule "a poor treasury delays expansion" otherwise stands (a first attempt that dropped the wait whenever income was negative
broke that check and was narrowed). In the traced game the rival now founds its second town before turn 40.

Under the menu's rules the same rival was never trapped: soldiers are raised by the nation within its service limit, so it had
two Warriors and 21 gold at turn 16. The fix applies there too, as a safeguard.
