# The old world: ruins, the opening page and Year 1 (25 Dec 2026)

Owner's order, in their words: "we need to get rid of all the ancient ruins, and replace with old world ruined cities, crashed space station etc like in my description. implement your idea with the year 1 idea".

## The premise

The owner's: humanity collapsed at the height of its technology, and the game starts a thousand years later. The collapse has no bearing on the other worlds. Claude's, accepted with the order: humanity had joined its whole world into one machine and forgotten how to live without it; the climate has only now healed enough for the wandering peoples to settle, which is why every people begins at the same time and at the same level; the ruins are feared, and open as a people learns.

## What is in the game

- **Six works of the old world** stand on the home world in the place of the ancient ruins (`OldWorld.cs`, pictures `Resources/Look/oldworld-1..6`): ruined city, crashed space station, city under the sand (desert only, and the only one there), power station (beside water where it can be), fallen sky elevator, sealed vault (on a hill where it can be). No kind is used again before the others that suit the land. There are as many as there were ruins: about one to 320 tiles, at least 8 apart.
- **They stay.** The old ruins vanished once explored. A site stands for good. Only a road can be built on it: no town, farm, mine, fort, camp or port.
- **They are searched twice.** The first land unit to enter searches the surface, with the same four finds and the same amounts as before (gold, research, a map, a veteran). The depths stay closed until whoever enters knows the technology below; then they give research worth half the cost of what is being studied, once. A people that already knows it searches both on one visit.

| Site | Depths open with |
|---|---|
| City under the sand | Writing |
| Ruined city | Engineering |
| Sealed vault | Education |
| Fallen sky elevator | Industry |
| Power station | Electricity |
| Crashed space station | Flight |

- **Names (26 Dec 2026):** until its technology is known a site is called by its look (the Great Stump, the Fallen Star); see `../Rocky-Coast-2026-12-26/README.md`.
- When the player's people learn one of these, a notice names the nearest site of that kind they have seen.
- The tile card says whether a site in sight has been searched; under mist it gives the name only.
- **An opening page** at the start of a new game on the home world, before the lessons. It does not mention the gateways.
- **Years are counted from Year 1**: 20 years a turn for 50 turns, 10 for the next 100, 5 for the next 50, then one. Turn 51 is Year 1001, turn 151 Year 2001, turn 201 Year 2251. It is worked out from the turn, so older saves show it too.
- Old wrongs between peoples from "before the first year" are now a camp burned or herds driven off, since there were no towns.
- **Unchanged on purpose:** the fantasy world and the worlds beyond the gateways keep their relic sites and pictures, and the fantasy world has no opening page.

## Saves

Version 50. The sites are saved as one short list (`World.oldSites`), not as fields on each tile. An older save's remaining home-world ruins become old-world sites when it is loaded; ruins already explored were gone from the save and cannot come back.

## Also fixed

Research found in a ruin was lost for the player when it was found during their own turn, because the player's own figure (`World.science`) was not raised with it. It now counts, on relic sites too.

## ChatGPT's reviews

`CHATGPT-ON-THE-PREMISE.txt`, `CHATGPT-REVIEW-plan.txt`, `CHATGPT-REVIEW-code.txt` (read-only; Claude has the main authority).

- **Plan, taken:** save version 50 and clear states, a shuffle of its own from the seed, sites off resources, land reserved for the site, the `science` fix, only a name shown under mist, a sunstone at the surface only. **Not taken:** making a people that already knows the technology come back for the depths, and explorers going out of their way to a site (they never did for ruins).
- **Code, all seven taken:** a sunstone found before its gateway is read no longer names a gateway; the gateway panel's hint no longer changes when a rival searches a site out of sight; the world editor will not build on a site, and flooding one removes it; keys do nothing while the opening page is up; buying a technology tells of the depths it opens as researching it does; when every technology is known the depths give 60 gold; restoring an autosave clears the opening page.

## Checked, and not

- `-ruleChecks`: 20 sets pass on the installed build. `-hudShot`: `-oldWorldOnly` 20 probes on the installed build; `-lookOnly` 17, `-tutorialOnly` 9 and `-setupOnly` 89 on the build before the review's fixes.
- `-fullChecks`, before two last changes to the test press only: the two known drawing failures of 23 Dec (grassland tones; sand where a round world meets itself), which stop two of the six sets, and nothing else (`full-checks.txt`).
- Three automated games (60, 90 and 90 turns; one on the home world of the kingdoms, two on the fantasy world), checked every turn with a save round trip every tenth: no problems. A copy of an older save (version 49) loads, is valid and plays on.
- Not hand-played. Not measured: what the depths do to the pace of research over a whole game. SpriteCook: 72 credits used, 226 left.
- Unity is signed out: the code was compiled outside the editor and the six pictures are loose in `ParadigmRealm_Data\Look` of both `BUILDS\0.29`. After an editor build, delete the loose copies.
