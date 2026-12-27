# Civilisations begin spread over the land (27 December 2026)

Owner: "the civ distribution is all wrong, why if im playing a large map with only 3 other civs do all the civs start all clustered
together".

**The cause.** On round maps `World.ChooseSphereStarts` gave each civilisation the best farmland on the map and asked only for a gap of
about a ninth of the map's width. The best land lies in a few places, so everyone began there. In the owner's own saved game (Large,
Continents) the nearest rival began 14 hexes away on a map 108 across. Flat maps were already spread and are unchanged.

**The change** (`WorldClimate.cs`, `SpreadStarts`). The player's start is chosen as before. Each rival then takes the site farthest from
everyone else, and the rivals are moved in turn while that widens their gap. A site must have at least half the farmland score of the
map's best (`SpreadSiteShare`) and a habitable climate; among sites nearly as far as the farthest (`SpreadNearly`, 92%) the best land wins.
Only the menu's games are changed (`variedStarts`), so the fixed worlds of the checks stay as they were. Games already begun do not change.

**Measured** (`measured.txt`, `before-above-after-below.png`: white the player, red the rivals). Large round maps with four
civilisations, 15 worlds: nearest pair 11 to 21 hexes before, 20 to 51 after. Large with twelve: 11-12 before, 15-21 after. No home gateway was
lost. It adds about 20 ms to making a Large world and 0.35 s to a Colossal one with sixteen civilisations (9.0 to 9.3 s).

**Limit, kept on purpose.** All home civilisations still begin on the largest landmass, so that everyone can be reached before ships. On
archipelagos that landmass is small (30 to 47% of the land in the three measured), so starts there are closer (20 to 38).

**What it changes in play.** Rivals are met later, and early wars with them come later. Not tuned for; watch it in play.

**ChatGPT's review** (`CHATGPT-REVIEW.txt`). Taken: an even spread if all eight tries at a world fail (they would all have begun on tile
0,0; not known to happen); one shared work list; gateways and the Colossal map measured; checks for archipelagos and for the same seed
giving the same rivals. Not done: comparing the rivals' farmland with the player's.

**Checks.** `DiplomacyTechChecks` (in `-ruleChecks`): five land types. `-startProbe <folder>` (`StartProbe.cs`) measures 35 new worlds;
`-startOld` leaves the change out; `-startSave <file>` measures a saved game. `-fullChecks` takes `-only <set,set>` so that two copies can
share it. Engine checks only; not hand-played.
