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
