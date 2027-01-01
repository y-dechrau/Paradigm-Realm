# Current release: Advanced diplomacy — Stage 3

> **Planned design, not implemented:** see [CORE-DESIGN-16BIT.md](CORE-DESIGN-16BIT.md) for the agreed 16-bit core design and draft balance formulas, and [IMPLEMENTATION-PLAN-16BIT.md](IMPLEMENTATION-PLAN-16BIT.md) for the staged plan (including map sizes from Tiny to Massive), and [WORLD-AND-LOOK-DESIGN.md](WORLD-AND-LOOK-DESIGN.md) for the planned spherical world, realistic biomes and new terrain art.

## 1 Jan 2027, night: painted towns in the game; designs and measurements

- **Painted towns** of four families (desert, northern, felt and reed, eastern) in the Classical, Medieval and Industrial Ages are in the game, on level land, hills and rivers. `Unity/Design/City-Looks-2027-01-01`.
- **The Hushed Land**, a poisoned continent: three lands, two deadly trees, five creatures, sick and dead ground, rich ruins, Heavy Sand; on New Game Surprise (one world in twenty), Always or Never. **In the game**; every number a first guess, not hand-played. Not built: rivals raiding it early. `Unity/Design/Hushed-Land-2027-01-01`.
- **PC requirements** for a Huge map with 10 civilisations, measured. `Unity/Documentation/PC-Requirements-2027-01-01`.

## 1 Jan 2027, late: rivals overseas

- **Rivals look for land across the sea and settle it** (owner: "All far lands"): their Boats sail at last, a Galley crosses the open sea, and past their towns at home they found 1 to 4 more overseas by difficulty. They know only what they have seen. `RivalSeas.cs`; `Unity/Design/Rivals-Overseas-2027-01-01`. Measured in computer-played games; not hand-played.

## 1 Jan 2027, evening: ruined cities, no timber trade, fewer soldiers on a tile

- **27 ruined cities**, three states of decay for nine kinds of land. **Timber** is no longer traded, only built with.
- **Stacks**: three soldiers on open ground, four in a fort, five in a town, three ships. A town can be stormed from several sides at once.
- `Unity/Design/Ruined-Cities-2027-01-01`.

## 1 Jan 2027, later: four units, sharper farms, rivers that trade, peoples of other worlds can be met

- **Units**: Priest, Medic, Warrior and the stone-age Worker, painted and animated (`NewUnits.cs`). Other painted clips are not made.
- **Farms** at double the detail; farms on hills keep the hills' detail.
- **Rules**: no resource on an ancient road; defenders in the town list; settlements in other worlds see their land and answer a click;
  one river joins its towns after Sailing; the minimap joins narrow land; peoples of another world are met once that world is reached.
- **Passage** by a way the host marks on the map. **Wonders**: one town of each people; the losers' work becomes materials.
  **Training**: towns train side by side, a town's own orders one after another. **Explore** says why a boat stops.
- `Unity/Design/New-Units-2027-01-01`. The ruined cities followed the same day (above).

## 1 Jan 2027: smarter rivals, music while you play, towns of their own, every unit moves

- **Rivals** (`RivalWits.cs`): buildings, people, research, towns and army chosen by what they bring. Towns about doubled and science
  more than doubled at turn 160 against the old judgement in the same worlds. `Unity/Design/Smarter-Rivals-2027-01-01`.
- **Music** (`GameMusic.cs`): seven playlists chosen by the age, war and world on screen, read from a `Music` folder beside the game;
  the owner's theme plays until there are pieces. **The pieces are not made**: prompts for Suno in `Unity/Design/Music-2027-01-01`.
- **Towns** (`TownDress.cs`, `TownDressMap.cs`): every home-world people builds in its own materials and forms. Painted shapes of their
  own wait for the owner's yes (about 336 credits). `Unity/Design/City-Looks-2027-01-01`.
- **Units** (`UnitMotion.cs`, `UnitMotionMap.cs`): all 29 home-world types move, and all that fight have a blow or a shot, made in code
  where no clip is painted. The missing clips and their cost: `Unity/Design/Unit-Animation-2027-01-01`.
- Settings page made taller so that its Back button stays in view. Nothing new is saved in a game.

## 1 Jan 2027: a hellscape, touching borders, farms on one bank

Built (drawing only; no rule or save change): flat magma with a few volcanoes, the Depths repainted as a hellscape, one shared line where peoples' borders meet, farms that keep to one bank of a river, a smooth Back arrow. Record and checks: `Hellscape-Borders-Rivers-2027-01-01/README.md`. Not hand-played.

## 31 Dec 2026: thrones for the last two ages

Built (pictures; the only code change is the test). All ten First Peoples' leaders now sit on their own seat in the Court in the Modern and the Dimensional Age too, twenty new `court-<id>-e4/e5.jpg` (`First-Peoples-Ages-2026-12-30`). `-driveOnly -throneOnly` now looks at all six ages: 126 pass. Ennu's Dimensional seat was repainted once: a boat became reed floats. Not hand-played.

## 31 Dec 2026: Heska and Orven have their pictures

Built (pictures only; no rule or save change). The Underspan Folk (Heska Last-Across) and the Honeyoak Steads (Orven Softword) can now be chosen on the First Peoples page and met as rivals: a portrait for each of the six ages and thrones from the Dawn to the Industrial Age (`First-Peoples-Ages-2026-12-30`). Not hand-played.

## 30 Dec 2026: rivers that carry trade, a quicker map, no ruler of your own

Built (rules; no save version change; `Map-Speed-2026-12-30`). A river joins towns over own and unclaimed land once Sailing is known, as a road does. The main map and the mini-map are drawn much faster (worker threads and a time budget a frame): on the owner's save 131 frames a second standing still where it was 57-89, and the longest stop while moving over new land 33-72 ms where it was 113-542. The player's own ruler, stress and breakdowns are removed; the Court holds the six directives. ChatGPT advised and reviewed. Not hand-played.

## 30 Dec 2026: free roads, paid highways, and roads over unclaimed land

Built (rules; no save version change; `Highways-2026-12-30`). A road joins towns over the people's own land and over land nobody owns, and costs nothing to keep. From Engineering the player can make a road a highway: 1 gold a turn for a tile, 2 for a bridge, +2 movement for a unit that begins its turn on it, and 25% more trade for a town joined to the capital by highway all the way. Automatic workers lay roads only to towns, ports and resources, and never a highway for the player; rivals build one where it pays. In exchange the +1 trade of flat land comes from highways only and the cost of a large empire is doubled. Not built: highways' own picture on the old square maps. Not hand-played.

## 30 Dec 2026: trade routes as smooth lines, and an icon

Built (no rule or save change). The mini-map's "Trade routes" view draws each joined town's shortest way to its capital as one smooth gold line and other known roads as thin brown lines, in place of whole coloured tiles; rivals' ways use known tiles only (`Trade-Lines-2026-12-30`). The desktop shortcut has the owner's chosen gate icon (`Game-Icon-2026-12-30`); planned: the same icon inside the program at the next editor build. Not hand-played.

## 30 Dec 2026: one simple religion

Built (save version 53; `Religion-Simple-2026-12-30`). Faith fills a bar; a full bar is one of four choices in a game: a faith, then three teachings of three options each. Faith spreads by itself, along roads and trade; Shrines and Temples are ordinary buildings; one switch welcomes other faiths or keeps to your own; victory by faith asks for people and rival capitals only. One page without tabs. Removed: pantheons, the faith tree, church ranks, holy cities, missionaries, councils, holy war, traditions, practices, vows and the private gods test. Older saves keep their faiths and the faith they gathered. Not hand-played; numbers measured only in five test games.

## 30 Dec 2026: the First Peoples change with the ages, sit on their thrones, and two more are written

Built: a portrait for each of the six ages, a card at each new age, the player's own leader in State of the Realm, "Create your own" on the First Peoples page, and each of the eight leaders on their own seat in the Court for the Dawn to Industrial Ages. Written but waiting for pictures, so not offered yet: Underspan Folk and Honeyoak Steads (168, 169). Not built: thrones for the Modern and Dimensional Ages. See `Unity/Design/First-Peoples-Ages-2026-12-30`. Not hand-played.

## 29 Dec 2026: goals, rivals who march, leaders who remember, thin outlines, the Earth, the First Peoples

Four orders of the owner on one day; see `Driven-And-Leaders-2026-12-29`, `Thin-Outlines-2026-12-29`, `Earth-2026-12-29` and `First-Peoples-2026-12-29` in `Unity/Design`. The player has goals and a calling with a lasting gift; rivals gather, march and besiege; leaders demand, remember and say why; Religion has two tabs; the real Earth is a land type with its own biomes, resources and ruins; eight stone-age leaders have a tab of their own. Saves gain new fields with defaults; no version change. Checked by rule checks and pictures; not played through by a person.

## 29 Dec 2026: the city screen's darkened land

Owner: "Remove them" (hexagon lines), "Smooth it" (the stepped edge of the bright land). The city screen lays one shade over all its ground, with the border's own curve for an edge. See `Unity/Design/City-Land-Outlines-2026-12-29`.

## 29 Dec 2026: sharper roads

Owner: "Sharpen the roads". Roads of all six ages are drawn in fine whole pixels, meet without a gap at tile borders and run on unbroken over hills. See `Unity/Design/Road-Sharp-2026-12-29`.

## 29 Dec 2026: sharper farms

Owner: "i think the farm sprites need to sharpen up as well". Fields, farm tracks and gusts are painted at the screen's own pixels, with crisper furrows, hedges and trees, and the ground no longer shows in dots where tiles meet. See `Unity/Design/Farm-Sharp-2026-12-29`.

## Desert farms, mine, discoveries layer, ancient roads and boats (29 Dec 2026; no save change)

Built. Desert is farmed from Engineering; a new sharp mine picture; a mini-map layer for discovered ruins, gateways and landmarks; nothing is built on ruins; ancient roads work as roads, give +3 movement to a unit that begins its turn on one, and new roads join them; the ancient road is repainted after ChatGPT's design, stops at the shore, and where its line meets water the ruin of a great bridge stands (`OldBridge.cs`); ships are 30% smaller and no second boat waits at the end of a voyage. See `Mine-Desert-Discoveries-2026-12-29/README.md`.

## An idle city never holds up the turn (29 Dec 2026; no save change)

Built. A city that is making nothing is no longer listed or counted when End Turn is pressed, and its switch in Settings is gone (`EndTurnList.cs`). The Empire and Cities pages still say which cities make nothing. The question after a discovery that lets an idle city build something new (6 Nov request) is unchanged. ChatGPT reviewed. `-stageOneOnly` checks it; seen in the game window, not hand-played.

## Twenty-three new faiths, and fields on hills (29 Dec 2026; save version 52)

Built. The real-world faiths are replaced by 23 invented ones; the fantasy map offers the 11 that know nothing of the old world; faiths already founded in a saved game keep their names; the home peoples' stories now end where Year 1 begins. No truth event. See `New-Faiths-2026-12-29/README.md`.

Mended. A farm on a hill is ploughed over the whole hill (bare rock used to show through it and looked like a brick wall), rock on dry hills has no upright joints any more, and a mined ore or stone deposit in a field stands on its own unploughed patch (`HillRelief.cs`, `FarmFieldsMap.cs`: `OrePatch`).

ChatGPT reviewed; of its eight points seven were right and are mended (among them: the ore of taller hills and of river farms stood beside its patch; an older name could have come back on a new faith; the Identity screen gives the stories their headings), one was measured and left (an ore patch takes 0.7 ms, once). Rule checks and long checks run (only the known grassland-tones failure); seen in the game window, not hand-played.

## Crisp ground everywhere (29 Dec 2026; drawing only)

Mended. Hills, mountains, volcanoes, woods and shores now have the same crisp painted ground as open land; hills are painted in whole steps with real fields; drifting cloud shadows are off; the Depths' magma fields have the painted volcano. See `Crisp-Ground-Everywhere-2026-12-29/README.md`. ChatGPT reviewed twice. Seen in the game window.

## No paint left on the ancient highways (29 Dec 2026; drawing only)

Mended. The pale dashes along the old highways are gone; what is left is cracked and broken slabs. See `Relics-And-Highways-2026-12-26/README.md`. ChatGPT reviewed. Seen in the game window.

## A playable tutorial on the main menu (28 Dec 2026)

Built. "Tutorial" on the main menu opens nine short chapters, from moving the map to winning, each on a small land of its own with a gold ring showing where to press. Finished chapters are remembered; a paused game is kept safe behind it. Esc now also closes the town page in every game. See `Playable-Tutorial-2026-12-28/README.md`. ChatGPT advised and reviewed twice. Every step played by the automatic test with real presses; not hand-played.

## A town stays the same town when a cart comes in (27 Dec 2026; drawing only)

Mended. A flour cart arriving at a river town no longer turns it into another town. See `Town-And-Cart-2026-12-27/README.md`. ChatGPT reviewed. Not hand-played.

## Smaller figures on the map (27 Dec 2026; drawing only)

Built. People, barbarians and ships are drawn at 80% of their old size, riders and siege engines at 85%, wild animals at 70 to 85%; a little larger when zoomed out. See `Figure-Sizes-2026-12-27/README.md`. ChatGPT advised and reviewed. Not hand-played.

## Clean ground, crisp joins between lands, rivers that reach the lake, the Broken Ring held back (27 Dec 2026; drawing only)

Built. No chequer of pixels in sand or dust; two lands meet along one ragged line, each painted whole; a river runs to the water across any land its shore leaves; the Broken Ring's liquid keeps to the owner's line. See `Clean-Ground-Joins-2026-12-27/README.md` and `Veil-Doorway-2026-12-27/README.md`. ChatGPT reviewed. Not hand-played.

## A smooth tick (27 Dec 2026; drawing only)

Implemented: the tick on the technology page and every other page of the shared kit is a painted stroke. See `Unity/Design/Smooth-Tick-2026-12-27/README.md`. Checked on screen by test pictures from a csc-built DLL; not hand-played.

## Open gateways hold flowing black liquid (27 Dec 2026; drawing only)

Implemented: the opening of every gateway design, once open, is filled with glossy black liquid that pours (or, lying in the ground, turns over like a pool), on the map, in the gate panel, on the discovery page and in the list of gateways. It hides the world beyond. See `Unity/Design/Veil-Doorway-2026-12-27/README.md`. Not hand-played.

## Jetties by age, ships in the water, the first sea again, workers inside borders (27 Dec 2026; one rule: workers)

Implemented: a jetty and boat for each age, ships cut at the waterline and sailing smoothly, the sea and lakes as before 23 Dec, and workers that ignore wild animals inside any borders. See `Unity/Design/Jetties-Ships-First-Sea-2026-12-27/README.md`. Checked by rule checks and on-screen test pictures from a csc-built DLL; not Unity play mode, not hand-played.

## The button to another world works from home (27 Dec 2026; interface only)

Implemented: the "In the home world" strip takes its own presses. See `Unity/Design/World-Strip-Button-2026-12-27/README.md`. Checked by csc-built engine checks only; not Unity play mode, not hand-played.

## Civilisations begin spread over the land (27 Dec 2026; rules, new games only)

Implemented: on round maps rivals start as far from everyone else as good land on the main landmass allows. See `Unity/Design/Spread-Starts-2026-12-27/README.md`. Checked by csc-built engine checks only; not Unity play mode, not hand-played.

## River shapes asked for by several threads (27 Dec 2026; a fault mended)

Implemented: the shared list of river shapes is safe for the painters' worker threads. See `Unity/Design/River-Shapes-Threads-2026-12-27/README.md`. Checked by csc-built engine checks only; not Unity playtesting; not hand-played.

## Hills before mountains (26 Dec 2026; drawing only)

Implemented: hills run down before a mountain's foot, so that its trees and rocks are drawn whole. See `Unity/Design/Hills-Before-Mountains-2026-12-26/README.md`. Checked by csc-built engine checks and `-hudShot` runs only; not Unity playtesting; not hand-played.

## Four more works of the old world, and ancient highways (26 Dec 2026; rules, save version 51)

Implemented: the Last Garden, a drowned city searched by ships, the great excavation and the glasslands, within the same number of sites; straight, broken highways of the old world on level land (to be seen only). See `Unity/Design/Relics-And-Highways-2026-12-26/README.md`.
Planned or possible, not implemented: rivals and explorers that seek sites out; the pack's other three pictures. Checked by csc-built engine checks and `-hudShot` runs only; not Unity playtesting; not hand-played.

## The rocky coast's ground and names for the ruins (26 Dec 2026; drawing and words only)

Implemented: the rocky coastline's ground painted as the grass and desert are (`LandGround.Bedrock`); old-world sites called by their look until a people knows the technology that explains them (`OldWorld.Folk`). See `Unity/Design/Rocky-Coast-2026-12-26/README.md`. Checked by csc-built engine checks and `-hudShot` runs only; not Unity playtesting; not hand-played.

## The old world: ruins, opening page, Year 1 (25 Dec 2026; rules, save version 50)

Implemented: on the home world six works of the old world replace the ancient ruins, stay on the map, are searched on the surface and later in their depths (`OldWorld.cs`); an opening page for new home-world games; years counted from Year 1. See `Unity/Design/Old-World-2026-12-25/README.md`. The fantasy world and the other worlds keep their relic sites.
Planned or possible, not implemented: clues that piece the collapse together, explorers and rivals that seek sites out, further kinds of site, a different level of understanding for each find. Checked by csc-built `-ruleChecks`, `-fullChecks`, `-hudShot`, `-soak` runs and one older save; not Unity playtesting; not hand-played.

## Dunes and river mouths (24 Dec 2026)

Implemented (drawing only, hexagon maps): dunes keep to their own part of their tile and off the water (`DuneRoom.cs`); river mouths are painted as part of the sea and lakes (`SeaGround.MouthAt`), replacing the enlarged old mouth outside the Depths. See `Unity/Design/Dunes-River-Mouths-2026-12-24/README.md`. Checked by csc-built `-hudShot` runs and engine checks only; not Unity playtesting; not hand-played.

## Painted rivers (24 Dec 2026)

Implemented (drawing only, hexagon maps): rivers painted at screen pixels with smooth banks, shingle, three tones and moving ripples (`RiverGround.cs`, `RiverGroundMap.cs`); see `Unity/Design/Rivers-2026-12-24/README.md`. Also the shoreline of 23 Dec (`Shoreline.cs`): coastal towns moved back from the water with a pier at the real waterline.
Not implemented then: repainted river mouths (done the same day, above), winding roads, hill and river towns by the sea. Checked by csc-built `-hudShot` runs only; not Unity playtesting; not hand-played.

## 23 Dec 2026, late: conforming prototypes (drawing only)

Implemented as prototypes: river towns as buildings along both banks; hill mines dug into the slope. Planned, not built: walls and quays for river towns, a shared land description for every object, forts, camps, coasts. Checked by csc build and `-hudShot` pictures only. See `Conforming-Prototypes-2026-12-23/README.md`.

## 23 Dec 2026, late: a lone mountain and hill farms (drawing only)

Implemented: lesser mountains without snow outside cold country, mountain feet that thin into the ground, hills sloping down to a lone mountain, level-style fields on farmed hills. Checked: csc build, `-hudShot` peak (6), hill (10), look (17), picture viewed. Planned, not built: making towns, improvements, rivers and coasts conform to the land (owner's question; see `Lone-Mountain-Hill-Farms-2026-12-23/CHATGPT-ON-CONFORMING.txt`). Not hand-played.

## 23 Dec 2026, late: the ground as pixel art (drawing only)

Implemented: grass, savanna, bog, tundra, dry steppe and desert sand drawn as fine pixel art after the owner's picture (`LandGround.Turf`, `SandGround.Paint`, `SandGround.Texel`). Checked: csc build, `-hudShot` look (17 probes) and ground (4) tests, pictures viewed. Not done: a pixel-art glacier picture (needs credits), wasteland and ice redesign, the soft blend between lands; `-ruleChecks` not re-run; not hand-played. See `Pixel-Ground-2026-12-23/README.md`.

## 23 Dec 2026, night: soft borders, deeper grass and steppe, natural sea, cloth flag (drawing only)

Implemented: on hexagon maps a kingdom's border is one soft curve that does not follow the tiles, with no colour wash over owned tiles (`BorderGround.cs`, `BorderGroundMap.cs`); grassland and dry steppe have rolling relief, hollows, worn ground, gullies and shadowed clumps (`LandGround.cs`); the sea has an uneven shelf, lace foam, broken surf and grouped crests, and the repeated white crescents are gone (`SeaGround.cs`, `AmbientTerrain.cs`); a soldier's flag is rippling cloth on a fitted pole (`UnitFlag.cs`); the city screen's shade outside a city's reach no longer shows lines between tiles. Checked: csc build, `-ruleChecks` 19 sets, `-hudShot` border, ground, sea, look and city-zoom tests with their pictures viewed. Also rounded the same night: the selection ring (a soft oval) and the edge of unexplored land. Not done: frame rate unmeasured; no Unity test run; not hand-played. See `Borders-Ground-Sea-Flag-2026-12-23/README.md`.

## 23 Dec 2026: sea in motion and grassland (drawing only)

Implemented: the painted sea plays three frames round as the first sea did (waves rolling in, foam, ripple dashes, crests); grassland repainted after the owner's picture (soft blended tones, richer green, round dabs). Checked: `-seaOnly` 6 probes, `-lookOnly` 17, `-groundOnly` 4, `-ruleChecks` 19 sets in the csc-built game. Not measured: frame rate. Motion judged from stills. Not hand-played.

## 23 Dec 2026: the painted sea (drawing only)

Implemented: sea, coral reef and lakes painted at screen sharpness after the owner's picture (`SeaGround.cs`, `SeaGroundMap.cs`): depth tones, surf lines, crests, reef patches, calm lakes. Checked: `-seaOnly` 4 probes, `-ruleChecks` 19 sets, `-lookOnly` and `-groundOnly` pass in the csc-built game (not Unity test runs). Not measured: frame rate. Not hand-played. Planned, not built: rivers, roads and towns on rivers in the same manner.

## 23 Dec 2026: no grass fans on the ground (drawing only)

Implemented: the small triangular fans of grass blades are gone from every land, both the painted tufts (`LandGround.Tufts` all 0) and the ones raised by a gust (`AmbientTerrain.Grass`). Checked: 19 rule-check sets pass in the built game (csc-built, not a Unity test run); `-hudShot -groundOnly` 4 probes pass and its screenshot shows none. Not hand-played.

## Five units of their own for every Earth kingdom (23 December 2026)

Owner's order: "create at 5 bespoke units for every earth kingdom all fully animated"; on the cost of the art, "Rules now, art later". Details and the table of what differs from the design: `Kingdom-Units-2026-12-23/README.md`.

**Implemented (in source and in the csc-built DLL of both `BUILDS\0.29`):** seventy units, five for each of the fourteen kingdoms, each replacing a common unit with its own name, an edge of at most two points and one signature rule (`KingdomUnits.cs`); shown on Military > Forces and on New Game; `KingdomUnitChecks` holds the table and every rule.

**Not implemented / not verified:** no unit has its own picture or animation (each is drawn as its common unit; about 4,500 SpriteCook credits are needed and 298 are in hand); rivals do not plan round the rules; research cards name the common unit; the Forces page was photographed only for a people without kingdom units; balance is unmeasured; nothing was hand-played or run in the Unity editor.

## World achievements; the fantasy world's creatures; both new worlds combed (22 December 2026)

Owner's order: no leading a people of another world until the player has become dominant there, as an achievement that opens them on New Game; new wild animals for the fantasy realm and none of the home world's in any other world; a fine-tooth comb through both new worlds. Details, tables, what ChatGPT advised and what was done with it: `Unity/Design/Worlds-Mastery-And-Fantasy-Creatures-2026-12-22/README.md`.

**Implemented (in source and in the csc-built DLL of both `BUILDS\0.29`):** two achievements (Sovereign of the Fantasy Realm, Sovereign of the Infernal Depths), kept on the computer, with a panel when earned and their standing on the Victory page; New Game has five pages and locks Elves, Orcs, Dwarves and Demons until earned; demon peoples can then be led, settled on the home world; eight creatures of the fantasy world (animal kinds 20-27) and one rule for whose creatures live where; thirteen faults found in the comb fixed (list in the README). Owner the same day ("Remove it"): a soldier who kills a wild creature no longer earns a victory towards promotion, in any world. Rule checks `MasteryChecks` and `FantasyCreatureChecks`; `-ruleChecks` passes 18 sets; `-hudShot -setupOnly` presses the pages and photographs the creatures.

**Not implemented / not verified:** no whole game was played to either achievement, and nobody has played a demon people; the thresholds and the creatures' numbers are first guesses; no walking or attack clips for the new creatures; the pictures are loose files beside the build until an editor build; csc-built DLL, not a Unity test run; not hand-played.

**Second sweep the same evening** (owner: "even more methodical"): 45 automated games (`-soak`), two independent code reviews, the whole engine checks inside the built game (`-fullChecks`) and all 33 screen tests. **Implemented:** no town is founded on burning ground; a creature that borders grew round walks out or leaves; six smaller fixes and four out-of-date checks corrected (table in the README). **Not fixed / not verified:** one engine check that failed before today still fails (a rival with one town at turn 40 in an old-rules test game); not a Unity test run; not hand-played.

**Painted ground, glacier, villages** (owner, 22 Dec, night): implemented; checked by `-hudShot -groundOnly` and the other screen tests. **Water style**: three concepts made, awaiting the owner; not implemented.

**Opening screen picture** (owner, 22 Dec, night): replaced with a home-world-only painting in the current style. Implemented; checked by `-hudShot -setupOnly`.

**Volcano as a painted picture** (owner report, 22 Dec, night): implemented, drawing only; see `Volcano-2026-12-22/README.md`. Checked by screen tests on a csc-built DLL, not hand-played.

**Dev entry on the game menu** (owner, 22 Dec, night): the world editor is opened from the game menu under Dev, behind a password asked once a session; Ctrl+W asks for it too. Implemented; checked by `-hudShot -devMenuOnly` on a csc-built DLL, not hand-played.

**Traced the same night** (owner: "Trace it"): the one failing engine check was a rival that trained four Warriors under the old rules, emptied its treasury and then built nothing. A people with one town, an empty treasury and a loss each turn no longer waits for 5 gold before its first Settler. Implemented; checked by the engine checks and a trace of that game, not hand-played.

## The Infernal Depths, stage one (22 December 2026)

Owner's order: a hellish world with its own biome tiles, technology tree and demonic wild animals. Details, tables and what ChatGPT advised: `Unity/Design/Infernal-Depths-2026-12-22/README.md`.

**Implemented (in source and in the csc-built DLL of both `BUILDS\0.29`; realm 3 only):** seven biomes on existing terrain numbers (names, ground colours, 36 scenery pictures, land mix); Infernal lore, twelve discoveries in four tiers learned only in the Depths by any people with a town or full colony there; seven wild creatures (animal kinds 13-19) that live only there. Rule checks `InfernalChecks`; on-screen probes `-hudShot -infernalOnly`.

**In play** (owner, same day, "Add the Depths"): new menu games have the home world and the Infernal Depths with four demon peoples; the other six worlds stay locked. Older saves are unchanged. Fixed with it: the save rules refused a world in which anyone knew Infernal lore.

**Planned / not built:** resources, buildings and units of the Depths; creature walking and attack clips; rivals choosing lore by plan; ambient life; the `hglass` hill pictures are not drawn. **Unmeasured:** whole games on the new land. Not hand-played; not a Unity test run.

## One rock for a mountain range (22 December 2026)

**Implemented**: a joined range has one rock chosen from the land round it; red only in dry country; hills likewise (`Unity/Design/Mountain-Rock-By-Range-2026-12-22/README.md`). Checked by `-hudShot -peakOnly` in a csc-built copy (screenshots, not Unity playtesting).

**Not implemented**: ranges longer than 30 peaks can still change rock along their length; not hand-played; frame cost not profiled.

## World editor; diplomacy by technology; varied starts (21 December 2026)

**Implemented**:
- World editor on Ctrl+W (`Unity/Design/World-Editor-2026-12-21/README.md`): the game stands still, the whole map is uncovered, five tabs read or change land, units, towns and peoples. A development tool.
- Each new dealing waits for a technology; the commercial pact for Banking on both sides. A new exchange of maps from Mathematics. The player's starting row is drawn from the seed (`Unity/Design/Diplomacy-By-Technology-2026-12-21/README.md`).
- Checked by `DiplomacyTechChecks` and by `-hudShot -editorOnly` and `-dipTechOnly` in a csc-built copy (rule checks and screenshots, not Unity playtesting).

**Not implemented**: editor: rivers, changing a town's owner, war and peace, a menu button, hiding it for release. Diplomacy: a technology for timber deliveries from land talks and for the open borders a gateway negotiation grants. Rivals' behaviour under the new rules is unmeasured; not hand-played; whole games not run.

## Learned from others (21 December 2026)

**Implemented** (rules; record in `Unity/Design/Military-Units-2026-12-21/learned-from-others/README.md`): a people learns another race's formation soldier by five fights, by taking a town with a Barracks or a capital, or by ten turns of defensive pact, and raises a copy with 1 attack less. Shown on Military > Forces. Checked by `ForeignArmsChecks` and `-hudShot -forcesOnly` in a csc-built copy (rule checks and screenshots, not Unity playtesting).

**Not implemented**: a military-mission clause in diplomacy; refit lines into learned soldiers. Numbers are first guesses; not hand-played; whole games not run.

## Soldiers, stage four (21 December 2026)

**Implemented** (rules and five pictures; record in `Unity/Design/Military-Units-2026-12-21/stage-four/README.md`):
- Infantry, Field Artillery, Tank, Ironclad and Battleship, with their technologies, resources, refit lines, card words and rival use.
- The Tank needs a Factory in its town; warships refit beside a port; the Battleship shoots.
- Checked by `LateSoldierChecks` and by `-hudShot -forcesOnly` in a csc-built copy of the game (rule checks and screenshots, not Unity playtesting).

**Not implemented**: the optional soldiers of the proposal and Man-at-Arms, Lancer, Chariot, Mechanised Infantry, Gate Warden; clips for the five; stage five. Balance unmeasured; not hand-played; whole games not run.

## Soldiers, stage three (21 December 2026)

**Implemented** (rules; `SoldierTies.cs`; record in `Unity/Design/Military-Units-2026-12-21/stage-three/README.md`):
- Arms from research: the existing class bonuses reach land formations by issue: new formations at once, those in the field by a Refit order in a town ("Re-equip").
- A word from the home town: Highlanders, Rangers, Marines.
- Upkeep in kind: a formation without its resource or beast support has 1 attack less until it is restored; nobody is disbanded.
- Checked by `SoldierTieChecks` and by `-hudShot -forcesOnly` in a csc-built copy of the game (rule checks and screenshots, not Unity playtesting).

**Not implemented**: rivals choosing a town for its word or marching home to re-equip; warships (research still reaches them at once); stages four and five of the proposal. Not hand-played; whole games not run.

## Soldiers, stage two (21 December 2026)

**Implemented (rule checks and screenshots only; not hand-played, balance unmeasured):** fourteen soldiers of the elf, orc
and dwarf peoples of the home map (numbers 24-37), each raised in the place of a common soldier or as an addition; what
each race lacks (elves the Bombard, orcs the Crossbowman, dwarves every rider); stags from a Deer pasture and wolves from
a Kennel (new building 49) in place of horses; Wild Hunt and Berserker only as the refit of an Elite formation; the
Sapper's undermining, the War Drummer's and Runesmith's effects on their tile; the orcs' Warband as first soldier and
emergency levy; fifteen pictures. Details, decisions taken for the owner and what ChatGPT advised:
`Unity/Design/Military-Units-2026-12-21/stage-two/README.md`.

**Written but without a check:** Mist-Singer's extra healing, elf soldiers arriving as Veterans, the movement rules.

**Planned, not built:** Mist-Singer concealment, Wild Hunt sight and first strike, healers of their own for rival races,
walk and attack clips, stages three on of the proposal.

## Soldiers, stage one (21 December 2026)

**Implemented in source and in the csc-built game** (rule checks and on-screen probes pass; not a Unity test run, not hand-played): eight soldiers (Swordsman, Pikeman, Crossbowman, Trebuchet, Musketeer, Bombard, Cavalry, Frigate), the soft second resource, the Stable, the refit lines, card words on the Forces page, rivals raising by role and raising warships. Details and the decisions taken for the owner: `Military-Units-2026-12-21/stage-one/README.md`.

**Planned, not built**: stages two onward of `Military-Units-2026-12-21/README.md` (the rest of the roster of 34, soldiers of the elves, orcs and dwarves, Barracks/Workshop/Harbour needs, Skirmish and Guard as rules of their own, folding of older lines on the Forces page), movement and attack clips for the new soldiers, any balance measurement.

## The fantasy world's own research tree (21 December 2026)

Implemented and checked in the built game (rule checks and screen probes on a csc-built copy; not Unity's test runner, not hand-played):
- A game on the fantasy world shows 101 technologies with their own names, lore and painted pictures, and six ages of its own.
- Each technology is credited to elves, dwarves, orcs or all three (lore only).
- Messages name a technology as the world on show names it.

Unchanged: every cost, requirement and effect, and saved games. An Earth game shows the Earth tree.

Planned, not implemented:
- A different tree or rules for each people.
- More soldier types and units of each people: design only, in `Military-Units-2026-12-21`.

## Orders of 21 December 2026

Implemented and checked in the built game (rule checks, screen probes, the owner's turn-120 save; not Unity's test runner, not hand-played):
- The town card shows the town's own map picture and how the town is joined.
- The classic view option is removed.
- Caravans keep to roads; a town builds one only when a road leads to another town.
- The quick world button works from the home world too.
- A worker in a town can lay the road that joins the town.

Left open:
- How the rivals fare with fewer caravans over a full game.

## Eight orders of 20 December 2026, night

Implemented and checked in the built game (rule checks, screen probes and the owner's turn-120 save; not Unity's test runner, not hand-played):
- Farm fields repainted in the painted map's palette, line and dithered pixels.
- Roads keep their width on hillsides.
- Realms screen: the gateway page took 435 ms on every event; it is now kept, and takes 12 ms when it is worked out.
- Leaders name places without counting tiles.
- Worker order Connect: joins cut-off towns to the capital, one after another.
- Towns are never wider than their tile.
- Land units sleep aboard ships until the ship's Offload order.
- Selecting a note on the right centres the map on what it is about.

Planned or left open:
- Balance and feel over a full played game; the Offload and note clicks tried by hand.
- Rudhaven in the owner's save cannot be joined by road (its land does not meet the capital's); whether roads over unclaimed land should carry trade is the owner's to decide.
- Hill roads still run over the summit; routing them round it was not done.

## Soldiers from towns, gateway pairs and page, hills under improvements, steady gold (20 December 2026)

Implemented and checked in the built game (not in Unity's test runner, not hand-played):
- Towns supply the soldiers: town muster, home towns, the hard limit for new soldiers (population less unrest less an unpaid deficit), conscription's cost to a town's mood, the same rules for rivals, the town picker on Military > Forces, save version 49 with a one-time share-out. Checks: `ForcesChecks` 8 to 12 pass through `-ruleChecks`; the owner's turn-120 save loads with every soldier homed and no town pressed.
- Gold a turn no longer swings: on the owner's save it read +84, -9, +97, -10, +100 before and +4, +3, +5, +10, -2, +8, +8, +2 after.
- Both ends of a gateway show and name one design (display only; saves untouched). Seen on the owner's Shoreline Iris and its far end.
- Realms > Landmarks and gateways: knowledge by tier and orders for places inside the player's borders; rivals favour and guard gateways in their own land.
- Mines, forts and camps on hills no longer cover the hill.

Planned or left open:
- Balance of the new limit and conscription over full games has not been measured (no long automated runs were made).
- Refits are not counted against the home town.
- Noted in the owner's save, unchanged: 10 of 11 towns are not joined to the capital under the 18 December trade rule.

## Farms with more definition (20 December 2026)

**Implemented (drawing only, no rule or save change):** level farmland is drawn after aerial photographs of patchwork country, in the map's own style: thick hedges with a dark line, a lit side and a shadow; round hedgerow trees that throw shadows; squarer fields of different sizes with a headland round each; quieter crop rows (`FarmFields.cs`). Trees keep off hedges a road runs along.

**Checked:** `FarmFieldsChecks` outside Unity (8 pass); neighbouring tiles identical over 2 million pixels offline; `-hudShot -lookOnly` on a copy of the build, 17 probes pass. **Not checked:** Unity's own checks, an editor build, hand play.

**Not built:** sheep, ponds, farm buildings on the fields, different farms by age. Details and pictures: `Unity/Design/Farm-Definition-2026-12-20/README.md`.

## The fantasy world's own biomes (19 December 2026)

**Implemented:** a game with elf, orc and dwarf rivals, or played as one of them, shows the fantasy world: every kind of land has its own name, ground colours, painted scenery (92 new pictures after the owner's tile pack of 27 Nov) and movement (spores, glows, marsh lights, glints on crystal and water). **One rule change:** new fantasy games also hold ten of the designed "dimensional" resources on the home map, each on its own land, shown with Mysticism. A game of the kingdoms is unchanged.

**Checked:** `-hudShot -setupOnly` on a copy of the build, 71 probes pass; pictures in `Unity/Design/Fantasy-World-2026-12-19/pictures`. **Not checked:** Unity's own checks, an editor build, hand play, the new resources' balance.

**Planned, not built:** yields, movement costs, map mix and animals of the fantasy biomes' own; the other species' worlds. Details: `Unity/Design/Fantasy-World-2026-12-19/README.md`.

## Elf, orc and dwarf units move (19 December 2026)

**Implemented (drawing only, no rule or save change):** every elf, orc and dwarf unit picture has SpriteCook clips: a walk for all seven roles, an attack and a guard for the warrior, archer and mounted soldier, a guard for the scout, an attack for the siege engine and one work loop for the worker (48 clips, `Resources/Visuals/Species/Motion`, played by `SpeciesMotion.cs`). Because Unity was signed out the build reads them as loose files in `ParadigmRealm_Data\SpeciesMotion`.

**Checked:** `-hudShot -setupOnly` on a copy of the build, 46 probes pass; every clip looked at as a strip. **Not checked:** Unity's own checks, an editor build, hand play (walking and fighting show only in play).

**Not built:** scout attack, siege guard, separate axe, pick and shovel loops for the worker. Details: `Unity/Design/Species-Motion-2026-12-19/README.md`.

## The other worlds locked out; elves, orcs and dwarves on the home map (19 December 2026)

**Built** (owner: "lock out all the other worlds and look at adding one by one"; "focus on the fantasy world first, with
the orcs, dwarves and elves"): a new game is the home world alone, with no other world, none of its peoples and no gateway
(`World.WorldsInPlay`, one switch per world, all off; older saves keep their worlds). The thirty elf, orc and dwarf
civilisations can be chosen on New Game (pages Kingdoms / Elves / Orcs / Dwarves) and can be the rivals (world page,
"Rivals"); on the home map they are full civilisations that settle, trade, fight and can win. Details, measurements and
pictures: `Unity/Documentation/Worlds-Locked-2026-12-19/README.md`.

**Checked**: `WorldsLockedChecks` and four older check sets outside Unity; the New Game pages and an orc game in a copy of
the build (40 probes). **Not checked**: the full Unity checks (Unity signed out); not hand-played.

**Planned, not built**: bringing the worlds back one at a time as full rivals (`Unity/Design/WORLDS-ONE-AT-A-TIME-2026-12-16.md`);
balancing the elf, orc and dwarf abilities against the kingdoms; their own pictures for units beyond the seven they have.

## Town at every zoom, the player's Settler kept, a lesser mountain (19 December 2026)

**Built**: the town on the city screen's land view keeps its size and its tile at every zoom (fields and desert sand too); auto-manage no longer takes a unit the player chose off the production line; a mountain standing alone or at the end of a range is drawn as a smaller peak (drawing only, existing pictures). **Checked**: screenshots at 50%, 100% and 200% and of the map in a build; the auto-manage, city screen, empire and settlement rule checks, run outside Unity. **Not checked**: the full Unity checks and an editor-made build (Unity's licence had lapsed; the build carries scripts compiled with Unity's compiler outside the editor); not hand-played.

**Built later the same day (owner: "Paint a new one")**: the lesser mountain has its own painted pictures, twelve low, broad mountains in the three styles (`Look/mount-`, `mountdry-`, `mountpine-`; `Unity/Design/Lesser-Mountains-2026-12-19`), drawn at 1.26 to 1.36 tile widths. **Checked**: `-hudShot -lookOnly` on a copy of the build with the csc-compiled scripts and the pictures as loose files (every probe passes, 144 of 144 pictures load; before and after in `Unity/Documentation/Owner-Reports-2026-12-19/lesser-mountains-painted-before-after.jpg`); ChatGPT read the code. **Not checked**: the pictures inside an editor build (Unity still signed out; the build reads them from `ParadigmRealm_Data\Look`), Unity editor checks, hand play.

**Not built, for the owner to decide**: a mid-height terrain of its own in the rules.

## Roads, rivers and the sea in the economy (18 December 2026)

**Built**: one trade network (roads; with Sailing, own rivers and sea lanes between coastal towns; blockades); a town not joined to its capital keeps half its trade; joined towns pay gold by size, more with a Harbour; Sailing in the Dawn Age and counted towards it; rivals taught; city screen line, notes, treasurer's advice, gold lesson. **Checked**: rule checks (`TradeNetworkChecks` and all others), two measured rival games before and after, screen test of a cut-off and a joined town, the research screen and the tutorial test. **Not checked**: hand play; whole games past turn 150; the other worlds' peoples (exempt); turn speed on a large late save; foreign trade routes (unchanged).

**Not built, ideas kept**: trade routes with other civilisations that need a joined path; river movement for boats; plunder of trade.

## Raiders and units never share a tile (18 December 2026)

**Built**: units set down without walking (make way at a gateway, escort off closed land, arrival beside an occupied gateway) no longer land on a raider, camp or animal (`WildHolds`); a raider found on a unit's tile is moved off at the raiders' turn and when a save loads (`PartRaiders`). **Checked**: rule checks (`BarbarianChecks`), the make-way screen test still passes. **Not checked**: on screen with the owner's save; hand play.

## City screen: land at every zoom, headings whole (18 December 2026)

**Built**: the land view on the city screen is filled to its edges at every zoom on hexagon maps, with land outside the city's reach shaded; the "Citizens" and "Buildings" headings are no longer cut. **Checked** in screenshots at 50%, 100% and 200% (`-hudShot <folder> -cityZoomOnly`). **Not checked**: a large city whose land scrolls; square-map saves (unchanged).

**Built the same day** (owner go-ahead): 31 painted building icons in `Resources/UI/CityIcons`, shown on the Buildings row, the production lists and the Shrine rows; the drawn glyph is the fallback. **Checked**: all 31 load; screenshots of the row and the list. **Not checked**: the old city screen layout in `InterfaceV4.cs` (unused); hand play.

## Make way at a gateway (18 December 2026)

Owner request: "if the players or the ai civ has a unit occupying a gate tile, there should be a diplomatic mechanism to enforce the unit to move to allow the civ initialising the diplomacy to occupy the tile themselves".

**Built** (`GateMakeWay.cs`; hooks in `DiplomacyRequests.cs`, `Diplomacy.cs`, `DiplomacyRequestsUI.cs`):

- A new request, "Make way", in the Court (leader > Requests). It lists the places where you can see that leader's unit standing.
- If they agree, their units step off at once and keep off for 5, 10 or 20 turns.
- Their answer is reckoned from: whose land it is on (+40 yours, -40 theirs), whether their own people are working on the seal (-25), opinion, trust, any payment you offer and any threat.
- If they refuse, or go back, you have a just cause for war from three turns later, for up to 20 turns, while their unit is still there.
- Rivals ask the same of you, and of each other, when their own Scout, Medic or Priest waits within two tiles. Accepting moves your units off automatically; a unit of yours standing there after two turns breaks your word.

**Checked**: rule checks (`MakeWayChecks`: agree, refuse, cause for war and its lapse, a rival asking you, broken word); on screen the panel and the unit stepping aside (`-hudShot <folder> -makeWayOnly`).

**Not checked**: rivals asking in a real game (how often, and whether it leads to wars); answering a rival's request through the screen by hand; a place with nowhere to step aside; long games. Every number is a first guess.

## Smooth borders and unit rings (18 December 2026)

Owner report with a screenshot: "the civ border graphic and the circle below the characters are too blocky and dont match the aesthetic of the game".

**Built** (drawing only; `PixelArt.cs` `HexBorder`, `Misc(7)`, `Misc(8)`; `IsoRenderer.cs`; `LookSample.cs`):

- Borders on hexagon maps: one smooth picture per tile for its frontier edges, a fine line in the owner's colour just inside the edge, a soft dark rim, a glow fading inwards. Replaces the thick band of square pixels with a dark stripe.
- A bolder version when zoomed far out.
- The gold outline of a chosen tile is drawn the same way.
- The ring under units is a fine soft ring with a faint disc of the owner's colour; the shadow under units, animals, gateways and towns has a soft edge.

**Checked**: rule checks and graphics checks pass; screenshots at 1920 x 1080 at three zooms (`-hudShot <folder> -borderOnly`).

**Not checked**: square-map saves (unchanged, still the old border); the city screen's land view; a long game with many civilisations' colours side by side; play by hand.

## Choosing a resource on the mini-map (18 December 2026)

Owner request: "in the mini map the player should be able to filter out and choose what resource they are looking for".

**Built** (`MiniMapResources.cs`; hooks in `MiniMapArt.cs`, `MiniMapLayers.cs`, `HudTheme.cs`, `FoundationUI.cs`, `RealmGame.cs`):

- On the Resources view only, a "Show:" bar above the "Map:" tab, reading for example "Show: Iron (4)".
- Its list: All resources, Food, Strategic, Luxuries, Sea resources, then every resource found in the world on view with picture and count. Twelve rows of two show at once; the wheel scrolls the rest; Escape or a press elsewhere closes it.
- A single chosen resource is ringed in white, drawn larger and over the city marks. A chosen kind is drawn as usual with the others hidden.
- The pointer over a dot names the resource and says when it is not developed.
- Only what the player knows is listed, counted or drawn; land out of sight is shown as last seen (the old dots read the live tile there).
- The key moves above the new bar and is hidden while a list is open.

**Checked**: rule checks pass; on screen at 1920 x 1080 with real clicks (`-hudShot <folder> -resourceFilterOnly`, and `-resourceAll` with 64 kinds known): 10 and 12 probes pass, screenshots read for cut text.

**Not checked**: a real wheel turn over the list (the test hands the turn to the handler); the hover name; other screen sizes and interface sizes below 100%; parallel worlds; play by hand.

## Rival workers begin work on arrival (17 December 2026; built and measured, not hand-played)

Owner decision 17 Dec ("Every rival"), rival workers begin work on arrival (no save version change; `Unit.sentJob`, `sentCell` load as 0; **a rule: rivals are stronger**): a rival worker sent to a tile used to stand there until its next turn to look for work and then often chose another, so distant workers stood half their turns and home rivals' about 30%. Now the job is bound to its tile (`SendToJob`) and begun there (`World.BeginSentJobs` in `InfrastructureAI.cs`, before `ProcessJobs`), unless an enemy or beast it would run from is near (it keeps the errand), another worker is at work there, or a road cannot be paid for; other workers leave that tile alone. Your own workers are untouched. Four new games each way to turn 200: home rivals' farms and mines 49 to 155, city size +10%, technology and soldiers about the same; distant peoples on the owner's save 82 to 410 farms and mines at turn 150. The pacing check in `EmpireChecks` now allows the first era up to turn 155 (was 145; its one game's slowest rival came in at 151). Read `Unity/Documentation/Distant-Workers-2026-12-17/REPORT.md`; compare with `WorldsProbe -probeFresh 4` or `-probeGame <save> -probeShut 1`, and `-probeWait 1` for the old waiting. ChatGPT reviewed trial and code. Checks `WorkerArrivalChecks`. Not hand-played.

## Idle workers of the other worlds (17 December 2026; built and measured, not hand-played)

Owner order 17 Dec, idle distant workers (no save change; **a rule of pace**): while a gateway was sealed, two in three workers of the other worlds never looked for work after turn 80, because their people planned one turn in three and they themselves looked one turn in three by their own number. `World.WorkerLooks` (`InfrastructureAI.cs`) now decides it: a worker of a people that already plans one turn in three (at rest, in a sleeping world, or quiet) is spared the second count, and each looks every twelfth turn. **A new per-unit turn count must share no factor with the pace its people plans at.** Same games with gateways kept shut: farms and mines 82 against 42 after 100 turns, 176 against 138 after 60 late ones; technology and city size the same within 1-2%; about 50 ms more a turn. They still have few farms for their size (82 for 318 cities); not looked into. Left alone: the same clash means two in three settlers of those peoples never repeat the safety check of their route (`SettlementStrategy.cs`). Compare with `WorldsProbe -probeGame <save> -probeShut 1`. ChatGPT reviewed the plan and found the sleeping-world case. Checks in `QuietPeoplesChecks`. Not hand-played.

## Less redrawing during End Turn (17 December 2026; built and measured, not hand-played)

Owner order 17 Dec, less redrawing during End Turn (no rule or save change; drawing only; `TurnStill.cs`): once a turn has run a tenth of a second one picture of the screen is taken and shown until the turn ends, with only the progress bar drawn live, so the map stands still meanwhile and what moved is played when the turn is over. A press, the wheel, a key or a pan brings the moving map back at once (`StillWatch`), and a new picture follows 0.4 s after the last of them. Still or live is chosen at Unity's layout pass only (`DrawStill`). **Anything new that must move or change on the map during a turn has to be drawn in `DrawStill` or call `StillLive`.** Off in development shots; `-turnProbe` uses it (`-probeNoStill` for the old drawing, `-probeVsync`, `-probePan`). On screen, same build with and without: turn 200 with every gateway open 3.57 to 2.63 s; the owner's turn-50 save 0.88 to 0.73 s. ChatGPT reviewed the plan. Not hand-played.

## Slower pace for distant peoples (17 December 2026; built and measured, not hand-played)

Owner order 17 Dec, slower pace for distant peoples (no save change; **rule of pace only**): once the last gateway is open, a people of another world that is at peace, owes no soldiers, has nobody outside its world and nobody of the home world's in it is `Quiet` (`QuietPeoples.cs`) and plans four turns in thirteen; it wakes when any of that changes, never because of the camera. `gatesLocked` still decides every rule. A turn-200 End Turn with every gateway open: 4.5 to 3.7 s on screen. Cost, accepted by the owner: after 100 turns those peoples are 6-8% behind in technology and city size. Compare whole games with `WorldsProbe -probeGame` before changing the pace. Known and left alone: while a gateway is sealed about two in three of those peoples' workers never look for work after turn 80 (clashing turn counts in `SealedRest` and `ImproveAI`). Checks `QuietPeoplesChecks`. ChatGPT reviewed the plan. Not hand-played.

## Desert sand in the new style (17 December 2026; built, checked in screenshots, not hand-played)

Owner request 17 Dec, desert sand in the new tiles' style (no save change; drawing only): the striped, enlarged sand is replaced by calm sunlit sand with low swells, patches of fine ripples and a few stones, painted at the screen's own pixels on worker threads (`SandGround.cs` paints and knows no Unity types, `SandGroundMap.cs` caches one picture per desert tile and zoom, drawn under fields and roads). **Anything added must give neighbouring tiles the same pixels, meet itself round the world, and be gone at a side that faces other land** (`ToEnd`, `SandGroundChecks`); under it and on neighbours' tiles lies the same sand, plain (`PixelArt.LookBase`). Wind over desert and savanna is thin threads of sand (`sandrun`), not white streaks; snow and dust keep theirs. Dunes, mesas and other pictures are unchanged; square maps keep the old sand. ChatGPT reviewed code and pictures. Not hand-played.

## First turn-speed fix (17 December 2026; built and measured, not hand-played)

Owner order 17 Dec, first turn-speed fix (no rule or save change): rivals' search for new contacts reads only the onlooker's own units and cities (`SeesWith` in `DiplomacyDeals.cs`; **keep it in step with `World.VisibleTo`**). Games play out identically (72 turns compared by fingerprint with `WorldsProbe -probeSame`, which any speed-only change should pass); a turn-200 End Turn with every gateway open went from 5.9 to 4.5 s on screen.

## Turn speed with every gateway open (17 December 2026; measurement before the fix)

Planned work: `Design/WORLDS-ONE-AT-A-TIME-2026-12-16.md` (the owner's talk of 16 December; ideas, none built). Its first step is done: at turn 200 on a Large globe End Turn takes 2.6 s on screen with 3 of 7 gateways open and 5.9 s with all open, and the last gateway alone doubles the rules' time. Read `Documentation/Turn-Speed-2026-12-17/REPORT.md`.

## Fields are the farms (17 December 2026; no save version change; drawing only)

Built: the farm pictures are gone from level and river land; the field pattern itself is the farmland, redrawn at the screen's own resolution with whole plots, crop rows and hedges (`FarmFields.cs`, `FarmFieldsMap.cs`). Fields are cut round rivers, lakes, coasts and hills, and roads follow the hedges. Hill farms keep their terraces and farmhouse. Farms no longer change with the age. Pictures: `Design/Farm-Fields-2026-12-17`.

Verified: all rule checks, the Windows build, `-lookOnly` and `-reportOnly` at 1920 x 1080. Map drawing time is unchanged in an ordinary view; with about 1,000 tiles farmed it is 7, 13 and 19 ms a pass at the 128, 64 and 32 zooms. Not hand-played.

## Sharper towns (17 December 2026; no save version change; drawing only)

Built: villages, towns, cities and the tribal village camp are imported at true size and drawn pixel for pixel at every zoom (`SharpArt.cs`, `Editor/TownArtImport.cs`), in their true proportions; hill towns show fewer, larger houses when zoomed out. Before and after: `Design/Hill-Relief-2026-12-17/screens/sharp-towns.png`.

Verified: all rule checks, the Windows build, `-hillOnly` (10 probes) and `-lookOnly` (16 probes) at 1920 x 1080; map drawing time unchanged. Other display sizes not looked at. Not hand-played.

## Hills as land (17 December 2026; no save version change; drawing only)

Built: continuous hill relief in place of stamped hill pictures; towns on hills as separate buildings on the unchanged hill, with walls that follow the ground; terraced hill farms; blended ground tones; the city screen's growth sentence shown whole. Details in `Design/Hill-Relief-2026-12-17/README.md`.

Verified: all rule checks (12 of 44,968 points along shared borders differ by more than three quarters of a pixel, worst 3.3), the Windows build, `-hillOnly` (9 probes) and `-lookOnly` (16 probes), and the screenshots by eye. ChatGPT reviewed plan and result; its faults (stalled painting, shared thread state, coastal joins, hidden front walls, smooth grass) were fixed. Not hand-played.

## Owner orders 14 Dec: towns on hills, wooded hills, fainter yields, true geography (no save version change)

The owner sent four screenshots of 0.29. Read `Design/Hill-Towns-2026-12-14/README.md` for all of it. ChatGPT reviewed
the work, read-only.

- **A town on a hill keeps the hill** (drawing only). On grey-rock and grassy hills the town is one picture of a town
  grown on its hill (`hilltown-*`, the "crown" design, three ages; `LookHillTown`). Two more designs, terraced and ring,
  are in `Design/Hill-Towns-2026-12-14/options` for the owner's choice and are not in the game. Dry and snowy hills keep
  the flat-town picture until art is ordered.
- **Wooded hills** are one picture with the trees on the hill (`hillwood-`, `downwood-`, `hillsnowwood-`, `hilljungle-`).
- **Tile yields** are smaller and fainter, after Civilization VI (`TileYields.cs`: 8 units, 74% strength, a faint shade).
- **Rocky coastline only beside the ocean**, on high or ice-scraped ground, mostly on headlands (`WorldClimate.cs` coast
  pass, `OceanTiles`, `RockyCoastsNeedOcean`, called last in `World.New`). New worlds only.
- **Hills are a tenth of the land**, not a fifth (`LevelUplands`: foothills, old worn ranges, lone outliers; peaks at
  most about 6%). Measured over 30 worlds with `Editor/TerrainCensus.cs`: hills 21.3% to 9.9%, largest block 879 to 121
  tiles, rocky coast tiles not beside the sea 767 to 0. New worlds only; flat maps keep their hills.
- **Checks.** `HillWoodsChecks` holds both geography rules. Seven checks that leaned on one particular old map were
  made to hold on any land (capital income, worker flight, the valley-talk and granary and gods scenarios, opinion
  play-out); two whole-game checks were changed and say why (pace is judged only for rivals still standing; the army
  bar is three quarters). `PR_CHECK_ALL=1` lists every failing content check instead of stopping at the first.
- **Verified:** Unity checks pass; build; `-hudShot <folder> -hillOnly` (6 probes) and `-lookOnly` pass at 1920 x 1080,
  screenshots read by eye. **Not verified:** not hand-played; no whole-game playtest, so the effect of flatter land on
  wars and pace is unmeasured beyond the two check games; the Ashen Waste still has rocky ground without an ocean
  (two orc peoples are written round it; owner to decide).
- **Later the same day:** the owner pointed out that the hill grew with the town. The crown set was redrawn on one
  identical hill for all sizes and ages (`Design/Hill-Towns-2026-12-14/sheets-same-hill`); hill towns are no longer scaled by
  population.
- **Late ages, the same day:** Industrial and Modern towns have pictures of their own, on hills and on level ground
  (`industrial-*`, `modern-*`, `hilltown-industrial-*`, `hilltown-modern-*`; `LookLateAge`). Before, every town from
  feudalism on looked medieval. Screen-tested, not played into those ages.
- SpriteCook: 414 credits, 2,184 left.

## Owner orders 13 Dec, evening: terrain styles, fluid biomes, joined farmland and roads (no save version change)

The owner wrote: "there should be multiple sprite styles for tiles i.e. hills, deserts, mountains, steppes" and then "the way
roads connect and other tile developments blend into one another, take inspiration from the game carcassonne ... create fluid
and blended environments/biomes". Drawing only: no rule, yield or save changes. ChatGPT reviewed both plans, read-only.

- **Styles.** Hills: grey rock under grass, gentle grassy downs, ochre sandstone (dry country), snow (cold country).
  Mountains: snowy grey, bare red rock with no snow (dry country), grey with pines on the lower slopes. Desert, which still
  had its old picture: sand dunes, mesas with buttes and arches, or open desert with thin scrub and stones. Dry steppe, which
  had no scenery at all: feather grass, shrubs and flowers, or stony ground with a rare wind-bent tree. Climate is read from the
  land the player knows round the tile, so nothing unseen is given away; a region shares one style. Hills and mountains stand on ground of their climate (sand under sandstone, snow under snowy hills; `PixelArt.HighTone`). 44 pictures, fourth
  batch (`Design/New-Look-Sample-2026-12-13/fourth-batch`); 144 SpriteCook credits, 2,616 left. No cacti, no oasis.
- **Fluid biomes.** Every kind of land fades into its neighbour over about a dozen pixels, with tongues of one reaching into
  the other, where there used to be a line with a few pixels of dither (and none at all between, say, woodland floor and
  grass). The new look's tint of the land is blended the same way.
- **Continuous farmland.** The ground of every farmed tile is farmland: plots of wheat, green crop, plough and pasture with
  furrows and hedges, laid out across tile edges so that neighbouring farms are one stretch of fields with a ragged outer
  edge. The farm pictures stand on it as before. River farms keep their patchwork.
- **Crossroads.** Where three or more roads meet outside a town: a small widened patch of the road's own surface and a
  milestone. Road width is unchanged (owner, 27 Nov).
- **From ChatGPT's reviews, taken:** dry steppe was never offered to the new scenery; no snow streams off a desert mountain;
  other worlds (Ashen Waste and Infernal Depths always dry, Stonehold keeps grey rock, Hive Expanse golden grass); the ground
  cache key carries the farm block, with remembered farms and towns under the mist; the land's shore lip is decided before the
  blended tint; crossroads only on plain road tiles (not bridges, river roads or town tiles). **Not done:** tall scenery in the
  row in front can still cover a ruin or resource behind it; the square-map view and the city screen's older trees are as before.
- **Checked:** `RealmTools.Checks`, a build, `-hudShot <folder> -lookOnly` (results in the session's report). Not hand-played.

## Owner's play report 13 Dec, seven points on version 0.29 (no save version change)

- **Divus Maximus, the last trace.** The New Game picture (`UI/Setup/setup2-world.png`) had his name painted into the tutorial line; it is painted out of the picture and the line is written live: "Your adviser talks you through the first turns." (`SetupWorldUI.cs`).
- **Cancel on a production line** (owner: "at the loss of the invested resources"). `World.AbandonProject(city, building)` gives up the item in progress: its shields are lost, and so are the gold a building was paid for at its start and any timber or stone already in it (`AbandonLoss` names them). An item no work has gone into loses nothing and a building's payment comes back. The next item on the line takes its place. On the city screen each line has **Cancel** under Buy; the first press asks ("Sure?"), the second within four seconds does it. Right-click on an ordered building in the list still takes it off, but never throws work away: with work in it, it points to Cancel. Rivals do not use it.
- **Zoom on the city screen's land** (`cityLandZoom`, 50% to 250%): the wheel over the land, or the - and + buttons beside the heading. Shift-wheel, right or middle drag and the scroll bars move it.
- **Tile yields on the map, on and off** (`TileYields.cs`, after Civilization V and VI): Y, or the fourth button beside the mini-map; kept between sessions (`RealmTileYields`). Every tile the player has seen shows the food, shields and trade of `World.TileYield` as the city screen's icons; figures instead above five of a kind. Zoomed far out (tiles under 48 wide) nothing is drawn: the owner found a map covered in small figures off-putting the same day. Nothing is given away: unknown resources add nothing, remembered land shows what is remembered, only towns the player knows clear their tile, a gateway in the water counts as water. The open ocean is left unmarked except beside other water or land. Not drawn in the classic view of old square-map saves.
- **Savanna and mangrove in the new look** (third batch, `Unity/Design/New-Look-Sample-2026-12-13/third-batch`; SpriteCook, 36 credits, 2,760 left): `savanna-0..5` (acacias, a baobab, thorn and dry grass; two or three to a tile, `LookSavanna`) and `mangrove-0..5` (drawn as a canopy like the other woods; `LookWooded` now includes terrain 19). The ground (`PixelArt.LookGrade`): grassland drawn further towards the meadow green, savanna its own dry gold and olive, mangrove a wet forest floor.
- **A farmed hill is still a hill**: the hill stands smaller at the back of its tile with the fields on the slope before it (`hillFarm` in `IsoRenderer.cs`, `LookHill`).
- **Checks:** `ThirteenthDecemberChecks` (cancel rules, including a unit queued twice); `-hudShot <folder> -lookOnly` now also photographs the yields, a farmed hill and the city zoom (9 probes), `-setupOnly` 32 probes.
- **ChatGPT's review.** Taken: cancelling removed a later copy of a unit queued twice instead of the one in progress; the yield overlay cleared tiles for towns out of sight, counted a sea gateway as land and dropped wooded-hill shields under the mist; more than five of a kind was cut to five icons; a right-click threw work away without asking; stale "waiting for gold" and material notes after a cancel. Not taken: yields in the classic view (old square saves only), a non-allocating yield calculation.

Not hand-played.

## Owner decision 13 Dec: version 0.29, the new look is the game's look (no save version change)

The owner: "merge the two but keep the new appearence, create a v.0.29 and delete the rest". Asked what "the rest" covered, the owner chose the 0.28 builds and their shortcuts only.

- **One look.** `NewLook.On` is a constant true and the `-newLook` switch is gone: every game on a hexagon map is drawn in the new look (`LookSample.cs`, `PixelArt.LookGrade`). The entries below that call it a sample or name the switch describe the past.
- **What still uses the earlier pictures, and so must stay in the project:** land the new look has no pictures for (desert, savanna, tundra ground, mangrove, volcanoes), farms, roads, resources, gateways, camps, the city screen's land view (its ground takes the new colours, its trees and town do not), older square-map saves, towns remembered under the mist, and colonies. No art was deleted.
- **Towns the player does not know of** no longer show in the scenery: a clearing or a missing hill is drawn only for the player's own town, one in sight, one remembered, or a colony known the same way (`LookScenery`; ChatGPT's review).
- **Version 0.29** is the name of the build and its shortcut; the game holds no version number, the project folder keeps its name (`Paradigm-Realm-main-0.28`) and saved games are untouched. Builds go to `BUILDS\0.29` in the project and in the Work File; the desktop shortcut is "Paradigm Realm v.0.29" and "Gods Test" points at it. The two `BUILDS\0.28` folders and the shortcuts "Paradigm Realm v.0.28" and "Paradigm Realm - New Look Sample" were removed (Recycle Bin).
- **Checked on screen in the 0.29 build:** `-hudShot <folder>` with `-lookOnly` (5 probes, three ages), `-valleyOnly`, `-gateOnly`, `-realmMenuOnly`, `-campOnly`, `-cityLandOnly`; engine checks pass.
- **ChatGPT's review, not built (offered to the owner):** the other worlds and non-human peoples are drawn with the home world's woods, peaks and human towns (the earlier look did not tell peoples apart either); tall peaks and woods can cover ruins, villages and resources behind them; hearth smoke is still placed from the earlier town picture; the new trees do not sway; the city screen mixes new ground with earlier trees. It verified no earlier art as safe to delete.

Not hand-played.

## Owner review 13 Dec: the sample's second batch, land talks, fortified units (no save version change)

The owner played the `-newLook` sample and sent seven points. ChatGPT (read-only) reviewed the changes; its findings are listed at the end.

**The sample (still only with `-newLook`; read `Unity/Design/New-Look-Sample-2026-12-13/second-batch/README.md`).**
- *Towns by age* ("this look isnt suitable for the prehistoric ancient times. its more suited for the medieval times"): `LookTownName` picks the picture from `CityVisualEra`: before bronze a camp of hide tents, thatched huts and log palisades (`dawn-*`); with bronze or iron a mud-brick town with tiled roofs and temples (`classic-*`); from feudalism the blue-roofed medieval town. Later ages keep the medieval pictures for now.
- *No grass between the buildings*: every new town picture stands on its own earth or paving, and the three first-batch walled towns had the see-through ground inside their walls filled (`cut.ps1`, `FillYards`).
- *Snowy trees and marsh in the green trees' style*: arctic forest (`snow-*`), bog (`marsh-*`) and, for the same reason, jungle (`jungle-*`) are drawn as the green woods are (`LookForest`, `LookMarsh`); where two kinds of wood meet each lends the other trees.
- *Hills in the mountains' style*: `hill-*` in the mountains' rock under grass (`LookHill`); the rocky coastline's stone stacks are replaced by the same rock (`LookCrag`).
- *Taller mountains*: `peak-*` (about as tall as wide) in the heart of a range and for a lone mountain, and every mountain drawn wider (`LookPeakPlan`).
- Art: eight SpriteCook sheets, 144 credits, 2,796 left. `-hudShot <folder> -lookOnly -newLook` now photographs the play zoom in three ages (`look-64-dawn`, `look-64-classic`, `look-64`) and checks a town's picture follows its owner's age and that all 70 pictures load.
- Not covered still: mangrove, savanna, desert, tundra ground, volcanoes, farms, roads, units, the other worlds. Towns still overhang their tile.

**Land talks (`ValleyTalksUI.cs`, `ValleyTalks.cs`; in every game).**
- "Show the land" now leaves a bar over the map naming the leader, with **Back to the talk** (the talk reopens with what was said kept) and **Done** (`ShowValleyLand`, `DrawValleyMarkBar`, `ValleyMarkBarShown`); Escape also dismisses it. The bar takes its presses before any map handler (`HandleMapInput`), and the outline is dropped when the matter is settled, refused or withdrawn.
- A talk about land speaks of the land ("remove the word timber"; then, asked about land wanted for its woods, "Remove it everywhere"): the question is "Why this land?"; no talk about land names timber, whether the land is wanted for farming or for its woods, and the row "Or: we settle it and supply N timber a turn" is gone from the talk (a leader who wants the woods speaks of "its woods" and "loads of wood"; `LandGives` names soil, fresh water, the sea, woods and stone the leader has seen; `World.LandTalkWords` is what the checks read). "Your own terms" opened from a talk about land offers the two land proposals only, with no timber choice (owner: "Hide them there"; `composeLandOnly`, `ComposeKindsShown`), and a leader answering a proposal about land speaks of "our shortage of wood". Unchanged: a leader asking to buy timber, and the Court's "Land and timber" menu with all four proposals (owner request, 27 Nov). `JudgeSupplyCounter` and `AgreeSupplyCounter` are no longer reachable in play and stay only for the checks of deliveries and trust built on them.

**Fortified units (`Wildlife.cs`, `Barbarians.cs`; in every game).** A fortified unit struck by a wild animal or a raider stays fortified (before, either attack ended the stance and left the unit idle); another civilisation's attack never ended it. A rival moving its own fortified soldier is the AI ordering otherwise, and is unchanged. Still ending the stance, by design: being set down outside closed borders (`Trespass.cs`) and being carried as cargo.

**Checks.** `ThirteenthDecemberChecks` (fortified against animal, raider and rival; sentry and routes as before), `ValleyTalksChecks` (no talk about land names timber, for farmland or for woods); `-hudShot <folder> -valleyOnly` promises the woods case, and in the farmland case presses Show the land and Back to the talk with a real click.

**ChatGPT's review (taken unless said):** clicks could have reached the map under the new bar (move mode, road plotting) and the outline could stay after the talk ended: both fixed. It found no other place where an attack ends fortification, and suggested that a rival's fortified soldier should not wander at random: tried and taken out again, because in the rivals' pacing check one rival then took 172 turns to finish its first age (limit 145), and a rival moving its own unit is not an attack undoing the order. On the owner's "Remove it everywhere" it caught that the new check also read a leader's private reckoning (fixed), had the gap left by the removed row closed, and asked whether "Your own terms" should hide its timber choices when opened from a land talk (the owner: "Hide them there"; in reviewing that it found the leader's answer "its woods would end our timber shortage", now reworded). Earlier it agreed with the first reading of "remove the word timber" and with keeping the peaks' height; its suggestion to fade a peak that hides a unit or town was not built (units are drawn over scenery; a town directly behind a peak is rare in the pictures) and is offered to the owner. It asked which land the owner meant by marsh: bog has the new art, mangrove keeps its old picture.

Not hand-played.

## Owner request 13 Dec: a sample of the owner's target look, behind a switch (no save change)

The owner attached a picture (a dense, saturated pixel-art world map) and asked "how hard would it be to change the game graphical look to look like the attached? have a chat between you and chatgpt", then "ok please build a sample, work with chatgpt". **It is a sample, off by default: the game looks as before unless it is started with `-newLook`.** Nothing in the rules reads it, saves are identical, no existing picture was changed. Read `Unity/Design/New-Look-Sample-2026-12-13/README.md`. Not hand-played.

- **What the switch changes, on hexagon maps, on the map view only.** Woodland is drawn as a canopy of overlapping clumps with ragged edges and glades (`LookForest`); grassland groves as small clumps of the same trees; mountains as a connected snowy range chosen by how many neighbours are mountain, with foothill rocks and a soft shadow (`LookPeak`); towns as blue-roofed towns larger than a tile, 0.86 to 1.5 tiles wide, walled art only when the town has walls (`LookTownArt`, `TownRect`, `TownPlateY`, `DrawLookTown`); the ground is graded (`PixelArt.LookGrade`: quiet meadow green, shade under woodland, plain rock under the peaks, a deeper sea with wide turquoise shallows measured from the warped coastline and a second surf line).
- **Draw order.** A tile used to be drawn whole before the next, so anything leaning off its tile was painted over. With the switch `DrawLookRows` draws the ground of the row in front, then a row's scenery sorted by where its feet stand, then its improvements, towns and units; unexplored tiles are blacked out again afterwards so nothing shows beyond the known world; a border running through woodland is drawn again, fainter, over the crowns. For this the tile painter in `IsoRenderer.cs` is split into `DrawTileGround`, `DrawTileLife`, `DrawTileUpper` and `DrawTileFolk`; `DrawTileScene` calls the first and third as before, so the usual drawing and the city screen are the same calls in the same order.
- **Art.** 31 pictures in `Resources/Look` from SpriteCook with the owner's picture as the style reference (114 credits; 2,940 left). Sheets, cut pieces and scripts in the design folder.
- **Not covered.** Jungle, arctic forest, hills, desert, savanna, bog, farms, roads, resources, units, the city screen, other worlds and the interface keep their art; towns ignore the age; the new trees do not sway; no cliffs.
- **Knowingly against an earlier request, inside the sample only:** towns overhang their tile (9 Nov: settlements fit their tile). ChatGPT would have cut this first; it is kept because the target's towns are its strongest feature, and the owner is told.
- **Working with ChatGPT (read-only).** Taken from its review of the design: sort by feet, shadows first, black out unexplored tiles after the scenery, defer the ambient calls to the row's upper pass, separate runs for old and new (the ground and town caches do not know the switch), shallows from the warped coast, plain rock under the massifs, walled art only with walls, a natural map and frame times. Taken from its review of the pictures: quieter grass, a less solid forest, brighter towns with deeper shadows, borders through woodland, clearer peaks when zoomed out. Not taken: town size (above). Its remaining remarks are about art not yet made (the snowy pines beside the new forest) or are the same in the old look (a unit standing over a town's name plate, faint roads).
- **Checked.** `-hudShot <folder> -lookOnly`, run once without and once with `-newLook` at 1920 x 1080 (`LookShot.cs`): a stretch of a generated Medium world (seed 401) with three towns, farms, roads, units, a rival's border and an unexplored strip, at tile widths 64, 32 and 128 and once with the land out of sight under mist. On that stretch jungle stands in as woodland and savanna, steppe and desert as grassland, because the sample has temperate art only. 4 probes pass in each run. Map drawing per pass, old against new: 7.3 and 8.6 ms at width 64, 10.6 and 13.4 ms at 32, 2.1 and 2.4 ms at 128. Pictures old beside new in `Unity/Documentation/New-Look-Sample-2026-12-13`. `RealmTools.Checks` passes.

## Owner request 13 Dec: the Concord victory removed (no save version change)

The owner's words: "remove the concord pact". Asked the same day whether Concord should be made harder, the owner first said to leave it, then had it taken out. Not hand-played.

- **No pact wins a game.** `UpdateConcord`, `concordTurns`, `ConcordTarget` and `ConcordTargetFor` are gone from `Victory.cs`, and the turn no longer counts pacts. The ways to win are Conquest, Transcendence and, with modern rules, Religion. Entries below that describe Concord describe the past. Never bring it back unasked.
- **Screens and lessons.** The Victory screen has one bar fewer (`VictoryText` returns two lines, three with modern rules: religion is now index 2) and says "Three ways to win" (two when religion is switched off). The last tutorial lesson names three victories.
- **Older saves.** `World.RetireConcord` (called on loading, beside `RetireMegatheriums`) reopens a game that had ended by Concord, or was being played on after one, and leaves a note saying why. The owner's turn-87 game therefore opens as a game in play. Any other ending is left alone.
- **Diplomatic trait.** Its only effect was a shorter Concord (15 turns). It now gives +2 influence every turn (`World.DiplomaticInfluence`, in `InfluencePerTurn`), for the player and for rivals. Claude proposed it so the trait is not empty and the owner approved it the same day. Premade civilisations with the trait: Sahel Empire, Hellenic League, Persia, India; several parallel-world peoples have it too.
- **Checks.** `FoundationChecks.VictoryChecks` (pacts with every rival for 30 turns win nothing, two bars, `RetireConcord`), `EmpireChecks` (bars, the trait), `ContentChecks`, `FaithRealmChecks`, `TutorialChecks` (three victories, no pact). `-hudShot <folder> -reportOnly -reportSave <file>` now also handles a save that is not decided and photographs its Victory screen.

## Owner approval 13 Dec: the unit card's activity line stays inside the card (no save change)

The gold line saying what a unit is doing ("Auto-developing: on the way to build a road — Approx. 1 turns remaining") ran past the card's right edge. `FitLines` (`HudTheme.cs`) keeps a text on one line while it is readable and otherwise wraps it inside its box and shrinks it until it fits; the unit card uses it, with the Movement and Strength rows drawn a little closer to make room for two lines. Use `FitLines` wherever a one-line label can be long. `World.Remaining` says "1 turn", not "1 turns". Checked in the build on a copy of the owner's turn-87 save at 1920 x 1080 and 1280 x 800. Not hand-played.

## Owner reports 12 Dec, evening: eight play reports (no save version change; `World.outcome`, `outcomeTurn` load empty)

From the owner's own game (seven screenshots), discussed with ChatGPT before the work (its answer was checked against the code; what was and was not taken is in the owner's report of that day). Not hand-played.

- **A decided game says so** (`GameEnd.cs`). The owner's turn 87 was "stuck": the game had been won by Concord, but the only sign was a faded End Turn button. A panel now says Victory or Defeat, how and on which turn, with **Keep playing** (`World.PlayOn`: the outcome is saved in `World.outcome`, and from then on no victory ends the game, the player's or a rival's; only the player's fall does), How it was decided, Look at the map (End Turn then reads GAME DECIDED and reopens the panel) and Main menu. A fallen civilisation cannot play on. Guards in `UpdateConcord`, `CheckVictory`, the Transcendence stages and `UpdateReligiousVictory`.
- **End Turn** has no "Enter" caption (the key still works).
- **Moving the map** (`MapDrift.cs`): the arrow keys pan the map smoothly (they no longer step a unit one tile), and resting the pointer on the outer 6 pixels of the window for 0.18 s pans it that way (Settings: "Move the map when the pointer rests on the screen's edge", PlayerPrefs `RealmEdgeScroll`). Not while a full screen, menu or prompt is open or a text field has the keyboard; on the globe the arrows turn it.
- **Defence advice** (`CityNotices.cs`): `CanGuardCity` (a soldier, not a ship, not a Scout) and `GuardCount`. A finished-unit notice never suggests a Scout for defence; with national forces it says, in gold and whatever else is suggested, that soldiers are raised on Military > Forces, with an Open Forces button (`NoticeDefence`; the notice grows a line for it). Auto-manage's "is this city guarded" test uses the same rule.
- **The globe** (`GlobeArt.cs`): painted from a source of 3 to 8 pixels a tile made by the mini-map's painter (borders, cities, gateways), at the size it is shown (half size while being turned, then sharp), with reused buffers. The Rotate and Tilt buttons are gone; drag turns it.
- **Agents** (`EmpireBalance.cs`): `WorldFoundByYou`: you have seen part of the world, or seen a home-world gateway to it that your people understand. A world only a rival has found is still written in the Book of Legends (as travellers' tales) but `SpyReason` gives `NoWayThere` and no Send agents button shows.
- **Pact proposals** (`DiplomacyDeals.cs`): the Court answered a second proposal in one turn with a refusal in the leader's voice, though it had been turned away by a one-a-turn limit before anyone heard it. The player's limit is removed (rivals keep theirs); `ProposalWait` gives the remaining reasons (a proposal already waiting, the trade-talk limit) and the pact rows show them beforehand; `World.proposalPut` tells the Court whether to print the leader's reply or the plain reason (`ShowProposalAnswer`).
- **Divus Maximus removed** from the game at the owner's word: lessons, prompts, the god prompt and the favour note are plain words from "Your adviser"; no picture, face or toast is drawn; the welcome card is a plain panel; a hidden lesson leaves a "Show lesson" button; the lesson panel now sits just below the research card (`LessonTop` 104: at y 44 it covered the end of the card and cut its text on most displays); `-cheerShot` is gone. His pictures were moved out of the build to `Unity/Private/Guide-removed-2026-12-12` (private, never pushed). Lesson ids and saved progress are unchanged. Earlier entries below describe him as he was.
- **Farms set into their land** (`FarmGround.cs`, `FarmEraArt.FarmOnLand`): each farm picture's own olive lawn is found from the picture (flooded from its edge, never through a one-pixel gap into a tree), its dark rim removed, the lawn dissolved raggedly toward the edge and what is left tinted 72% toward the average colour of the land the farm stands on (`PixelArt.GroundAverage`), keeping its light and dark. One copy per picture and kind of land, at most one made a frame. `-oldFarmLand` shows the old look. Mines, forts and camps are unchanged.
- **Checks:** `TwelfthDecemberChecks` (from `ContentChecks`), `TutorialChecks`; `-hudShot <folder> -reportOnly` photographs and probes all of it (19 probes, passed at 1920 x 1080 and 1280 x 800; pictures in `Unity/Documentation/Play-Reports-2026-12-12`). With `-reportSave <file>` it loads that save instead: a copy of the owner's turn-87 save opened on the Victory panel, Keep playing reopened it and turn 88 ran.
- **Owner decision 13 Dec:** Concord was won on turn 87 with three non-aggression pacts held twenty turns. Claude and ChatGPT both recommended asking for defensive pacts with every surviving rival; the owner first chose to leave the rule as it was, then had the Concord victory removed altogether (see 13 Dec above).

## Owner brief 12 Dec: interface redesign, stages 1 to 6 (no save version change)

Brief, report, ChatGPT's map and two reviews: `Unity/Design/UI-Redesign-2026-12-12/`. Pictures: `Unity/Documentation/UI-Redesign-2026-12-12/`. Not hand-played.

- **Shared parts** (`UiKit.cs`): the brief's nine colours and one set of parts (panel, heading, button, tab, chip, row, tile, card, meter, value pair, trend chart). Text shrinks to a floor, then wraps; it is never cut. New full pages should be drawn with these.
- **State of the Realm** (`RealmStateUI.cs`, `detailsScreen` "Civics"): Overview, Society, Economy, Military, The Court, Chronicles. Advisers are ranked by urgency and each carries its evidence and a button to the place to act. Standings among known powers give a rank and a rough measure in words, never a rival's figure; nothing is compared before contact; foreign soldiers are counted only where seen. The six imperial directives are cards on The Court.
- **Record of the realm** (`RealmHistory.cs`, `World.RecordHistory` at the end of each turn): one line of figures a turn, saved with the game; older saves start an empty record. Checks `RealmHistoryChecks`.
- **Imperial City Ledger** (`CityLedgerUI.cs`, `detailsScreen` "Cities"): cards or compact rows, six orderings, production chosen in place by the same `ChooseProject` (Ctrl-click queues), world wonders with real effects. The Gates & Colonies shortcut shows only once another world, a colony or an explained gateway is known (`GatesShortcutShown`).
- **Technology information** (`TechInfoUI.cs`, "Details and unlocks" on the research screen): cost, progress, requires, leads to, what it gives by kind, resources revealed, reasons. Only what the rules grant; gateway projects stay hidden until a gateway is understood (`TechBenefitsShown`).
- **Heraldry & Identity** (`Heraldry.cs`, `HeraldryUI.cs`, `detailsScreen` "Heraldry", opened from Empire > Flag and identity): up to eight layers, each with symbol, colour, outline, size, turn, position and mirroring; drag with snapping; undo and redo; previews at true game sizes; legibility advice; random with locks; ten saved designs in PlayerPrefs `RealmFlagPresets`. A flag the ten old numbers can hold is still saved as those numbers; only a richer one uses `Nation.flagLayers` with `flagVersion` 2. Old emblems as layers are drawn pixel for pixel as before. Checks `HeraldryChecks`.
- **On-screen tests:** `-hudShot <folder> -realmOnly` (59 probes).
- **Not built:** second colour per symbol, custom colour picker, new painted symbols, demonym/house/motto fields, flag evolution, exact rival figures from intelligence.

## Owner request 12 Dec: a hundred automated games (no save change)

- Report, figures and ChatGPT's two reviews: `Unity/Documentation/Playtest-2026-12-12/`. Tool: `Editor/PlaytestProbe.cs`. A simple bot sat in the player's seat; nothing was hand-played.
- **Fixed:** three causes of End Turn taking 4 to 7 seconds (a route to a city ringed by enemies, auto workers choosing tiles across water, a crowd of rival soldiers each searching for a way into one city); two kinds of save that would not load (a city above size 40, a Worker building a camp); passengers left on water after a ranged kill; a captured city keeping its last owner's building payments; refitting units marching and fighting in a stack.
- **Fixed afterwards (owner-approved):** faith no longer crosses into or out of a world behind an unopened gateway (`FaithRealms.cs`: `FaithCanPass`, `HomeWorldCity`; checks `FaithRealmChecks`). A re-run of the same seeds, stopped by the owner at 55 games, had no invalid worlds; rivals still won by religion as often (24 of 55, median turn 235), so the bar itself was too low.
- **Religious victory chosen on New Game (owner request, 12 Dec):** the New Game world page has a row of four, in the right-hand column above Barbarians: **Off** (no faith can win; religion otherwise works as usual), **Late** (the standard bar, and a civilisation's faith can neither win nor begin its 40-turn hold before that civilisation reaches the Industrial Age), **Standard** (the bar below) and **Early** (the bar before the raise: half the people, half the rival capitals rounded up, 20 turns). The choice is saved with the game (`World.religiousVictory`; 0, Standard, in every older save, so no save version change), applies to the player and rivals alike, and is stated on the Victory screen's Religion line and in the option's hover text. To make room, the lines above Barbarians sit closer together and the wild animals' note is part of its heading; the owner's picture had no place for the row. The tutorial's last lesson now says a religious victory can be switched off. Checks in `FaithRealmChecks`; the New Game screen test presses all four and confirms a started game keeps the choice. Late has not been measured in whole games. Not hand-played.
- **Religious victory bar raised (owner decision, 12 Dec):** 65% of the home world's people (was half), the capitals of two thirds of the other civilisations, rounded up (was half), all held for 40 turns (was 20). Holy city, two sacred sites and the highest institution are unchanged. `World.ReligiousPeopleShare`, `ReligiousCapitalsNeeded`, `ReligiousHoldTurns`; checks in `FaithRealmChecks`. Measured on 20 automated games at the owner's request (the first 20 seeds of the earlier runs, `Unity/Documentation/Playtest-2026-12-12/run-3`): rival wins by religion fell from 7 to 4, the median win from turn 206 to 245; four of the seven earlier wins still happen exactly 20 turns later, so in those games only the longer hold made a difference. A small sample; not hand-played. The Victory screen's conquest line now counts only the rivals the rule counts (`ConquestAchieved`); it used to count the peoples of the parallel worlds too ("0 of 72").
- **Found, not fixed (owner to decide):** religious victory ends 33 of 100 games at about turn 232 with 22 of 99 technologies known; timber and stone pile up unused; gold piles up; rival armies are mostly archers; a rival can live on with no city; rival war moves still cost about 1.2 s a turn in the worst game. ChatGPT findings confirmed but not fixed: national Catapults and War Galleys pay no timber, the settler adviser counts resources not yet usable, the treasurer's science advice ignores the tax change.

## Owner decisions 12 Dec: Ice Age animals die out, animal dens (no save version change; `World.dens` loads empty)

- **Dying out** (`Dens.cs`, `DenRules.IceAge`, `LivingKind`, `IceAgeFades`). The cave lion, smilodon, woolly mammoth and woolly rhinoceros are placed as before while every home civilisation is in the Dawn Age, half as often once one reaches the Classical Age, and never once one reaches the Medieval Age. From then, each one still alive and out of your sight has a 1 in 6 chance a turn of dying; one note tells you when the last is gone. Cave bears, dire wolves and the six animals of 11 Dec stay all game.
- **Dens** (`AnimalDen`, `DensTurn`, numbers in `DenRules`). From turn 12, lairs of dire wolves or hyenas appear on unclaimed land in those animals' country, at least 10 tiles apart and 7 from any city or unit, one per 500 land tiles (1 to 8). Every 8 turns a den sends out one animal while fewer than 3 of its kind are within 5 tiles. A soldier who walks onto the den clears it; civilians pass by; a den that comes inside anyone's borders is abandoned. Clearing pays nothing (the owner said no to hunting rewards). A found den is noted, stays drawn once seen and is named on the tile card. Art: `Visuals/animal-den` (SpriteCook, 24 credits; candidates in `Design/Animals-2026-12-11/SpriteCook/den`).
- Not built: rivals deliberately seeking out dens (they clear one only by walking over it), a den marker on the mini-map, a tutorial mention.
- Checks: `AnimalRosterChecks`; `-hudShot <folder> -animalOnly` places a den. Not hand-played; every number is a first guess.

## Owner requests 11 Dec: six pictures, garrisons, new animals (no save version change)

- **Discovery picture has no square edge** (`PlayNotes.cs` `OrganicPicture`, used by `DrawGateScene`): the painting fades out in an uneven, ragged outline.
- **A found gateway no longer shows through the mist** (`IsoRenderer.cs`): the pass that redrew found gateways over the fog is gone and shore and river gateways are drawn before the mist, so the part on unexplored land is hidden like everything else.
- **The gateway study is named after the place** (`World.BuildNameFor(City,int)`): project 65 reads "Study the Broken Ring"; its list name is "Study a Strange Place"; no text names a gateway or a technology the people have not learned (`StudyMethodLine` says only how it is being done now).
- **Yield icons** (`InterfaceV4.DrawYieldPips`, `Resources/UI/Pips/pip-food|shields|trade`, SpriteCook 16 x 16; originals in `Design/Yield-Icons-2026-12-11`): a wheat ear, a hammer and a coin replace the green, orange and yellow squares on the city screen's land; squares remain as the fallback.
- **City plate hover gives the turns of each line** (`PlateTurnsLine`): "Settler: 5 turns  •  Granary: 6 turns", from `World.LineTurns`. Compiled; not photographed.
- **Shorter route plate** (`RoutePreview.RoutePlateText`): arrival, then "14 movement · 2 of 4 left"; the per-step line is gone and the drag hint is hidden while the plate shows.
- **Garrisons** (`Garrison.cs`, `GarrisonRules`, on through `EnableGarrisons` in StartGame and LoadFile, off in `World.New`; research and sources in `Design/Garrisons-2026-12-11/GARRISONS-RESEARCH.md`): a city of size 6+ with no soldier within 2 tiles loses 1 content place (2 at size 13+); each soldier in the city keeps 1 citizen content up to a limit by government (Tribal 2, Monarchy 3, Collectivism 3, Republic and Democracy 0; never more than half the city); soldiers in a captured city give back up to 2 of its 3 lost places. Shown in the "Why?" panel. Measured with `AiCompareProbe -probeSwitch garrison` (4 games, 150 turns): rivals are not hurt, so it applies to everyone (`GARRISON-COMPARISON-RESULTS.md`).
- **Hunters keep apart** (`Wildlife.ShunRival`): a hunter that finds another kind exactly two tiles away spends its first step moving off; side by side they fight as before.
- **Six new animals** (`Wildlife.cs` kinds 7-12: spotted hyena, tiger, crocodile, aurochs, bison, red deer; `AnimalCatalog.Waterside`, `Timid`; art `Sprites/animal-7..12`, `Visuals/Animals`; table and costs in `Design/Animals-2026-12-11/ANIMALS-REWORK-PROPOSAL.md`). Hunting rewards, dying-out and dens are not built.
- Checks: `GarrisonChecks`, `AnimalRosterChecks`, `GraphicsChecks` (13 animals). `-hudShot` with `-landmarkOnly`, `-stageOneOnly`, `-animalOnly`. Not hand-played; every number is a first guess.

## Owner plan 6 Dec, second part: technology cards, interface size, ambitions prototype (no save version change)

- **Technology cards say how long** (`TechTreeScreen.cs`, `HudTheme.cs`, `GuidePromptsUI.cs`). Every card that can be researched shows its cost and the turns at the present rate ("60 Science  ·  5 turns"; "no science coming in" when there is none), the one under study shows "done / cost  ·  N turns", locked cards show the cost and what they wait for. The turns are `World.ResearchTurns`, the figure the rules use. Also on the map's research card, the detail panel, the queue and the guide's research prompt.
- **Interface size** (`UiScale.cs`; Settings > Interface size, Smaller / Larger / Default; PlayerPrefs `RealmUiScale`). 75% to 100% in steps of 5. It applies to the playing screen only (map, HUD, prompts over the map): the canvas there becomes 800 / scale units tall (`HudTheme.MapH`, `BottomShift`, `VShift`), so everything is drawn smaller and more of the map shows; bottom panels follow the bottom edge. Full-page screens keep the 800-unit page, because they already fill it and cannot grow or shrink without a redesign; for the same reason there is no setting above 100%. Never below 760 screen pixels' worth of text height (`EffectiveUiScale`). Development runs use 100% unless `-uiScale <n>`. `-hudShot <folder> -uiScaleOnly` (7 probes). The map's tiles shrink with it; zoom is not compensated.
- **Strategic ambitions, prototype, OFF** (`StrategicAmbitions.cs`; `World.ambitionsOn`, not saved, false everywhere in play). Azure Crown (maritime commerce), Frostpeak Realm (industry and defence), Oasis Sultanate (commercial prosperity) and Steppe Horde (mobility and expansion) each have a table of soft weights (`Ambition`), capped at `Ambitions.Cap` 14 points, added to a rival's settlement score in `AssessSettlement` from tiles and resources that people already knows. Settlement choice is the only decision hooked. Personality, traits, agendas and diplomacy flavours are untouched.
- **Comparison tool** (`Editor/AiCompareProbe.cs`): `-executeMethod ParadigmRealm.AiCompareProbe.Run -probeOut <file.md> [-probeTurns 150] [-probeSeeds a,b,c]` plays each seed twice, ambitions off and on, the four kingdoms in rotated seats, the player passive, and tables settlement, resources, trade, pacts, wars, growth and technology, with every city founded. First run (4 seeds, 150 turns) in `Documentation/Ambitions-2026-12-06`: the effect is small and mixed. Oasis settled by fresh water more often (0.8 to 1.5 cities) and Frostpeak beside slightly more high ground (1.6 to 1.9 tiles); Azure Crown did not settle the coast more (2.3 to 2.0) and the Steppe Horde's sites did not change. Gold, pacts and war figures moved too, but with four games those are within what one changed city site does to a game, not evidence. Not tuned yet; not ready to switch on.
- **For the owner's review, nothing integrated:** `Design/Lore-2026-12-06/NEW-LORE-FOR-REVIEW.md` (five missing playable kingdoms with proposed rules, the two set-aside ones, and the gateway spoiler audit) and `AURELIAN-BENCHMARK-FOR-REVIEW.md`.
- Not hand-played.

## Owner brief 6 Dec, stage one: auto-explore, end-turn list, route preview (no save version change)

- **Auto-explore never waits in silence** (`EmpireSystems.cs`, `ExploreStep`). Measured with `Editor/ExploreProbe.cs` (5 seeds, 120 turns, 5 explorers each): the "stuck" explorers were not lost for a path; they were waiting with no end. An explorer attacked by a beast rested until fully healed and would not go on while a hunter stayed within four tiles (hunters stalk, so that could last for ever), and a Scout with no way past the animals it keeps clear of simply stood. Now: a healed unit explores on at once; a hurt one that cannot heal stops after `RecoverLimit` 12 turns; a Scout held by animals stops after `HeldLimit` 3 turns; a target whose route was blocked is left for `FailedTurns` 3 turns and another is chosen the same turn; any explorer that has not moved for `StuckLimit` 5 turns stops. Each stop writes a note and leaves the unit idle (so it is offered to the player). Nothing is moved or revealed. The unit card says "Recovering (6/10), then exploring on" or "Waiting: wild animals block the way" (`World.ExploreActivity`). After the change the longest wait in the same probe is 6 turns, each one labelled. The trackers are not saved.
- **End-turn list** (`EndTurnList.cs`). The End Turn button shows "N waiting". The button and the Enter key both call `RequestEndTurn`: with something waiting, the first press opens a list above the button; a line goes to the research screen, the unit or the leader; "End turn anyway" or Enter again ends the turn; Esc closes. Listed: no research chosen (when something can be studied), each idle unit with movement (`IdleUnits`, so never sleeping, fortified, exploring, working or routed units), a pending proposal or a leader's call. All are reminders; the game's own required prompts already hold the button and no new blocker was added. A line's x puts it aside for the turn. Settings has a switch for each kind (`RealmRemind0..3` in PlayerPrefs). Presses within 0.4 s of a turn finishing, or 0.35 s of the list opening, are ignored, so a held key cannot end two turns. Development runs still call `EndTurn()` directly.
- **Route preview** (`RoutePreview.cs`). While the right button is held on the map, or in Move mode, the selected unit's way to the tile under the pointer is drawn: gold for this turn, pale blue for later turns, a numbered marker where each turn ends, each step's cost on short journeys, and a plate with arrival ("Arrives in 2 turns"), movement used and left, and the kinds of step on the way (road 1, open ground 2, rough ground 3, river ford, woodland trail, ice). `World.RoutePlan` uses `Route` and `StepCost`, the same as orders and `Move`; a step the unit cannot afford waits a turn, as `Move` refuses it. Undiscovered tiles are counted as open ground, marked "?", and the plate says it is an estimate. A place with no way shows a red X and the reason. Not modelled: a stack's slower members, and things that change after the order (a unit stepping into the way).
- **Checks:** `StageOneChecks.cs` (healed explorer goes on; unhealable one stops with a note and is idle; unmoving one stops; nothing left stops; forecast turns and movement equal what `Order`/`ContinueOrder` do for Warriors and Scouts; unknown land is an estimate; an impassable place is refused). `-hudShot <folder> -stageOneOnly` (`StageOneShot.cs`) photographs it; pictures in `Unity/Documentation/StageOne-2026-12-06/`.
- **Lore export:** `Editor/LoreExport.cs` (`-executeMethod LoreExport.Run -loreOut <file>`) writes every civilisation's text to `Unity/Design/Lore-2026-12-06/CIVILISATION-LORE.md` for the owner to edit. Seven civilisations have no lore entry: Sylvan Court, Crystal Dominion, Lutetian Empire, Sunspire Emirate, Lionmarch Kingdom, Jade Dynasty, Serpent League.
- **Not hand-played.** Still to do from the brief: technology cards, interface size setting, lore audit, styling pass, and the guide's name (owner's decision).
## Owner decision 6 Dec: gateways found as landmarks (no save version change)

- **Why:** the discovery screen described a door with an iron bar and a gold lock that no picture shows, and said "gateway" and "another world" at first sight. Now a gateway is first a strange place with the name of its design, and what it is must be learned.
- **Where:** `GateLandmarks.cs`: `LandmarkName` (the design's name, "Broken Ring"; "Standing Stones" for a gate with no design), `GateExplained(owner, t)` (seal read by that civilisation, or open), `LandmarkTitle` ("The Broken Ring", then "The Broken Ring — Gateway"), `LandmarkStatus` (Unexplained / Its seal has been read / Open), and `GateLandmarks.Discovery`: two paragraphs for each of the 12 designs that describe only what its panel picture shows, then how the scouts named it.
- **Surfaces:**
  - **Discovery screen** (`DrawGateScene`): landmark title and text. The record line is "The X has been marked on your map and recorded in the Book of Legends." in EB Garamond 18. "It will not open. Not yet." is gone.
  - **Map and cards:** the map plate (`IsoRenderer`), the tile card (`DrawTileCard`) and the note on finding it all use the landmark name.
  - **Unit order and messages:** a unit standing on it has the order "Examine" until the seal is read, then "Gateway". Stepping on it says "Your Warrior stands at the Broken Ring. Nothing happens."
  - **Rumours:** they speak of "a strange ruin of ancient stone".
  - **Capitals:** sentences keep the name's capitals (`ToLower` removed).
- **Book of Legends** (was "Legends of the sealed worlds", `RealmsUI.DrawLegends`):
  - A Places page lists every found landmark with its nearest city, status and the scouts' description. Tabs show only known worlds; there are no "Unknown world" tabs.
  - `WorldKnownAtHome` counts a found home gateway only once that civilisation has explained it, so finding one no longer reveals its world, and agents cannot be sent there until then (`SpyReason`).
- **Tutorial:** the lesson "Strange places" (id `gates`) no longer says what lies beyond.
- **Unchanged:** the gate's identity, seals, rules and the Gates and colonies screen.
- **Checks:** `ContentChecks` (found keeps the world unknown; read seal reveals it) and `NovemberRequestChecks` (rumour wording). `-hudShot <folder> -landmarkOnly` photographs all 12 discovery screens, and for designs 1 and 4 also the map, tile card, Book of Legends, then the same after the seal is read.
- **Not hand-played.**
## Owner brief 5 Dec: balanced resource placement (no save version change; new worlds only)

- **Brief:** stop local oversupply. Every capital gets a fair start, the early strategic resources (copper, iron, horses) are few and spread out with gaps, luxuries are regional, later strategic resources are placed at generation and revealed by technology, and no city site reaches two copies of one guarded resource.
- **Where:** `ResourceBalance.cs` (`ResourceTuning` holds every number; `World.PlaceBalancedResources` runs after the old passes in `World.New`, so terrain and the random stream are unchanged; `PlaceThemedRealmResources` for realms). The old placement stays behind `-oldResources` (`World.LegacyResources`). The fixed demonstration scenarios (woodland, valley, valley talks, granary) are built with `World.WithOldResources` so their hand-checked numbers hold.
- **Rules:**
  - Each capital gets one early food in its own land (radius 2), chosen from what suits its ground, plus stone where it has no hills to quarry, otherwise a second food.
  - Each capital gets a home pattern of copper, iron and horses: one in its own land, one beside its likely second city (4 to 6 tiles out), and one it lacks.
  - The lacking type is placed as a frontier prize between neighbouring capitals (judged in Settler turns over land, at most 14 turns, gap at most 4). Further copies go far from every capital.
  - Early copies of each type: civilisations + 1, at least 3.
  - Luxuries: 4 + (civs - 1)/2 types (4 to 8), each with civs + 1 copies (3 to 5), in a region of radius 12.
  - Later strategic resources: civs - 1 copies (2 to 4). The rest is filled to about 20% of eligible land plus workable coast.
  - Guarded deposits (strategic and luxury) are at least 5 apart, 7 preferred. Ties go by tile order, so the same seed gives the same map.
  - Where no suitable ground exists, a free tile is turned to hills and a note is kept (`World.resourceNotes`).
- **Supersedes** the 5 Dec "copper and stone within 3, iron within 6" guarantee: `PlaceStartMetals` still runs, then the balanced pass clears and re-places home resources. Copper, iron and stone stay visible from turn 1.
- **AI:** `SettlementStrategy.AssessSettlement` scores resources with `World.ResourceNeedValue`:
  - A first source of a strategic resource needed soon is worth +30; a second copy is worth its normal value, a third and more a third.
  - For luxuries, a first copy is worth +8.
  - A deposit seen but not yet known counts half.
  - The rules are the same for human and AI; the human gets no hidden help.
- **Audit:** `ResourceAuditTool.Run` (`-executeMethod ResourceAuditTool.Run -auditOut <folder> -auditScale 1`) runs the old and the new placement on the same seeds and writes `report.txt`, `notes.txt` and overlay data. The results and three overlay pictures are in `Unity/Documentation/Resources-2026-12-05`.
  - On 100 standard seeds, city sites reaching two copies of one guarded resource fell from 460 a map to 0.
  - Iron went from 90 deposits a map to 4.
  - Contested neighbour pairs went from 85% to 82%.
  - Density went from 24.6% to 19.9%.
- **Not solved by placement:**
  - Strategic use is yes/no: one connected deposit supplies all units, and iron's arms bonus is yes/no.
  - Exports through contracts do not use up the exporter's copy.
  - The production bonus from worked strategic deposits is capped at 40% a city.
  - So a second deposit matters only for horses (per source), the city bonus and trade.
- **Known gaps:**
  - Capital plus best second city holding all three early types is now 6 to 18% (old 21 to 26%). This is by design: each home lacks one type.
  - Low land maps sometimes get only 2 copies of a luxury.
  - Frontiers between far-apart capitals can be 13 to 20 turns away.
  - Terrain is sometimes turned to hills.
  - Not hand-played; how the AI actually races for prizes is not measured in play.

## Owner art 5 Dec: all 104 resource pictures replaced (no save version change)

- The owner supplied a new set of all 104 resource pictures (`Paradigm-Realm-All-104-Resource-Sprites.zip`, named "NNN Name.png"); each replaces `Sprites/res-NN.png` at the same pixel size with a transparent background, `.meta` files kept. The 23 resources with no picture are unchanged and still not placed. Checked: contact sheet of all 104, a fresh start photographed with `-startMetalsOnly`, engine checks pass. Not hand-played.

## Owner request 5 Dec: copper, iron and stone matter from the start (no save version change)

- **Report:** "need to look at copper, iron, stone to be a critical resource at the start of the game. none of these resources even appear". Iron was placed (hills, volcanic ground, one hill two tiles from each start) but stayed hidden until Mathematics, where `iron` is folded; copper and stone stayed hidden until Bronze Working (`mining`).
- **Seen from turn 1:** `World.SeenFromStart` / `ResourceSeen` show copper, iron and stone on the map, the mini-map resource layer and the tile tooltip from the first turn ("yields and use need Bronze Working / Mathematics"). Their yields, mines and strategic use still wait for the technology (`ResourceKnown` unchanged).
- **Near every start:** `World.PlaceStartMetals` (`ResourcePlacement.cs`, new worlds only) makes sure each civilisation (not native peoples) has copper and stone within 3 tiles and iron within 6, at distance 2 or more, on suitable ground where there is any, otherwise on a free tile turned to hills.
- **Early soldiers:** Spearmen now need a mined copper deposit joined to the capital by road (`UnitResource[7]`), as Riflemen and Catapults need iron and mounted units horses. Without it Warriors stay on the build list. `HasDomesticResource` now asks for a mine on any mineral (was iron and gold only), so copper needs a mine, not a farm. Stone already feeds building materials.
- **Checked:** engine checks for visibility, the start guarantee on six seeds, and Spearmen needing copper; `-hudShot <folder> -startMetalsOnly` photographs two fresh starts (`Unity/Documentation/StartMetals-2026-12-05`). Not hand-played; how often AI rivals mine copper and build roads for Spearmen is not measured.

## Owner reports 4 Dec: towns set into their land, no lines between tiles, mini-map wraps (no save change)

- **Towns:** "you can still see the squared base to the city from when the game used to be a square tiled game ... make the city blend more naturally into the surroundings". The town pictures (`Sprites/city-*`) stand on a painted lawn; the 12 Nov cut only rounded it, so a bright meadow-green plot still sat on jungle, savanna and sand. Now, for towns only (farmsteads unchanged): the lawn fades out close to the houses (`SceneryArt.SettledFoot(..., town)`, edge .38 instead of .72), lawn boxed in between huts fades too, a soft clearing of trodden ground in the land's own colours lies under the town (`IsoRenderer.DrawTownGround`, the gateways' `GateClearing`), and in forest, jungle, snowy forest and mangrove the tile keeps its trees round a clearing for the houses (`GateArt.TownWoods`). Not under fog and not on river tiles (the town stands on the bank there). The gateways' growth over the foot was tried and dropped: round a town it made a V-shaped hedge. `-oldCityLand` draws towns as before, for comparison.
- **Lines between tiles:** land remembered but not in view was darkened tile by tile (`Remembered` .58), so it met land in view in stepped hexagon edges. It is now lightly dimmed (.82) and the soft mist over it (`MistThin`, alpha .46, was .3), which spills over tile edges, does most of the darkening. The ground itself is one continuous painted field and had no seams; national borders keep their lines.
- **Mini-map:** "when you pan on the mini map you should just be able to keep panning and it'll take you back to the start". On a round world (`world.Sphere`, the default) the zoomed window no longer stops at the east or west edge (`MiniDrawn`), the world is drawn again beside itself (copies overlap a pixel, so no hairline), the view frame and clicks work on either copy, and the window follows the view the short way round (`MiniFollow`). Flat maps keep their edges, as their main map does.
- **Checked:** `-hudShot <folder> -cityLandOnly` (`CityLandShot.cs`) founds a town on jungle, forest, grassland, savanna, desert, snowy forest and mangrove and photographs each, then the land at normal zoom and the mini-map zoomed in at the western edge; compared with `-oldCityLand`. Not hand-played.

## Owner request 3 Dec: gods, stage 1a, patron favour (private test build only; no save version change)

Design: `Design/GODS-DESIGN-2026-12-03.md`. The pantheon becomes the civilisation's patron god, whose favour (-100 to 100, shown only as a mood: Wrathful, Displeased, Watchful, Pleased, Blessed) answers deeds. It is switched by `World.gods`, which is on only in new games started with `-gods` (the **Paradigm Realm - Gods Test** desktop shortcut) and in the saves those games make. The public build and every older save keep it off, so nothing changes for them; the new fields (`gods`, `godStates`) load empty.

- **Rules** (`Gods.cs`, every number in `GodRules`, the player's text written from it): deeds for each of the six patrons; one-way drift (positive favour fades 1 a turn to 19, displeasure stays); a named grievance ("since Tallowmere starved (turn 41)"); a review every 10 turns (offset by civilisation) that may bring a 10-turn boon or wrath, local, temporary and never destroying anything; offerings that lift favour one band and never above Watchful, once per 10 turns, for 3x the average faith income of the last 10 turns (at least 30 per era); rivals make offerings when Displeased or worse.
- **Hooks:** growth and starvation (`CityStrategy.cs`), finished farms, mines and camps (`World.cs` worker jobs), pillage (`World.Pillage`, barbarian raiders), buildings and wonders (`CompleteBuilding`, `CancelWonderRivals`), agreements signed and broken by one side (`DiplomacyAgreements.cs`), city captured (`CityCaptured`), and `GodsTurn` in `TurnSteps` after `LifewaysTurn`. Effects go through `ApplyReligionYields` and `ReligionContent`.
- **Religion page** (`GodsUI.cs`): one band at the foot of Your faith with the mood, grievance and any boon or wrath, what the patron wants, what angers it, how to mend it, and the offering button with its real price and result. When gods are on, at most six faiths are offered for founding, so the band fits.
- **Test position:** starting with `-gods` writes the named save "Gods test - Harvest Mother" once (`World.GodsScenario`): a capital of 2, so a Settler can be built at once, the Harvest Mother as patron, and a Scout on the nearest unclaimed river site.
- **Not built yet:** the Full details Gods section; Ancestor Spirits' battle won on your own land; God of Trade's war on a trading partner; razing (the game has none); Oracle's Scout-revealed land and Festival Gods' content buildings as repair deeds. Some boons and wraths are simpler than the note's first table: Forge +2 production in cities building a wonder, Trade wrath -1 gold in every city, Ancestors' boon +1 content in cities of 30 turns or more. City age stands in for years held.
- **Checked:** `GodsChecks` (in RealmTools.Checks, which passes): table complete and text from the numbers, mood bounds, the test position (Settler available, site unclaimed), deeds and the named grievance, one-way drift, offering price and limits, wrath that ends and returns the food, a boon, ten real turns valid, and a world without gods unchanged. `-hudShot <folder> -godsOnly` photographs the page Watchful, Displeased (with and without the faith), Pleased with a boon and Wrathful: nothing cut off. The founding-buttons layout with gods on was not photographed (it needs Mysticism). Not hand-played; the owner's playtest is the test of this stage.

## Owner report 2 Dec: gateways blend into their land (no save change)

"gates must blend into the map, not be at odds with the environment": a jungle gateway stood on a bare round lawn among the trees. Two causes, both fixed:

- **Painted ground in the pictures:** each design was cut from its painting with a rounded patch of the painting's own grass, sand or gravel, which covered the tile's land. `Design/Gateways-2026-12-01/gate_ground_cut.ps1` recuts the same boxes from the original paintings and removes that ground (green for the grass designs, warm sand for the Buried Frames, the edge's main colours for the gravel ones), with a short fade beside the stonework. One mask serves dormant, active and glow, so size and ground point are unchanged. Done for designs 1, 2, 4, 5, 7, 8, 9, 11; the earlier cuts are in `before-ground-cut`. The Mountain Shutter, Shoreline Iris, Drowned Passage and Weightless Seal keep theirs (rock face, water, pit).
- **No trees on the tile:** a gateway tile drew no scenery. In forest, jungle, snowy forest and mangrove it now keeps its trees with a small ragged clearing at the gate's foot (`GateArt.cs`: `GateWoodland`, `GateWoods`).
- Checked: RealmTools.Checks passes; `-hudShot <folder> -gateOnly` (31 probes pass) photographed every design. Not hand-played.

## Owner request 2 Dec: tile improvements redrawn for the map's angle (no save change)

"Lets rework all the city tile improvements they need to be scaled and the perspective needs to be changed to suit the angle of the game." The old pictures were 45-degree isometric diamonds, larger than a tile. Every improvement is now redrawn in SpriteCook in the map's front-facing three-quarter view (camera to the north, buildings square to the viewer) on flat hexagonal ground, and drawn to a share of the tile's width with its foot on the tile, so it stays on its own tile at every zoom.

- **Mine, fort:** `Sprites/improve-mine`, `improve-fort` replaced (same .meta); drawn by `DrawImprovementArt` (`ImprovementArt.cs`, `MineFit` .78, `FortFit` .9); smaller on the dry spot of a river tile as before.
- **Timber and stone camps:** new `Sprites/improve-camp-timber`, `improve-camp-stone`; `DrawOutpost` (SiteUI.cs) draws them at `CampFit` .8 with a pennant in the owner's colour; the code-drawn camp stays as the fallback.
- **Farms:** all 36 `Sprites/farm-<age>-<n>` redrawn from the same designs (two drawings each, the better one picked; Classical one each). The 1024-pixel pictures were cut from their dark backgrounds locally (`farmcut.ps1`, 256 wide). `DrawFarmPicture` is unchanged.
- **Kept:** the old pictures in `Design/Improvement-Art-2026-12-02/originals`; every drawing, the picks, sheets and scripts in its `SpriteCook` folder. About 2,400 SpriteCook credits in all; 3,588 left.
- **Shots:** `-hudShot <folder> -improveOnly` (`ImprovementShot.cs`) builds farms, roads, mines, forts and both camps round a city and photographs them at three zooms and the farms of every age.
- Checked: RealmTools.Checks passes; build screenshots at every zoom and age. Not hand-played.

## Owner request 2 Dec: a full tutorial (no save change)

- **23 lessons from Divus Maximus (`Tutorial.cs`):** looking around, units, founding, the city, production, research, the ages, moving, ending the turn, Workers, reading the land, growth, order, gold, timber and stone, raising soldiers, fighting, beasts and barbarians, more cities, faith, neighbours, the gateways, and winning and saving. Lessons that ask for an action finish by themselves when it is done (or with Skip this step); the others have Next. Gold, order, the wild, faith, neighbours and the gateways are brought forward, once the first city stands, when their moment comes early. A lesson book (Lessons button on the panel, or Settings > Tutorial lessons) reads any lesson again, marks the finished ones, and can start them over.
- **Checked:** Unity RealmTools.Checks passes, including the new `TutorialChecks` (every lesson once, short enough for its panel, and the rules the lessons state still hold). A Windows build ran `-hudShot <folder> -tutorialOnly`: 9 of 9 probes pass and every lesson panel, the brought-forward Gold lesson and the book were looked at for cut text. Not hand-played. The old ?/F1 help page was not changed and is out of date.

## Owner brief 1 Dec: twelve terrain-specific gateways (save version 47)

- Every gateway end now has one of twelve designs chosen from the land under it (Broken Arch, Sunken Steps, Mountain Shutter, Broken Ring, Jungle Blades, Shoreline Iris, Old Shaft, Buried Frames, Unsealed Barrow, Drowned Passage, Deep Lift, Weightless Seal), dormant and active, from the owner's archive. One rule (`World.DesignFits`, `GateSites.cs`) maps terrain IDs, hill woods, mountains, shores and river tiles to each design and is used by generation (`PlaceGateways`), the valley demo, checks, save migration and terrain edits (`TerrainEditAllowed` in worker clearing and the rift's landing). Sites (design, facing) are saved (`World.gateSites`); older saves are resolved in place or moved to the nearest fitting free tile with every reference (`MoveGateEnd`), or recorded in `unresolvedGates`. Art: `Resources/Gates` (cut by `Design/Gateways-2026-12-01/gate_cut.py`), drawn by `GateArt.cs` with an aperture-only breathing glow, both states in one rectangle, leaning designs after the mist, no glow out of sight; old nine-style art moved to `Design/Gateway-Art-Retired-2026-12-01`. Gameplay style (`GateStyle`, seals, costs) unchanged. Checks `GateSiteChecks`; `-hudShot <folder> -gateOnly` (28 probes pass; screenshots in `Documentation/Gateways-2026-12-01`). Full handover with the terrain mapping and limits: `Design/Gateways-2026-12-01/HANDOVER.md`. Not hand-played.

## Owner requests 1 Dec: new city opens its screen, explorers visit villages, animals repainted (no save change)

- **A new city opens its screen:** confirming a city's name now opens that city's management screen (`OpenCity` in `TilePrompts.Found`).
- **Explorers detour to villages:** an exploring Scout or soldier that knows of a tribal village nobody has visited, within 10 tiles and 14 steps on its own world, walks there first (the visit is the existing `VisitVillage` gift), then explores on (`VillageLure`, `VillageLureReach`, `VillageLureSteps` in EmpireSystems.cs; villages another civilisation holds are not detours). Checks `VillageLureChecks`.
- **Wild animals repainted** in the units' painted style with the Paradigm Sprite Forge (`Sprites/animal-0..6`; lion, bear, wolf, sloth and mammoth painted from the Horseman sprite at strength 0.92 for the units' three-quarter stance; smilodon and rhinoceros repainted from their own pictures at 0.72 so the sabres and horn survive). Originals and the Forge outputs are in `Design/Animal-Art-2026-12-01`, with `animals-on-map.png`. Drawn at 34 (hunters) and 44 (grazers) instead of 40/48 since the new art fills its frame. `-hudShot <folder> -animalOnly` photographs them beside a Warrior and a Horseman. Not hand-played.
- **Wild animals redrawn and animated (owner request, 2 Dec 2026: "i do not like the new animal sprite. use sprite cook to redraw and animate them in the same style as the civ units"; replaces the Forge repaint of 1 Dec):** each of the seven animals redrawn in SpriteCook with the Warrior, the barbarian raider and the Horseman as style references (two versions each, the better one chosen), installed at 128 x 128 with feet on the bottom row (`Sprites/animal-0..6`, .meta files unchanged). Each has a six-frame walk and an eight-frame attack, also SpriteCook (`Visuals/Animals/animal-K-walk-00..05`, `-attack-00..07`, 192 x 192). `AnimalMotion.cs` finishes the picture as a unit's is (`PixelArt.UnitSprite`, `SoftTexture`), draws it in the unit's box with feet on its floor (`AnimalScale`: mammoth 1.2, rhinoceros 1.08), matches each clip to the standing picture as unit clips are (`MatchStill`, split out of `MatchStanding`), walks while gliding, faces the way it walked or struck, and plays the attack with a lunge when `World.animalStrikeLog` records a blow (logged in `AnimalAttacks`, `AnimalAttacksRaider`, `HuntGrazer`, `HuntersClash`; not saved; a blow waits for the walk to it). The health bar sits over the figure's top. Drawing only; rules unchanged. Candidates, sheets, `install_animals.py` and `animals-installed.png` in `Design/Animal-Art-2026-12-02`; `GraphicsChecks` requires every frame; `-hudShot <folder> -animalOnly` now probes every kind's art, a walk and a strike (10 probes pass; shots in `Documentation/Animals-2026-12-02`). About 690 SpriteCook credits. Not hand-played.

## Owner request 1 Dec: the main menu in the New Game pages' look (no save change)

- The opening screen now uses the New Game pages' frame, header, lettering and buttons (`MainMenuUI.cs`, replacing `DrawMainMenu` in RealmGame.cs): `Resources/UI/Setup/setup2-menu` is the Choose-your-civilisation picture with its title and dividers cleared (body grain mirrored from the clean card area), the title PARADIGM REALM is live in the pages' cream capitals, the world painting (`Visuals/title-world`) sits in a gold-ruled panel on the left, Load a saved game / How to play / Artwork gallery / Quit are the pages' option bars on the right, and New game / Continue (Resume) are the pages' two large buttons along the foot (`setup2-big-on`, `setup2-big`, cut whole from the picture). The "start again?" and "quit?" questions are a gold-ruled box in the same style. Laid out in the picture's 1672 x 941 pixels (`SetupMatrix`). `-hudShot <folder> -setupOnly` now photographs it (`menu-main`, `menu-session`, `menu-confirm`) and presses New game, How to play, Load, the question and Cancel (25 probes pass at 1920 x 1080). Not hand-played.

## Owner request 1 Dec: music on the opening screens (no save change)

- The owner's theme "Paradigm Reborn" (`Resources/Audio/paradigm-reborn.wav`, the owner's file unchanged, 4 min 13 s) loops on the main menu, the New Game pages and the saved-games screen, fades in, and fades out over 2 seconds once the world map shows; returning to the main menu brings it back (`MenuMusic.cs`, `MenuMusicStep` from `Update`). Settings > "Music on the opening screens" turns it off (PlayerPrefs `RealmMenuMusic`). Development runs (`-...Shot`, `-...Probe`, batch mode) stay silent. Streamed and Vorbis-compressed in builds (`Editor/MusicImport.cs`; about 6 MB in the build). Unity's audio module was off in `Packages/manifest.json` and is now on; an AudioListener is added at runtime (the scene had none). `RealmTools.Checks` requires the track to load. Built; launched without errors in the log, but the sound itself was not heard by Claude. Not hand-played.

## Owner request 29 Nov, night: unique unit suites designed (design only; nothing in the game)

- A suite of four unique units for each of the 28 playable civilisations (fantasy kingdoms 0-16 without the Sylvan Court and Crystal Dominion, the Zarevan Crown, the twelve real-world civilisations): the existing unique unit plus three new ones, one each in the Dawn, Classical, Medieval and Industrial ages, each replacing a common unit with about two points over it and one signature rule. Research, decisions and the implementation plan in `Design/Unique-Units-2026-11-29/UNIQUE-UNITS-2026-11-29.md`. Prototype art from the Paradigm Sprite Forge ("painted" style, img2img from the game's own unit sprite at strength 0.85; animals at 0.92): `sheets/` per civilisation, `overview.png`, `sprites/` (112 at 128 x 128), `trials.png`. Not in the rules, not in the build; every number is a first guess. The 125 parallel-world peoples are left for a later pass.

## Owner request 29 Nov, night: more Settlers (no save change)

- Settler limit 2 + 1 per 2 cities, at most 6 (`UnitLimitRules.Limit` case 0; was 1 + 1 per 3, at most 4). Owner: "1 settler for 1 city makes no sense". Applies to every civilisation, rivals included. Unity checks pass (including the rival pacing check in `EmpireChecks`). Not hand-played.

## Owner request 29 Nov: world news and rival voices (no save version change; `news`, `voiceLast` load empty)

First of the five "living world" ideas in `OWNER-PRIORITIES-2026-11-29.md`. Nothing here changes the rules.
- **World news** (`WorldNews.cs`): `TurnSteps` photographs the world when End Turn starts (`TakeNewsSnapshot`) and `NewsTurn` compares at the end, so it works the same right after loading. News: a rival founds, takes or loses a city, begins or completes a wonder, enters a new age, or two others go to war or make peace. Only home-world rivals and peoples you have met make news; an unmet people is never named (`ConcealUnmet`); their wonders reach you as travellers' tales with a direction from your capital; a city out of sight of an unmet people is not news. The newest 60 items are saved (`World.news`).
- **Panel and rings** (`WorldNewsUI.cs`): "World news" under the notes on the right, this turn's and last turn's items, only as many as fit above the mini-map (y 540); a click takes the map there if you have seen the place; the cross hides it until there is news again. A gold ring breathes on each place in sight where this turn's news happened, fading after 12 s. The Chronicle lists all of it under "News from the wider world".
- **Rival voices** (`LeaderVoices.cs`): a met leader speaks on the existing call panel when you found a city within 5 tiles of their land, when you complete a wonder (a Builder of Wonders first), when they enter a new age before you, and by agenda: a Builder of Wonders announces a wonder it has begun, the Hungry for Land boasts of a city founded within 8 tiles of yours, Respects Only Strength crows over a war. The tone follows their attitude to you (warm, cool, hostile), with varied lines. At most one remark a turn, none within 3 turns of the last, a leader waits 12 turns before speaking unasked again (`VoiceGapAny`, `VoiceGapPerLeader`, `voiceLast`).
- Checks: `WorldNewsChecks` (each kind of news, unmet peoples unnamed, the neighbour's remark once, saving, 25 turns). `-hudShot <folder> -newsOnly` photographs the panel, rings and a remark (3 probes pass). Not hand-played; how often remarks come in a real game is unmeasured.

## Owner priorities 29 Nov, stability pass: smaller saves, no mini-map stall (save version 46)

Read `OWNER-PRIORITIES-2026-11-29.md` for the owner's ranked priorities. Measured on the owner's two latest saves (100,872 tiles, 47 and 76 nations, turns 31 and 36) with `-turnProbe`; End Turn itself was 0.2-0.9 s.
- **Smaller saves** (`SaveCompaction.cs`): each civilisation's map knowledge (`Nation.known`, one flag a tile) was written as true/false words, 46 of an 86 MB save. It is now saved packed as bits (`Nation.knownBits`, `ISerializationCallbackReceiver`); the live `known` array is unchanged and `[NonSerialized]`. Older saves load through `SaveCompaction.FromSave`, which takes the plain lists from the text before `UpgradeSave` (which would otherwise pad them as unexplored). Every file load uses it (`LoadFile`, Continue, the Editor probes). Result on the turn-36 save: 86.1 to 43.5 MB; JSON 873 to 337 ms; the autosave turn (every 10 turns) 1.96 to 0.97 s on screen; loading a new-format save 1.23 to 0.56 s (an older save loads once about 0.3 s slower, reading the lists twice). Tiles are now most of a save (39.9 MB). Checks: `SaveCompactionChecks` (packing, round trip, an older save keeps every civilisation's explored map).
- **Mini-map repaint spread over frames** (`MiniRepaintStep`, `MiniPaintSteps` in `MiniMapArt.cs`): the repaint after a turn or a move (84-145 ms in one frame) now runs about 4 ms a frame into fresh buffers and swaps in when whole; a first picture, another world or another layer still paints at once. Slowest frame after End Turn on the turn-31 save: 394 and 115 ms before, 5-16 ms after.
- **Display sweep** of all 62 `-hudShot` screens at 1920 x 1080. Fixed: the city screen's "Soldiers and warships are raised by the nation." lost its second line (now two lines); building and unit lines too long for one readable line (Barracks, Harbour, gateway projects and wonder) ran past the list's edge, so such a row now grows to two lines (`FitsOneLine` in `HudTheme.cs`, row heights worked out first in `CityScreenV5.cs`; smallest size 10, was 8); the All orders panel showed two sentry buttons (the civilian-only copy in `FoundationUI.cs` is removed). Left for the painted-screens work: gold corner ornaments touching some headings (Traditions, Court "Relations", Council "Agreements", screen titles), Court portraits not filling their frame, "Domineering" badge text very small, the HUD drawn see-through behind a story event, and a unit standing on a city drawn over its name plate. Rows cut at the foot of a scrolling list are scrolling, not lost text.
- The freeze report (`freeze-report.txt`) has no entry after 27 Nov 20:05; the long "freezes" of 27 Nov were on menus before the recorder ignored a window in the background. Not hand-played.

## Owner report 28 Nov: queued units obey the unit limits (no save change)

- The limit was checked only when a unit was chosen, so units already in a city's queue (Scout, Scout, Scout) all trained one after another. Now each queued unit is checked again when it comes up (`World.NextUnitLine` in `UnitLimits.cs`, used when a unit finishes, when the line is cancelled and when Forces clears a soldier off a line); one over its limit is dropped and the player is told ("skipped a queued Scout: Limit reached ..."). Every limited unit kind is covered, for every civilisation.
- Checks: `LimitsAndTreasuryChecks` (a city's queued Scouts beyond the limit are skipped and the Worker after them still comes up; cancelling a line does the same). Unity checks pass. Not hand-played.

## Owner requests 27 Nov, late night: unit limits, redesigned Imperial Courts, no stale hint on research, camps and villages under borders, the treasurer (no save version change)

Implemented and checked by `LimitsAndTreasuryChecks` (thirty auto-managed turns stay within every limit; a limit blocks a city and lifts again; a camp with its raiders and a village under new borders disappear, the village adding a citizen; the treasurer's advice is ordered by gain and leaves the priorities as they were). In the built game: `-courtOnly` photographs the 15 redesigned courts, `-treasuryOnly` opens the treasurer. Planned, not built: the other worlds' peoples have no court painting yet and keep the portrait over the backdrop. Not hand-played.

## Owner requests 27 Nov, night: narrower roads, roads stop at towns, Settlers take the food stores, painted land for proposals (no save version change)

Implemented and checked by the engine checks (`EmpireChecks`: a Settler costs 1 citizen and the stores; the first-age pacing bound widened from 130 to 145 because of it; `ValleyTalksChecks`: a painted area, its promise and its save round trip). In the built game: `-roadOnly` photographs roads round a town at two zooms; `-valleyOnly` paints land with a real drag (7 of 7 land tiles), removes two with a second drag, presses Done and checks the promise (15 probes pass). Not hand-played.

## Owner requests 27 Nov, later: opinion rebalanced, your own proposals, raiders walk, New Game and Military pages after the owner's pictures (no save version change)

Implemented: [DIPLOMACY-REBALANCE-2026-11-27.md](DIPLOMACY-REBALANCE-2026-11-27.md) (causes of the owner's +34 / +83, the caps, three judgements, portrait issue line, measurements). Verified by `OpinionBalanceChecks` (idle, fulfilled and broken over 50 turns; rivals among themselves; save and load), `ValleyTalksChecks` section 7 (your own proposals) and `GraphicsChecks` (raider walking frames). The built game was driven at 1422 x 800: `-hudShot <folder> -setupOnly` (both New Game pages, every control pressed, 20 probes pass), `-forcesOnly` (Military screen, Units and Back pressed), `-raiderOnly` (glide, walking frames, facing), `-valleyOnly` (call wording, composer, quick pact Accept). Planned, not built: the Units tab of the Military screen keeps its older look. Not hand-played.

## Owner brief 27 Nov: early diplomacy over a place (no save version change)

Implemented: [VALLEY-TALKS-2026-11-27.md](VALLEY-TALKS-2026-11-27.md). Verified by `ValleyTalksChecks`: the five map variants (only the neighbour's timber access, plus farmland) give five different decisions from its own reckoning; a counteroffer moves its settler to another site; agreements, issues and the delivery record survive saving; turns and reloads do not repeat offers or deliveries; a broken promise is remembered with the place and payment; a withdrawn offer says why. The built game was driven with `-valleyOnly`: the call answered by a real click, the reason given, the counteroffer accepted, 12 deliveries made, the neighbour founding Kingsport 5 tiles from your town at the ford. Not hand-played.

## Owner requests 26 Nov, evening: timber and stone as work goes, contested sites, simpler religion, wild balance, faster turns, farms by age (no save version change)

Implemented and checked by the engine checks (`MaterialEconomyChecks`, including the owner's acceptance and shortage scenarios; `SiteChecks`, the woodland scenario; `WildBalanceChecks`). The built game was driven at 1280 x 800 with `-hudShot <folder> -woodOnly`, which clicks the woodland to open the site panel, clicks the timber figure to open the ledger, and plays until the camp stands; every PROBE passed. `-inputProbe` gave 25 passes and no failures. End Turn on the owner's turn-76 save went from 1.45-1.91 s to 1.24-1.57 s on screen. Farm art was redrawn in SpriteCook the same evening so it lies flat in the map's style; it was photographed in all five ages in the built game. Planned and not built (gateway trade, timber grades, masonry bridges, materials for Forces units, haggling over shipments): see [TIMBER-STONE-AND-SITES-2026-11-26.md](TIMBER-STONE-AND-SITES-2026-11-26.md). Not hand-played.

## Owner requests 25 Nov, later: mini-map zoom, New Game world page, movement on every tile (no save version change)

Implemented and tested in a running build: the mini-map's own zoom; the New Game world page after the owner's picture; movement on all 21 kinds of land and water, the two other farm crops and village camps (see "Every other tile" in [LIVING-COUNTRYSIDE-2026-11-26.md](LIVING-COUNTRYSIDE-2026-11-26.md)). Not hand-played.

## Owner report 25 Nov: All Orders panel in front (no save change)

Implemented: where the All Orders panel (or another HUD panel drawn in front) covers the pointer, the left menu and cards behind it no longer light up or take the click. Tested with injected clicks in a running build (`-inputProbe`). Not hand-played.

## Owner requests 26 Nov: real-world civilisations set aside; the living countryside, first pass (no save version change)

Implemented: the twelve real-world civilisations are no longer offered or used as rivals (saves keep them). The river valley and its ambient pass are built and tested in a running build; see [LIVING-COUNTRYSIDE-2026-11-26.md](LIVING-COUNTRYSIDE-2026-11-26.md) for what is finished, what is decoration and what is still to be judged by eye. Not hand-played.

## Owner requests 25 Nov: idle units, settler sites, gateways, rival Scouts, mini-map (no save version change)

Implemented:

- Idle units are selected and shown one after another; can be turned off in Settings.
- Suggested city sites avoid land that another of your cities, or a Settler on its way, will also use.
- The gateway discovery screen shows again. Word of an unseen gateway gives a direction and a rough distance only.
- Home rivals train and use Scouts when they can afford them.
- The mini-map is redrawn after Stellaris.

Engine and graphics checks pass in Unity; the idle prompts and the gateway screen are probed in a build. Not hand-played.

## Owner request 24 Nov: Statecraft, stage 1 (no save version change)

Implemented: the Centralised / Balanced / Expansive choice, dearer technology for large realms, the preview screen and rival choices; see [STATECRAFT-2026-11-24.md](STATECRAFT-2026-11-24.md) for rules and measurements. Planned, not built: army types and mercenaries (stage 2), autonomous cities and unions (stage 3). Not hand-played.

## Owner requests 24 Nov: bridges, bargains with barbarians, reputation, Chronicle, river farms (save version 45)

Implemented; rules, numbers and file names are in [BRIDGES-BARBARIANS-REPUTATION-2026-11-24.md](BRIDGES-BARBARIANS-REPUTATION-2026-11-24.md). The 11 Nov rule that a road on a river needs Engineering is replaced by Bridge Building. Not hand-played; balance untuned.

## Owner request 13 Nov: the research screen after the owner's mockup, "The Chronicle of Discovery" (no save change)

- **Screen** (`TechTreeScreen.cs`, replaces the old `DrawExpandedResearch` and `DrawTechnologyDetails` in `ContentUI.cs`). A full-screen page, drawn without the top bar:
  - **Header:** a framed band with the compass logo, "PARADIGM REALM", the title "The Chronicle of Discovery", the subtitle "Technology & Civilisation", and a close button.
  - **Age tabs:** gold tabs with pointed ends; the chosen age is filled gold. An age not yet reachable is greyed and says why on hover.
  - **Tree:** framed cards on a starry field, joined by elbow arrows. An arrow is solid gold from a known technology and dashed amber otherwise.
  - **Detail panel:** the chosen technology in a medallion with its age on a gold ribbon, a line of text (the keystone's own description, or the age's motto), its benefits, research progress, a main button and "View unlocks".
  - **Bottom bar:** the research queue, "+ Add technology" and the zoom.
- **Cards:**
  - Each card shows the painted icon, the name, a status pill (Researched with a green check, Researching, Available, Locked with a padlock) and two benefit lines.
  - Its foot shows a progress bar, a "Research · N turns" button, or "Requires …" / its place in the queue.
  - Finished technologies have a shorter green card. The technology being researched glows.
- **Research queue** (`ResearchQueue.cs`, `World.researchQueue`):
  - "Add technology" queues the chosen technology after any prerequisites still missing.
  - When research completes, the first queued technology that can be researched is taken up; with nothing queued, the cheapest is taken, as before.
  - The panel can remove a queued technology. Older saves load with an empty queue.
- **Unchanged:** the "View unlocks" page keeps the edict choice, requirements, "leads to" and the original design unlocks. A gold strip above the tree opens it when an age is complete and an edict is waiting.
- **Art and fonts:**
  - Reused: the owner's painted frame, panel, medallion, logo and technology icons.
  - Drawn in code: the tabs, pills, buttons, bars, padlock, check, arrowheads and star field.
  - New fonts: EB Garamond Regular, SemiBold and Italic (SIL Open Font Licence, `Resources/Fonts`, static cuts made from the Google Fonts variable files).
- **Checks:**
  - `ContentChecks.ResearchQueueChecks`.
  - `GraphicsChecks` requires the three fonts.
  - The stand-in Unity library gained the APIs the screen uses, and the screen compiles against it.
  - A preview was drawn in Python from the same coordinates. The game itself was not run in Unity, and nothing was hand-played.

## Owner request 13 Nov: painted technology icons (no save change)

- **Art:** the owner's six age sheets (`Paradigm_Realm_Technology_Icons.zip`, not in the repository) were cut into 99 icons, one for every researchable technology, each with its gold frame. They are padded to square and scaled to 128 x 128: `Resources/UI/Tech/tech-<technology id>.png`, imported like the other UI icons.
- **Matching:** each icon is matched to its technology by the name printed under it on the sheet. A contact sheet of all 99 was checked by eye.
- **Research cards:** `DrawTechnologyGlyph` draws the painted icon when one exists and falls back to the coded glyph otherwise. The card shows it at 66 x 66 in the top left (was 24 x 24), with the name and age beside it (`ContentUI.cs`).
- **Checks:** `GraphicsChecks` requires a 128 x 128 icon for every active technology. Not run in Unity; not hand-played.

## Owner brief 13 Nov: diplomacy that changes outcomes (save version 43)

Full write-up, test results, limitations and the next step: [DIPLOMACY-STRATEGY-2026-11-13.md](DIPLOMACY-STRATEGY-2026-11-13.md). It builds on the 10 Nov rebuild.

**Implemented** (source; harness checks pass; not compiled in Unity, not hand-played):
- **Memory** (`DiplomacyMemory.cs`):
  - Four new opinion marks: helped us, kept their word, abandoned us, attacked those we protect. Each fades at its own pace (`OpinionMods.FadeEvery`).
  - Gifts are capped at +20 in all, so gold cannot wash out a betrayal.
  - A long friendship adds up to +15, and a proven partner is trusted 10 points beyond its agreements.
  - The screens show when each mark fades, how to improve relations, and how the leader sees you (`MemoryLines`, `ImproveTips`, `AiExplanation`).
- **Peace with terms** (`DiplomacyPeace.cs`):
  - Terms: cities handed over (never a capital), reparations, a withdrawal pledge, and a 10/20/30-turn truce.
  - The answer is judged against `Leverage`. An undefeated enemy will not cede a city, and demands beyond what was won are refused.
  - Rivals ask for or offer terms (`AIPeaceOffer`).
- **Requests and guarantees** (`DiplomacyRequests.cs`, `DiplomacyRequestsUI.cs`):
  - Five kinds: stop a war, withdraw troops, join a war, defend a gateway, send aid.
  - Each has a term, a payment on completion and an optional threat, with a full lifecycle (pending, in force, fulfilled, broken, refused, cancelled with no blame).
  - The answer is a named reckoning, with a credible-threat rule, cooldowns and feasibility checks.
  - An ally that cannot fight sends gold instead.
  - Rivals ask (`RequestsAI`) and carry out duties with their units (`DutyErrand`).
- **Share a resource** (added later the same day): a sixth request kind; the resource is shared as a contract for the term, rivals ask for Iron or Horses they lack, and a refusal raises their need for it (`RefusedResource`).
- **Gate access**: a sixth agreement that opens only the land within 2 tiles of the partner's gateways (`GateAccessTile` in `CanEnter`).
- **Behaviour profile** on New Game (`World.aiProfile`):
  - World simulation (default).
  - Competitive, where rivals also turn on whoever is halfway to winning (`CompetitiveAmbition`).
- **Screens**:
  - Diplomacy has a Requests and guarantees panel, peace-terms rows, and "What would it take?" buttons.
  - The More page has the request inbox, a commitments and deadlines summary, memory, tips and the rival's reckoning.
- **Checks**:
  - `DiplomacyStrategyChecks`: scenarios 1-5 and 7 of the brief, the profile, rival-to-rival requests, and the version 42 upgrade.
  - A save round trip during a war with commitments in force (`Tests/Run.cs`).
  - The 300-turn rival report now counts requests and peace terms.

**Planned, not built:** troop gifting or leasing; tile-level demilitarised zones; a gate "keep closed" treaty and civilian-only passage; resource requests and blockades; trait effects on diplomacy; late-game administration (repeatable queues, specialisation presets, grouped orders, multi-unit upgrades, notification filters); a diplomatic or coalition victory. Balance is untested by hand.

## Owner requests 13 Nov: settler suggestion, hexagonal hover, resources matter (no save change)

- **Settler suggestion:** selecting one of your Settlers marks the best site within 12 tiles on the map with a pulsing green outline and a plate saying why (fresh water, coast, resources, food and shields). The next two sites get a faint outline. The unit panel repeats the suggestion with a "Go to the suggested site" button. If the Settler already stands on the best site, the plate says to found the city there [B]. Uses the settlement adviser's search (`SettlementOptions`), which runs again only when the Settler moves, the turn changes or units or cities change (`SettlerSuggestion.cs`, `World.SiteHighlights`).
- **City screen hover:** the outline under the cursor on the land around a city now has the tile's own shape, a hexagon on hex maps and a diamond otherwise (`SelectionPicture`). It was a rectangle.
- **Resources matter** (modern rules, so every new game and upgraded saves; `CityResources.cs`). Each resource is food (Wheat and the sea foods), luxury (Gold, Spices, Whales, Pearls, Oysters, Sponges) or strategic (Iron, Horses, Offshore oil).
  - **Worked:** a worked resource tile yields one more: +1 food, +1 trade or +1 shield. The city's tile choice therefore favours resource tiles.
  - **Developed:** a farm or mine on land; at sea, a Harbour or a road-linked port. Food resources give +2 population limit, luxuries +1 content place, Iron +20% shields, Horses +10%, Offshore oil +25% (at most +40%).
  - **Variety:** three kinds in use give +1 content place and +10% gold; five give +2 and +20%.
  - **No resource:** a city of size 6 or more that works no resource loses 1 content place.
  - **Empire-wide effects unchanged:** Iron and Horses for units, and the +2 content from connected Spices.
  - **Where it shows:** a Resources button on the city screen lists each resource and what developing it would add; the tile hover names the kind; the mood breakdown has a "Resources this city uses" line with advice.
  - **Settling:** the adviser and rival settlers now value each known resource by kind (food 12, luxury 10, Iron 14, Horses 11, oil 9) plus 4 for each different kind, instead of 4 a resource.
- **Checks:** `ContentChecks.CityResourceChecks`. The .NET engine harness passes, with Small/Medium/Large turn times unchanged (31/42/75 ms at turn 30). The interface files compile against the stand-ins without errors of their own. The stand-in Unity library itself is out of date: AutoShot, FaithScreen, FlagUI, GateUI, HudTheme, MiniMapArt, MotionUI and RealmGame line 350 fail there, as they did before this change. Not compiled in Unity, not hand-played; balance with the new resource bonuses is unmeasured.

## Owner request 12 Nov: archers, mounted soldiers and siege engines for every species (no save change)

- **Source:** the owner's second pack, 36 sheets each with an archer or crossbowman, a mounted unit and a siege engine: elf, dwarf, minotaur, orc, tree people, 20 insect designs and 11 demon designs. These match the 36 art keys already in the game.
- **Cutting:** each sheet is separated into its three units by connected shape, so a lance that reaches over the next unit stays with its rider, and a siege crew stays with its engine. Isolated specks are dropped. Each unit is scaled to 128 x 128 with its feet on the bottom edge, like the first pack. Looked at on a dark and a light background: all 108 are clean. The originals are not in the repository.
- **Files:** `Resources/Visuals/Species/<art>-archer`, `<art>-cavalry`, `<art>-siege` (108 new, 159 in all).
- **Use:** `SpeciesPeoples.ArtFile`: Archer wears the archer, Horseman and Knight the mounted soldier, Catapult the siege engine. Settler, Worker, Scout and Warrior are as before; Rifleman, Spearman, Medic, Caravan and Priest still wear the warrior (fantasy species) or the single picture (insects, demons). Ships keep the ordinary pictures.
- **Limits:** all units are drawn in the same space, so a siege engine or rider is drawn smaller than a foot soldier in proportion. No walking frames or guard pose.
- **Checks:** `ContentChecks.SpeciesChecks` (file chosen per unit type) and `RealmTools.Checks` (every file loads in Unity). Not hand-played.

## Owner request 12 Nov: governors removed (no save version change)

The owner found governors too unpredictable and of no value to the game.

- **Removed:** Governors.cs and GovernorsUI.cs; governor traits and policies changing yields, settling in, swap and replace, skimming, governor breakdowns, feuds, rebellion and defection, city corruption and strikes, and cities refusing the imperial priority.
- **Kept:** rulers and their breakdowns (melancholy and folly; the purge of a governor is gone), city scars, grudges, gear, blueprints, graveyards. Every city now follows the imperial priority.
- **Older saves:** World.DismissGovernors runs on load and each turn. It removes any governor and clears city corruption, strikes and brewing rebellion. The Character fields stay so old saves still read.
- **Screens:** the governor line and panel on the city screen and the governor table in Civics are gone. Civics lists what each city remembers. The city screen's tile text says "the city" where it said "the Governor"; the Focus buttons are unchanged.
- **Checks:** ContentChecks.GovernorChecks (no governors appear; a save with one loses it and the city works again; version 37 still upgrades) and the living-world checks. Harness passes. Not hand-played; rival balance without governor effects is unmeasured.
- The 7 and 8 Nov sections below describe governors as they were.

## Owner report 12 Nov: cities no longer stand on a square plot (no save change)

The supplied city and farmstead pictures each stand on a painted diamond of grass with a dark line round it. `SceneryArt.SettledFoot` now removes the line and cuts the ground of the base to an uneven rounded patch that fades into the tile; only ground reachable from the edge of the base is touched, so buildings, fences, fires and animals keep every pixel. Towns drawn with walls on the edge of the base (the walled pictures and the largest castle) keep their outline and only lose the hard rim, as before. The picture files are unchanged. Checked in the harness with a synthetic picture and by eye on the real pictures. Not hand-played.

## Owner request 12 Nov: one species to a world, 75 new civilisations, the owner's character artwork (no save version change)

Full record in `SPECIES-WORLDS-2026-11-12.md`. Built in source, checked in the engine harness and in Unity. Not hand-played.

- **Seven worlds, one species each:** Fae Wilds elves, Ashen Waste orcs, Infernal Depths demons, Plague Marshes tree people, Drowned Deep minotaurs, Hive Expanse insects, and a new seventh world, the Stonehold Deeps, for the dwarves.
- **75 new civilisations:** ten each of elves, orcs, tree people, minotaurs and dwarves; ten demon civilisations, one for each of the owner's ten demon designs; fifteen insect civilisations, so that with the five that existed each of the twenty insect designs has a people. Each has a leader, greeting, twelve cities, background, history, ability, unique unit, unique building and weakness.
- **Unit pictures:** the owner's 50 designs and the earlier humanoid demon, scaled to game size. Elves, orcs, tree people, minotaurs and dwarves have a warrior, settler, worker and scout; each demon and insect people has one picture for all its units.
- **Leader portraits:** 75 made with SpriteCook from a description of each leader.
- **New games** place each world's own species. **Older saves** are unchanged: six worlds and the peoples they were made with.
- **Limits:** see the design note. In short: abilities are unbalanced; a fantasy species' archers and cavalry look like its warrior; some histories name peoples that may be absent from a given game; names are not legally cleared.

## Owner requests 12 Nov: rivals compete beyond the gates, border escort, slower opening (no save change)

Built in source, checked in the engine harness and in Unity. Not hand-played. Details and the measurement are in `DIMENSIONS-PLAN-2026-11-11.md` under "Added 12 Nov 2026".

- **Rivals compete.** They learn of gateways (a legend of the nearest one from turn 40, and word from civilisations they are on terms with; the player learns the same two ways), send a Scout to read one, post a soldier on a read gateway so it can be opened, garrison their colonies through the gateway, and at war march through to an enemy's colonies. A war no longer stops their gateway work unless an enemy is within 5 tiles of one of their cities.
- **Border escort.** A land unit left standing on a tile that has become another civilisation's land, with no open borders, defensive pact or war between them, is put down on the nearest ground it may stand on (within 14 tiles) and its orders are cancelled. The player is told. The rule is the same for rivals on the player's land.
- **Opening a gateway takes four times as long:** 24 turns to stabilise (12 for the first of the game), 12 to negotiate. Forcing is still immediate.
- **Limits.** One long game was measured, with an idle player. Rivals still never force or close a gateway. A unit with no free ground within 14 tiles stays where it is.

## Owner brief 11 Nov: dimensions, gates and colonies (save version 42)

The full plan, the shared decisions, every rule and number, the risks and what to test first are in `DIMENSIONS-PLAN-2026-11-11.md`. In short:

- **Built and checked** (engine harness, Unity checks, build, `-dimShot` photographs): gateway conditions (cycling, dormant, damaged, sealed) apart from investigation; investigation and repair as city projects with methods by technology; a compatibility report that separates unknown from confirmed; Ember and Resonant physical rules by capability tag; compact colonies with specialisation, policy, buildings, stock and self-sufficiency; shared gate capacity in loads with three priorities and a preview; exports to a named home city; isolation, reconnection and capture; nine local discoveries per family and two synthesis discoveries; rivals investigating, opening, crossing and colonising by the same rules; colonial claims, joint investigation, lessons and supplies from local peoples; the Gates and colonies screen; migration of version 41 saves.
- **Verified scenario**, at an early and an advanced stage: discover a gateway, investigate it with a city's production, cross, found a colony, make a local discovery, export to a home city, a rival founds beside it and takes the gateway, supply stops with no unit deleted and no colony changing hands, supply resumes.
- **Not built:** constructed gateways (the condition exists in the data only); more than one gateway per world; a formal access treaty beyond open borders; colony territory and minimap marks; rivals forcing or closing gateways; units or buildings that depend on electricity, so Resonant rules affect little yet.
- **Not verified:** nothing was played by hand. Balance values are placeholders. Rivals do little beyond the gates in the one long game measured.

## Owner requests 11 Nov, evening: toast without a ghost, running rivers, the rest of the gateway design (no save version change)

Built in source, checked in the engine harness and in Unity, photographed. Not hand-played.

- **The guide's toast** remade: the whole forearm swings from the elbow and the wrist tips the cup a beat later, with a nod at the top. The space the arm leaves is painted over with cloud, so no second hand or bracer stays behind. Where the arm swings in from beyond the picture's edge its last column of pixels is continued. 24 frames; private, not in the public backup.
- **Running rivers.** A river whose outflow is known has short bright dashes along its middle and fainter ones beside them that move two pixels downstream on each of the three water frames (about 2.5 frames a second, the same clock as the sea). Tributaries run toward the junction. Rivers in parallel worlds and tiles with no known outflow stay still.
- **Gateways, the parts of the owner's design left out on 10 Nov:**
  - The first gateway to open in a game asks half of its gold, faith and influence and stabilises in 3 turns instead of 6, for whoever opens it.
  - Danger is shown as two neighbouring levels, one of which is true ("low to moderate"). Forcing shows the guardians' strength and the loss per soldier as a range; the real result is never worse than the worst shown.
  - Sun seal: instead of 80 gold, explore the ruin within 6 tiles of the gate with any unit to recover a sunstone (for that civilisation only).
  - Grove seal: a Shrine in one of your cities within 10 tiles stands in for the 40 faith.
  - Rift seal: the opener chooses a side. The living side turns the land within 2 tiles of the far gate to grassland; the burning side dries it to waste and shows 5 tiles round instead of 3.
  - Closing: a unit of yours on an open gateway (either side) can close it. It takes a full turn, the tile must still be held, and it is refused while a unit you are at war with stands beside either side. A closed gateway is sealed for everyone; the closer keeps its reading of the seal and can open it again by meeting the seal again. The unit action "Gateway" now also appears on open gateways.
  - Control: nobody can enter a tile another civilisation's units stand on without fighting, so holding the gate tile is holding the crossing. No separate access agreement was added.
- **Not built:** guardians as units on the map and a temporary breach; custodians with a stronghold to capture; a formal access treaty; rivals closing gateways or seeking sunstones on purpose. Closing a gateway re-locks `gatesLocked`, which also stops native peoples building Transcendence again; untested in long games.
- Checks: `EleventhNovemberChecks` (running rivers), `GateExpeditionChecks` (first gateway, danger range, closing, sunstone, shrine, rift sides).

## Owner report 11 Nov: roads no longer painted along rivers (no save change)

A road on a river tile used to be drawn through the middle of the tile, where the river also runs, so a road following a river lay on the water. Now (`PixelArt.RiverRoad`) the road is the cheapest path between its ends over ground that is dear near the bank and dearest on the water: it keeps to dry ground beside the river and, where its ends are on opposite banks, crosses once by the shortest way, square to the flow, and only that crossing is a bridge. Where two river tiles are joined by both river and road, the road crosses their shared edge 9 pixels to one side of the river. Source: highway location guidance (Texas DOT Hydraulic Design Manual: align a crossing normal to the stream where possible). This changes the picture only: a road may still be built on any river tile once Engineering is known, and a road tile on a river still counts as a bridge for upkeep even when the picture shows it on the bank. Checks in `EleventhNovemberChecks`; photographed with `-lookShot`. Not hand-played.

## Owner request 11 Nov: the guide's toast (no save change)

Divus Maximus raises his cup in a framed picture to the left of every guide prompt (research, pantheon, city build): it plays when the prompt opens and again every few seconds. 18 frames made on the owner's PC from the guide's picture by moving the arm and goblet; only the arm moves. The frames are private (`Resources/Tutor/Cheers`) and are not in the public backup; without them the prompt looks as before. Checked in a build with `-cheerShot`. Not hand-played.

## Owner requests 11 Nov, later: towns and gateways round rivers, original guard picture, thinner roads, bridges, dearer roads (no save change)

Built in source, checked in the engine harness and in Unity, photographed with `-lookShot`. Not hand-played.

- **City on a river tile.** The town is drawn on the tile's driest bank, smaller, with an outlying quarter on the other bank where there is room (`PixelArt.FarBank`); the river stays open between them. The name plate stays under the middle of the tile.
- **Gateway on a river tile** (older saves; new games never place one there). Drawn on the bank at 55-85% of its normal size, with no clearing laid over the water.
- **Guard picture.** Back to the original: the large raised shield and upright weapon. The smaller shield made earlier on 11 Nov is removed.
- **Roads.** About two thirds of the width of the first 11 Nov version (`RoadWidth` 1.05). Each tile's road wanders in one of four ways chosen by its place (`RoadLook`), meeting its neighbours at the middle of the shared edge.
- **Bridges.** A road cannot be built on a river tile until its builder knows Engineering (`World.BridgeTech`; the game has no separate bridge technology in the active tree). The worker's Road action says so, and a plotted road stops at the river with a message. Roads already on river tiles stay. The road on a river tile is drawn straight with a railed bridge over the middle: timber in the Dawn Age, stone to the Industrial Age, steel after.
- **Upkeep.** 1 gold a turn for every road tile (it was 1 per 2), and a bridge counts as two tiles (`RoadTilesPerGold`, `BridgeTiles`). Road plotting shows the new cost.
- **Not measured.** What the doubled upkeep does to rivals' gold, or to an existing save with many roads. Road route plotting does not yet steer round rivers before Engineering; it stops at them.
- Checks: `ContentChecks.EleventhNovemberChecks` (bridge rule, bridge and tile upkeep, four road courses, far bank, guard picture).

## Owner requests 11 Nov: river junctions, roads by age, gateways in the land, draw order, ruins, village, shield, grass (no save change)

Built in source, checked in the engine harness and in Unity, photographed with `-lookShot`. Not hand-played.

- **River junctions.** Every river tile now has one outflow and a count of the river tiles draining through it (`World.RiverDown`, `RiverFlow`). Rivers are traced from sea mouths first, then lakes; a river that runs from a lake to the sea is one river fed by the lake (it used to be traced from both ends and could break where they met). The picture (`PixelArt.RiverChannel`) draws the larger stream as a trunk in one smooth bend from inflow to outflow, with a tributary bending round to join it at an acute angle past the middle. Width follows the water carried, in four classes (1-2, 3-6, 7-14, 15 or more tiles); a spring starts as a trickle. Sources used: Horton (1945) and later work on junction angles; Leopold and Maddock (1953) on channel width growing with about the square root of discharge. Parallel worlds and river tiles with no known outflow keep the old drawing.
- **Roads by age.** `PixelArt.PaintRoad`: Dawn Age beaten earth track; Classical Age Roman paving with kerb stones; Medieval Age rutted mud with stretches of cobble; Industrial Age macadam with side ditches; Modern Age asphalt with edge lines and centre dashes; Dimensional Age pale causeway with strips of light. The age is that of the land's owner, and the player's on unclaimed land (`RoadEra`). Two arms join in one bend; further arms branch from it. Square maps use the same painter.
- **Gateways.** New games never place a gateway on a river tile, on either side (`PlaceGateways`). In an older save, a gateway on a river tile is drawn on the tile's driest spot beside the water; the tile itself is not moved. On every gateway tile the terrain's trees are left out, a soft-edged clearing in the land's colours lies under the gateway (`GateClearing`) and the land's own cover laps over the platform's corners (`GateOvergrowth`).
- **Draw order.** Resources are drawn with their own tile instead of after all tiles: trees on tiles in front cover them, and units and animals on the tile stand in front of them. A resource on a forest tile can now be partly hidden by the forest in front of it.
- **Ruins** 40% smaller (29 pixels, `RuinSize`). **Village**: new camp of hide tipis and a yurt (`Resources/Visuals/village-camp.png`, SpriteCook, 24 credits); the old `village.png` is kept and is the fallback.
- **Guard picture.** Small round shield at the side, about half the old size; no spear is added. The Spearman, whose picture already has a spear and shield, only braces.
- **Grassland.** Painted: rolling relief lit from the north-west, two layers of brush dabs, warm and cool passages, colours mixed between six paints, tufts and drifts of flowers (`GrassPaint`, `GrassHeight`). River meadows and hill turf share it.
- **Not done / limits.** Rivals' roads on unclaimed land show the player's age. Width classes are per tile, so a river widens in steps. Era roads for the classic square view use the same pictures but were not photographed.
- Checks: `ContentChecks.EleventhNovemberChecks`.

## Owner design 10 Nov: opening a gateway as an expedition (save version 41)

Full rules and numbers: [GATE-EXPEDITION-2026-11-10.md](GATE-EXPEDITION-2026-11-10.md).

- **Investigate:** a Scout, Medic or Priest that ends 2 turns on a sealed gateway reads its seal (`GateExpeditionTurn`, `GateStudy`, `Investigator`). That shows where it leads, the danger beyond (`GateDanger`) and what the seal asks for.
- **Requirement:** a main requirement from the far side's design and an activation cost from the home side's (`GateNeed`, `GateLacks`): gold, faith, influence, a technology, a number of technologies or a source of Iron.
- **Approach** (`BeginApproach`, `ApproachReason`, `GateOutlook`): Stabilise (requirement + 30 gold, 6 turns, no danger), Force open (at once; guardians strike the soldiers on the tile, the loss worked out and shown beforehand: `GuardianPower`, `ForceLoss`, `ForceDeaths`), Negotiate access (a civilisation with opinion 10 or more pays half the gold and gains open borders; 3 turns; `GatePartners`).
- **Opening:** the gateway opens for everyone and the opener sees 3 tiles around the far side (`FinishApproach`).
- **Screen:** a Gateway action for any unit on a sealed gateway opens the panel (`GateUI.cs`, `DrawGatePanel`); it also opens by itself when a seal has been read.
- **Kept:** key technology, the Gatekeeper's Key wonder and the priest's rite still open gateways. A rival that reads a seal and can pay stabilises it; rivals do not send investigators on purpose.
- **Not built from the proposal:** guardians as map units, item quests, the Rift choice, contesting or closing a gateway, access agreements for allies.
- **Checks:** `ContentChecks.GateExpeditionChecks`; engine harness and Unity `RealmTools.Checks` pass; a build ran `-mapShot` (panel shots 8, 8a-8c in `Documentation/Unity-Screenshots-2026-11-10-Map`) and `-autoShot`. Not hand-played; costs are first guesses.

## Owner requests 10 Nov, night: level shores, looser river mouths, patchwork farms, smaller gates, one ruin removed (no save change)

- **Shores:** only the rocky coastline (terrain 18) rises from the sea as a cliff. Every other shore meets the water at its own level, with no dark rock rim or face: sand on dry and sandy coasts, shingle or mud elsewhere, ice at the poles, a low rim of loose rock under mountains and volcanoes (`PixelArt.GroundPixel`).
- **River mouths:** the funnel now flares like a trumpet with uneven banks, and the single sand bar is replaced by a loose arc of small shoals (`PixelArt.RiverMouth`).
- **Building beside a river** (replaces the cut-out field picture of the evening change):
  - A farm on a river tile is a patchwork of small plots on both banks, each with its own crop and furrow direction, parted by hedges, stopping at the bank, with a small barn on the driest ground (`PixelArt.FarmQuilt`, `IsoRenderer.RiverQuilt`).
  - Farmsteads, mines, forts, villages, ruins and resource markers on a river tile stand on the driest part of the tile and are drawn smaller where room is tight (`PixelArt.DrySpot`). A large fort on a tile the river crosses through the middle can still touch the bank.
- **Gateways:** drawn 30% smaller, in the middle of the tile on a soft patch of shade (`GateScale` 0.7).
- **Ruins:** the eastern temple (`ruin-4`) is no longer used; the file is kept (`RuinStyle`).
- **Checks:** `ContentChecks.TenthNovemberChecks` also covers fields never on water, dry spots on dry ground and cliffs only on the rocky coastline. Engine harness and Unity `RealmTools.Checks` pass; a build ran `-mapShot` and `-autoShot`. Not hand-played.

## Owner requests 10 Nov, evening: river mouths, farms by rivers, hills, gates, resources, city note, volcanoes (no save change)

- **River mouths** (`PixelArt.RiverMouth`, `IsoRenderer.RiverMaskOf`): a river used to stop at the tile edge behind an unbroken shore. Drawn now after how real mouths form (mouth-bar and river-jet studies; sources in the code comment): the channel widens into a funnel and cuts through the shore, low sand and mud flats replace the rock rim beside it, a crescent sand bar lies a little way out, and a fan of silty water spreads and thins into the sea or lake. The mouth is set where the land really ends along the river's line, and the river tile and the water tile both paint it, so there is no seam. Both map layouts.
- **Farms on river tiles** (`FieldAroundRiver`, `PixelArt.RiverShape`): the field picture is cut away over the water and a little either side, so the furrows stop at the banks. Mines and forts on a river tile are drawn smaller and to the drier side (`DrySide`); on a tile the river crosses diagonally a fort still overlaps part of it.
- **Hills** (`SceneryArt.RoundFoot`): the supplied pictures stood on a diamond of ground, which gave every hill four straight edges. The base is now cut to a rounded, lobed footprint that fades out gradually (the concave footslope of the standard hillslope model), the drawn outline of the old diamond is removed, and each hill varies a little in size and position so a range does not line up in rows. The third hill picture (`hills-2`), on a steeper base with a grey rim, is no longer used; the file is kept.
- **Gateways**: the owner's map-aligned pack replaces all nine sealed and nine open pictures (`Sprites/gate-sealed-N`, `gate-open-N`, 256 x 256, ground line 16 pixels up) and the nine scene paintings; `.meta` files kept. `DrawGateArt` draws them one tile wide with the platform's front corner just above the tile's lower tip. Gate rules, designs per world and saves are unchanged.
- **Resources not in view**: a resource on land that is remembered but not watched now is drawn shadowed and part-clear (`ResourceRemembered`), like the land under it.
- **City hover note**: the note under a city plate is now as tall as its text, so nothing is cut off (`DrawCityPlate`).
- **Volcanoes burn** (`World.VolcanoBurn`, `VolcanoDamage` 2): a land unit loses 2 health stepping onto a volcano and 2 more each turn it ends there, does not heal on it, and never loses its last point (as on polar ice). Routes count a volcano as 6 extra movement (`VolcanoDetour`), so ordered units go round unless that is far longer. The tile card says so. Applies to rivals too.
- **Checks:** `ContentChecks.TenthNovemberChecks` (volcano damage, hill bases, mouths on both tiles and both layouts). Engine harness, Unity `RealmTools.Checks` and `GraphicsChecks` pass. A build ran `-mapShot` (new; `Documentation/Unity-Screenshots-2026-11-10-Map`) and `-autoShot` with no exceptions. Not hand-played.

## Owner request 10 Nov: diplomacy rebuilt after Stellaris (save version 40)

Full design and numbers: [DIPLOMACY-STELLARIS-2026-11-10.md](DIPLOMACY-STELLARIS-2026-11-10.md). The earlier treaty system is replaced in every game, old rules included.

- **Opinion:** named reasons that add up (`OpinionLines`); deeds leave marks that fade (`OpinionMods`, `AddOpinion`).
- **Trust:** 0-100, grows while agreements stand up to the strongest one's ceiling (`Trust`, `TrustCap`); 2 trust is 1 opinion.
- **Attitude:** one word per leader from opinion, relative strength and fear (`Attitude`, `Attitudes`, `PowerLevel`).
- **Agreements:** five standing pacts with no end date (`Pacts`: open borders, non-aggression, commercial, research, defensive). Each needs 10 turns before it can be ended, and ending one that keeps the peace gives 10 turns' notice (`EndTreaty`, `PactEndReason`). Every answer comes with its reasons (`AcceptanceLines`).
- **Envoys:** 1 to 3 by age, free; +1 opinion a turn up to +30, fear fades twice as fast, trust can reach 20 (`SetEnvoy`, `EnvoyLimit`).
- **Rivals and claims:** naming a rival stops trade and gives 1 influence a turn (`DeclareRival`); claiming a city costs influence (`MakeClaim`, `ClaimCost`). Either is a just cause for war after 3 turns (`CasusBelli`).
- **War:** allowed without a cause, but then everyone who knows the attacker fears and dislikes it. Taking a claimed city alarms the world far less than an unclaimed one (`DiplomacyOnCapture`, `Threat`).
- **War exhaustion:** kept for each side of each war (`Exhaustion`, `WarLosses`); it replaces war weariness for city content and decides peace. Peace leaves each side with what it holds, then a 10-turn truce.
- **Rivals:** walk to war in the open (end agreements, name the rival, claim, then declare), propose agreements they themselves want, and place envoys (`DiplomacyAI`, `EnvoyAI`).
- **Removed:** friendship and alliance by the turn, border promises, joint wars, embassies, denouncing, embargoes, envoys and incitement bought with influence, coalitions. Leader flavours, postures and need-weighted trade stay (`DiplomacyDepth.cs`).
- **Screen:** attitude badge, strength, trust and fear, the five agreements each with "would sign" or "would refuse" and a hover list of reasons, envoy, rival, claims, gift and trade deal on one page; a war page with both exhaustion bars; More holds the inbox and the record.
- **Older saves:** `UpgradeDiplomacy40` carries running treaties, trust, grievances, embargoes and war weariness across.
- **Checks:** `DiplomacyChecks` rewritten for the new rules; `ContentChecks`, `EmpireChecks` and `FoundationChecks` updated. The .NET engine harness and Unity's `RealmTools.Checks` pass. A build ran `-dipShot` with no exceptions (`Documentation/Unity-Screenshots-2026-11-10-Diplomacy`).
- **Measured in the .NET harness** (Small hex, 6 civilisations, 300 turns, 3 seeds): 6, 6 and 16 wars, none without a cause, first war at turns 58-89, 1 to 6 cities taken. `dotnet EngineChecks.dll diplomacy 300` repeats it.
- **Not verified:** not hand-played; numbers untuned. `Tests/DiplomacyUIChecks.cs` was updated to the new screen but that stand-in harness no longer compiles (its Unity stand-ins lack calls used by newer screens, as before this change).

## Owner request 10 Nov: walking frames from the movement pack (no save change; `MotionUI.cs`)

- The owner's movement pack supplies six 256 x 256 walking frames for each of the 16 unit types, in `Resources/Visuals/Movement/unit-NN-move-00..05` (96 files). Its idle pictures, sprite sheets, GIFs and SpriteRenderer scripts are not imported: the map is drawn with IMGUI, so the frames go through the existing unit drawing instead.
- While a unit glides between tiles, `DrawGlides` draws a walking frame in place of its standing picture (`WalkFrame`, `DrawUnitArt(..., pose)`). Standing, fortified and stacked units keep their usual pictures.
- Each frame gets the same processing as the standing art (`PixelArt.UnitSprite` at 128 x 128: rim light, outline, feet on row 62). A unit type's frames are made the first time one of its units moves, which takes about 40 ms in the build. A type with a missing frame keeps sliding its standing picture.
- Frames follow distance, at 4 frames per tile. Glides are now 4 tiles a second instead of 6, and at most twice that on long walks, so the legs can be seen moving.
- The art is the pack's generated prototype, with one facing direction. Poses and equipment drift between frames and from the standing pictures, so a unit can change slightly as it starts or stops.
- Checks: `GraphicsChecks` loads all 96 frames (210 assets pass), and `-walkProbe <folder>` makes every type's frames, walks one unit of each type and saves screenshots (all probes pass; `Documentation/Unity-Screenshots-2026-11-10-Walking`). Not hand-played.

## Owner request 9 Nov: animated movement (no save change; `MotionUI.cs`)

- On the diagonal and staggered map, units glide from tile to tile along the steps they really took, with a small hop for each step. The steps come from `World.moveLog`, which is filled by `Move` and not saved.
- Animals glide to their new tile.
- Only what you can see is animated. Long walks play faster (6 steps a second, quicker beyond three steps), and a glide across the wrap seam jumps instead.
- The rules are unchanged: a unit is already on its new tile and is only drawn on the way there.
- The classic square view is not animated.
- Not hand-played.

## Owner requests 9 Nov: sieges, stacks and faith buildings (no save change; `Siege.cs`)

- **Faith buildings:** Shrine, Temple, Monastery and Cathedral are paid from the civilisation's faith total, not the city's own store.
- **Sieges:** a defender in its own city counts three times its strength (3:1). An attacker on a hill faces 2:1, unless the city is also on a hill, when it stays 3:1 (`CityRatio`). This is applied in `Exchange`, so the preview, the rivals' judgement and the battle all agree.
- **Stacks attack together:**
  - A stack fights at its soldiers' combined strength, up to 6, and the damage it takes is shared evenly (`AttackGroup`, `GroupAttack`, `ShareDamage`).
  - Every member spends its move.
  - Your stacks are the units you joined. Rivals' soldiers on one tile attack together, because rivals do not form stacks yet.
  - Ranged units fire alone.
- **Attacking alone (Skirmish):** the unit keeps half its remaining movement after the attack, so it can pull back or press on, and the rest of its stack can still act. A flat +1 attack was tried first, but it upset designed matchups such as Spearman against Horseman.
- **Preview:** the battle preview names the stack, the shared damage and the city's multiplier (`SiegeNote`).
- **Checks:** `ContentChecks.SiegeChecks`. Not hand-played: the 3:1 rule makes walled cities very hard to take, so balance needs playing.

## Owner requests 9 Nov: flag designer and auto develop (save version 39)

- **Flag designer** is now a "Flag and identity" sub-tab of the Empire screen; the separate Identity entry is gone from the left menu.
  - Flags are drawn at 96 x 64.
  - 25 layouts, shown as thumbnails in your own colours (11 new: Pale, Bend, Hoist triangle, Pall, Lozenge, Disc, Sun rays, Chequy, Four stripes, Per saltire, Bordered cross).
  - A third field colour, and a palette of 32 colours.
  - Emblems: 15 simple shapes or 32 painted heraldic charges, tinted in the emblem colour (SpriteCook, `Sprites/charge-01..32`):
    - creatures: lion, eagle, dragon, horse, wolf, bear, stag, bull, serpent, owl, phoenix, fish
    - things: ship, castle, crossed swords, axe, bow, hammer, book, key, scroll, skull, hand, eye
    - plants and nature: rose, lotus, oak, wheat, grapes, lightning, flame, comet
  - Emblem size (small, medium, large), position (centre, hoist, canton, fly) and outline.
  - Banner and plate previews, Random and Undo.
  - Save version 39 adds `flagC`, `flagSize`, `flagPos`, `flagCharge` and `flagOutline`. Older flags keep their look: the third field takes the first colour.
- **Auto develop:** your workers now take any remaining job in your territory, roads included, before going idle. Before, they stopped building roads that would not pay for themselves.
- Not hand-played.

## Owner requests 9 Nov, later (no save change)

- **Sharper minimap** (`MiniMapArt.cs`): 3-8 pixels per tile, with mottled terrain, shallows along coasts, the owner's tint and border edge, river threads, framed city dots and gold gateway marks. It is drawn smoothly with mipmaps, and the panel is wider (234 px).
- **Farmsteads around growing cities** are drawn at half size (32 px), so their houses match the city's own buildings.
- **Road upkeep:**
  - It existed (1 gold per 3 road tiles inside your borders) but was easy to miss. It is now 1 gold per 2 road tiles (`RoadTilesPerGold`).
  - The top bar's gold tooltip lists income, units, buildings and roads, with the number of road tiles. The road planner already showed the added upkeep.
- **Checked:** Unity compiles and its engine checks pass. The .NET runner was blocked by Windows Smart App Control this time. **Not hand-played.**

## Owner requests 9 Nov (no save version change; new games get a sixth world)

**How this was checked:**
- .NET engine checks pass, including new `ContentChecks.NinthNovemberChecks`:
  - Home rivers have no loops.
  - New games have the Hive Expanse and its insect peoples.
  - A Granary waits without gold and completes with it.
  - An animal does not attack a unit inside borders.
  - Sloths outnumber mammoths and rhinoceroses.
- Older checks were updated for six worlds: 84 civilisations, 12 native peoples by default, 55 in a full game, and one gateway per world.
- The art processing was compared side by side, before and after, on the supplied pictures.
- Unity checks, build and screenshots are reported in the session.
- **Not hand-played.**

**What changed:**
- **No straight edges in nature:**
  - Open scenery (groves, savanna, bog) is cut out of its ground. Forests, jungle, rocks, mountains, cities and farmsteads keep their ground, faded at the edge with an irregular border (`SceneryArt`).
  - Thin leftover rim lines are removed, and dry steppe shows no picture.
  - Grove trees are drawn as a cluster of three.
  - The apples are really gone now: dark reds and highlights are caught too.
- **Rivers on the home world** join only along their flow, forming branching trees with no mesh or loops (`RiverLinks`). Parallel worlds keep the old look.
- **New art (SpriteCook):**
  - Ruins in five architectural styles, chosen by land: classical columns, Egyptian sandstone, a Mesoamerican pyramid, a stone circle and an eastern temple (`Sprites/ruin-0..4`, `RuinStyle`).
  - Farm fields at the map's angle (`field-0..2`), and a mine and a fort (`improve-mine`, `improve-fort`).
  - Fifteen resource miniatures placed on the tile with no badge (`res-01..15`).
- **Fitting tiles:** cities are drawn 54 px with their lower tip on their tile's, so they no longer spill onto the next tile. Farmsteads and ports are drawn at 82%, and gateways at tile width.
- **Rules:**
  - Workers on a city tile may auto develop.
  - Clear woodland appears only where there are trees.
  - Mammoths and woolly rhinoceroses are each one in six grazers.
  - Buildings cost gold: a quarter of their shield cost, paid on completion. Without it the finished work waits (`BuildingGold`).
  - Wonders were already unique in the world: the first civilisation to finish one gets it, and the others get half their production back as gold.
  - Animals already could not attack inside any civilisation's borders; a check now covers it.
- **The Hive Expanse:** a sixth world in new games (`RealmsHere`; older saves keep five). It has tall grass, savanna, jungle and mounds, a key technology (Chemistry), its own gateway, and five insect peoples with full lore and painted leaders (`SealedPeoplesHiveExpanse.cs`, catalogue 79-83, `leader-79..83`):
  - the Formic Concord (ants)
  - the Apiary of the Golden Comb (bees)
  - the Scarab Wardens (beetles)
  - the Thorn Mantids (mantises)
  - the Lantern Moths (moths)
- **Diplomacy streamlined** (after Crusader Kings III, Bannerlord, Civilization VI and Galactic Civilizations IV):
  - Treaties on one line, and the three reasons that weigh most in the leader's mood.
  - One-click proposals that show whether the leader would accept, plus a gift.
  - The full offer editor folded under "Custom deal", and every other action under More.

## Owner choice 8 Nov: governors with a purpose (REMOVED 12 Nov; was save version 38)

The owner picked ideas 1, 2 and 4 from research on other games: Old World, Civilization VI and Imperator: Rome.

**How this was checked:**
- `ContentChecks.GovernorChecks` pass:
  - A new governor has no effect while settling in.
  - Traits change yields once the governor is settled.
  - A disloyal governor refuses a new policy.
  - Tax hard gives +25% gold and one citizen fewer content, and the mood reasons still add up.
  - A corrupt governor skims half of each gain.
  - Fortify gives defenders in the city +1.
  - Swapped governors move cities and settle in again.
  - Replacing a governor costs 25 gold.
  - Version 37 saves upgrade with governors settled.
- **Not hand-played; the balance of the percentages is untested.**

**What changed:**
- **Traits change yields:** each of the ten traits raises or lowers food, shields, science or gold by 5-15% (`GovernorCatalog.TraitPercent`; for example Ambitious +15% shields and -5% gold, Stoic +10% food).
- **Settling in:** a new governor, or one moved to another city, has no effect for 5 turns (3 if Loyal). Governors already in office in older saves count as settled.
- **Policy:** each governor runs one of six policies:
  - Steady: no change.
  - Tax hard: +25% gold, -1 content.
  - Pacify: +1 content, -15% shields.
  - Grow: +15% food, -10% gold.
  - Fortify: defenders +1 and +10% shields, -10% science.
  - Assimilate: an occupation ends twice as fast with +1 content while occupied, -10% science.
- **Loyalty and corruption now bite:** a governor below 35 loyalty will not change policy, and one at 30% corruption or more keeps that share of every gain. A governor in a breakdown gives half.
- **Who chooses:** rival cities and auto-managed cities choose their policy by need (`ChoosePolicy`).
- **City screen:** click the governor line to open the governor panel. It shows traits and their effects, settling-in turns, the effect now and the policy buttons. You can swap with another city's governor (both settle in again) or replace the governor for 25 gold (your other governors lose 2 loyalty).

## Owner requests 8 Nov, evening (no save version change; `Unit.recover` and `City.autoManage` load as off from older saves)

**How this was checked:**
- .NET engine checks pass, including new `ContentChecks.EveningRequestChecks`:
  - Mood reasons add up exactly to a city's content places.
  - Growth messages name the Aqueduct only once its technology is known.
  - A worker inside borders does not run from animals, and a worker in its own city is recognised.
  - A unit on a route keeps its order after an animal attack, and an attacked explorer keeps exploring and sets out to recover.
  - Two explorers starting on one tile claim different frontiers (9 tiles apart in the test game).
  - Auto-manage trains only units it can afford.
  - Mysticism alone opens only the Mesopotamian and Egyptian faiths.
  - Ground stripping keeps the object and turns fruit into leaves.
- The ground stripping was also run on every supplied scenery and city picture and compared side by side before and after (`SceneryArt`).
- The old Strategy check "growth blocker names remedy" now checks both cases: before the technology, and after it.
- Unity checks and the build are reported in the session.
- **Not hand-played.**

**What changed:**
- **Seamless map:** supplied tree, forest, jungle, city, hamlet and terrain pictures lose their painted ground diamond when loaded (`SceneryArt.StripGround`). Mountains, hills, volcanoes and glaciers keep their ground and only lose the hard rim (`FeatherRim`). The files are unchanged.
- **Groves:** grassland grove trees are drawn at 55% so they match the forest trees. The apples on one grove picture become leaves, so they no longer look like a food resource.
- **Wild animals** have painted sprites (SpriteCook, `Sprites/animal-0..6` in `AnimalCatalog` order). The drawn ones are the fallback.
- **Animal health:** a health bar shows over an animal while it is hurt or one of your units is within two tiles. A hunter's bar has a red edge.
- **Explorers spread out:** each explorer claims the frontier tile it heads for. Targets are scored by unknown land uncovered, distance, and nearness to another explorer's claim or position (`ExploreTarget`, `ExploreClaim`).
- **Attacked explorers:** an explorer attacked by an animal keeps exploring. It moves away until no hunter is within 4 tiles, rests until healed, then explores on (`Unit.recover`, `Recover`).
- **Routes survive attacks:** a unit on a route keeps going after an animal attack, unless the player orders otherwise; the warning says so.
- **Workers:**
  - They ignore animals anywhere inside any civilisation's borders (`SafeFromBeasts`).
  - On a city tile their jobs, Skip, auto develop, road and grouping are greyed out. Cancel, Fortify/heal, Sentry, Move and Disband stay. Sentry is now offered to every civilian.
- **Move order and panning:** while the right button holds a destination, holding the middle button as well pans the map.
- **Cities:**
  - A "Why?" button beside Content/Unhappy opens every reason with its effect, and what can be done now (`MoodReasons`, `MoodRemedies`).
  - Arrows step to the previous or next city. Back to map returns to the city first opened.
  - An Auto-manage switch replaces manual focus (`CityCare.cs`). The city sets its own focus, keeps order with entertainers, and chooses buildings whose upkeep it can pay. It trains a Worker, a Settler or one defender only when gold per turn, its own food and the empire's rations stay at zero or above (`UnitAffordable`).
  - A city at its population limit names the Aqueduct or Sewer only once that technology is known; before that it explains why it cannot grow.
- **Units screen:** the Military entry is now "Units". It lists idle units (waiting for orders) first, then active ones, with place, health, moves and activity.
- **Religion:**
  - Faiths unlock in historical order: at Mysticism only Mesopotamia and Egypt; then Canaan (Currency), Hinduism and Judaism (Code of Laws), Zoroastrianism and Celtic druidism (Mathematics), Greek and Roman gods (Sailing), the Axial Age teachings (Philosophy), Christianity, Mithraism and Manichaeism (Engineering), Norse, Tengri and Shinto (Feudalism), Islam (Education), Aztec and Inca (Banking), Sikhism (Printing Press) and the Baha'i Faith (Industry).
  - The founding list shows only faiths your people know of, and names the next one.
  - The Religion screen has four tabs: Overview, Faith Tree, Beliefs and More. The Overview shows one plain next step (`FaithNextStep`), the faith tree's progress and three actions. Institutions, policy, missions, diplomacy and history are folded sections under More.
- **Not built:** governor rework (research done; waiting on the owner's answers).

## Owner reports 8 Nov: menu seam and Empire priorities (no save change)

**How this was checked:**
- Unity `RealmTools.Checks` pass, including new checks: shares round to the nearest point, most science steps change science, and a city not training a soldier keeps its military share.
- A .NET test game was run at several priority settings.
- Screenshots were taken at 1280 x 800 and 1920 x 1080.
- **Not hand-played.**

**What changed:**
- **Seam line on the left menu:** each bar is now one picture rather than three stretched pieces, so no seam runs down the menu.
- **Priorities have an effect:**
  - Science and Military shares of each city's Trade are rounded to the nearest point, not down. A city with 4 Trade at 20% science now makes 1 science (it made 0).
  - A city not training a combat unit keeps its military share as gold, instead of losing it.

## Owner request 8 Nov: interface in the style of the mockup (no save change)

**How this was checked:**
- Unity `RealmTools.Checks` and `GraphicsChecks` pass.
- A Windows build ran `-autoShot`; screenshots are in `Documentation/Unity-Screenshots-2026-11-08-MockupUI`.
- **Not hand-played.**

**New art** (SpriteCook, with the owner's Religion mockup as the style reference; files in `Resources/UI`):
- 46 painted icons that replace every drawn interface icon (resources, menu, unit orders, moods, zoom, help and menu buttons).
- The compass-rose logo.
- A gold-cornered navy frame used by every panel in the game.
- A gold-trimmed menu bar and a round gold medallion.

**Layout:**
- **Left menu:** wider, each entry a gold-trimmed bar with its painted icon and name. The research card moved right to make room.
- **Top bar:** the logo on a framed plate; each resource shows a larger icon, the amount and the change per turn (green rising, red falling). Hovering a resource names it.
- **Bottom bar:** nine round medallions open Empire, Research, Civics, Chronicle, Victory, Diplomacy, Military, Realms and Religion. The hovered-tile card moved up above them.

**Not the same as the mockup:** the mockup is itself a painting, so this is the same style rather than a copy. Detail screens keep their own layouts inside the new frame, and the left menu shows only on the map, not over other screens. The mockup's Economy, Policies, Culture and World Events entries have no screens of their own yet.

## Owner requests 8 Nov, latest: sealed peoples' portraits, hills, volcanoes and gateway designs (save version 37)

**How this was checked:**
- Unity `RealmTools.Checks` (new gateway checks: sealed at start, two different designs per pair, opening one pair opens both ends and no other) and `GraphicsChecks` pass.
- A Windows build ran `-autoShot` with no exceptions.
- Screenshots in `Documentation/Unity-Screenshots-2026-11-08-Gates` show hills, Infernal Depths volcanoes, a sealed and an opened gateway on the map, the sealed scene and the opened scene.
- **Not hand-played.**

**Portraits:** all 40 sealed peoples of the five worlds now have painted portraits matching the others (`leader-39..78`).

**Terrain:**
- Hills are rounded grassy hills, not flat mounds.
- Volcanic terrain uses the mountains' cluster of peaks in dark volcanic rock, with a glowing crater and smoke.

**Gateways:**
- **Nine designs** from the owner's pictures: frost, grove, obsidian, void, sun, arcane, sky scaffold, steam works and rift.
- **Which design goes where:** a gateway in a parallel world wears its world's design (Fae Wilds grove, Ashen Waste sun, Infernal Depths obsidian, Plague Marshes rift, Drowned Deep frost). A home-world gateway wears one of the four home designs.
- **Sealed until opened:** every gateway starts sealed (a carved, rune-locked door in the same design) and shows its open portal once that gateway is opened. Gateways now open in pairs, one pair at a time, rather than all at once.
- **The gateway scene** shows the sealed picture, or once open the owner's painting with its own text.

**How gateways open** (owner: "by both"):
- **Knowledge:** the first home civilisation to learn a world's key technology breaks the seals of every gateway to that world. The keys are Fae Wilds Philosophy, Drowned Deep Printing Press, Plague Marshes Medicine, Ashen Waste Industry and Infernal Depths Nuclear Fission.
- **A wonder:** the Gatekeeper's Key (Mysticism) can only be built in a city within 10 tiles of a sealed gateway. It opens the nearest one.
- **A quest:** a Priest standing on a sealed gateway can perform the rite of unsealing for 100 faith; the priest is spent.
- Once every pair is open, the gateways count as unlocked.

**Measured:** headless game on a Small map, 400 turns. The first gateway opened around turns 200-250, the second by turn 300, the third by 350 and the fourth by 400.

**Not hand-played.**

## Owner requests 8 Nov, later: religion screen in the mockup's style, and new SpriteCook art (no save change)

**How this was checked:**
- Unity `RealmTools.Checks` and `GraphicsChecks` pass.
- A Windows build ran `-autoShot` with no exceptions. Screenshots of the Religion screen, the event panel, the native leaders' diplomacy and New Game are in `Documentation/Unity-Screenshots-2026-11-08-ReligionStyle`.
- **Not hand-played.**

**What changed:**
- **Religion screen:** now drawn in the style of the owner's mockup (`FaithScreen.cs`):
  - Header: sun emblem, faith name and motto, followers, faith and authority.
  - Gold tabs.
  - Overview: holy-city painting, doctrine medallions, a faith map of the explored world, one city's demographics with religious satisfaction, key institutions, and faith actions (the new Fund Pilgrimage: 40 faith, +1 gold in the holy city up to 3, +3 authority).
  - Right column: religious summary, recent events with turns ago, and the faiths of the world.
- **New art** (SpriteCook, matching the existing painterly pixel-art portraits):
  - Jade Dynasty and Serpent League leaders, so both civilisations are now playable.
  - The ten native leaders, replacing their code-drawn faces.
  - Modern-age portraits for eleven real-world leaders, and ancient and modern portraits for Mei and Itzel. Menelik II's was refused twice by the service's content filter, so he keeps his single portrait.
  - Five holy-city paintings, one per core belief.
  - Four religious event paintings.
  - A Priest unit sprite.

## Owner design 8 Nov: Faith, Belief and Religious Power (save version 36)

**How this was checked:**
- Unity `RealmTools.Checks` (including `ContentChecks.FaithDesignChecks`) and `GraphicsChecks` pass.
- A Windows build ran `-autoShot`, including all six Religion tabs and a decision panel, with no exceptions.
- **Not hand-played.**

**Measured** (.NET harness, Small map, Standard speed, 300 turns):
- Rivals founded three faiths, at turns 196, 230 and 287.
- Prophets appeared and state churches were chosen.
- Institutions reached level 6.
- No schism happened in that run.
- Technology pacing was unchanged.

**What changed:** see `Design/RELIGION-DESIGN-2026-11-08.md` for the full mapping from the owner's design. In short:
- **Origins and beliefs:** origins from events; beliefs chosen at founding (core, social, economic, afterlife).
- **Authority and institutions:** Religious Authority and eight institution levels; church and state; religious policy.
- **Faith in cities:** each city has faith shares; conversion is gradual with resistance.
- **Holy places:** holy cities and sacred sites.
- **Diplomacy:** religious opinion and five religious actions.
- **Evolution:** reformation, the reform movement and schisms into named branches.
- **Events and victory:** four religious events; religious victory.
- **Screen:** a six-tab Religion screen.

## Owner requests 8 Nov: Colossal maps, legions, hills, shared shields, workers, faith buildings and deeper diplomacy (save version 35)

**How this was checked:** Unity `RealmTools.Checks` (including `ContentChecks.EighthNovemberChecks`) and `GraphicsChecks` pass, and a Windows build ran `-autoShot` with no exceptions. **Not hand-played.** Balance is unproven.

**Measured:**
- .NET harness, Small map, Standard speed:
  - By turn 300 rivals know about 22 of 99 technologies.
  - They reach the Classical Age by turn 100 and the Medieval Age by turn 200.
- Colossal turn time: real build, `-frameProbe` Colossal globe with 16 civilisations and 50 sealed peoples (579,000 tiles): turns average 1.2 s at turn 20 and 2.3 s at turn 60 (worst 3.5 s); the map still draws in 6-16 ms a frame; a save takes about 4 s (autosave runs on a worker thread).

**What changed:**
- **Colossal maps:** a seventh map size, about 1.6 to 1.75 times Massive.
- **Legionary and Legion:** they replace the Warrior and the Spearman only once Aurelia or Rome reaches the Classical Age. Before then those civilisations train the ordinary unit.
- **Hills:** they already gave +2 defence (mountains +3, forest and river +1). The tile card, the map tooltip and the attack preview now show it.
- **Production:** a city's shields are one pool.
  - With a unit and a building both under way, each gets half (the unit the odd shield).
  - Either one alone gets all of it.
  - A building is finished only when the shields put into it reach its cost.
  - The city screen counts turns from each line's share.
  - Before this change each line received the city's full output.
- **New cities:** they start with nothing in training or construction. The founder chooses.
- **Fleeing workers:**
  - A worker never flees animals while on its own civilisation's land (animals do not cross borders).
  - Outside its land it runs for the nearest tile of its own land, or of a civilisation it has open borders, friendship or an alliance with, rather than for the nearest city.
  - Enemy soldiers (a civilisation at war with it, seen within 3 tiles) make it run to its nearest city, even on its own land.
  - A soldier on its tile, or being in a city, keeps it at work.
- **Faith:**
  - Faith is in the top bar.
  - Every city keeps its own faith store, filled by its faith each turn (the national pool fills as before), and makes at least 1 faith.
  - Religious buildings are bought with the city's own faith:

    | Building | Faith (Standard) | Effect | Needs |
    |---|---|---|---|
    | Shrine | 25 | +1 faith | — |
    | Temple | 60 | +2 faith, +2 content | Mysticism and a Shrine |
    | Monastery | 100 | +2 faith, +2 science | Philosophy and a Temple |
    | Cathedral | 160 | +3 faith, +3 content | Education and a Temple |

  - They appear under the Buildings tab.
  - Temples can no longer be built with production; a Temple waiting in a queue is removed when an old save loads.
  - Rivals buy them too.
- **Diplomacy** (see `Design/DIPLOMACY-RESEARCH-2026-11-08.md` for sources):
  - Opinion as named reasons with a panel on the diplomacy screen.
  - Influence spent on envoys and incitement.
  - Alarm at expansion, and coalitions that defend their members.
  - Ruler traits in opinion.
  - Deals valued by need.
  - Four rival postures.
  - Leader flavours.

**Not built:** hidden agendas, sanctions, event-driven diplomacy, and the Loyalty flavour's effect.

## Owner requests 7 Nov, latest: tree size, game speed, opening gold, animals and population (no save change)

Checked by Unity `RealmTools.Checks` (`ContentChecks.PacingAndPopulationChecks`) and `GraphicsChecks`, a Windows build, `-inputProbe` and `-autoShot`, and a 400-turn game in the .NET harness. Not hand-played.

- Technology tree: 99 researchable technologies, 10 in the Dawn Age, 14 Classical, 15 Medieval, 20 Industrial, 25 Modern and 15 Dimensional. Each age keeps its 6 keystones (4 still complete an age) and adds minor technologies spread over the keystones, each with its prerequisite. The other 81 minors stay retired; older saves keep any they learned.
- Game speed: research in a Long game now costs what Standard did (Agriculture took about 75 turns on Standard at the start). Standard is two thirds of that (about 50 turns) and Quick one third. A technology needs at least 10, 7 or 4 turns.
- Opening gold: before the first city a people pays no upkeep and forages +1 gold a turn, so a new game with a Warrior and a Worker shows +1. The capital keeps one soldier as its guard for free.
- Animals: three grazers for each hunter. Hunters stalk grazers as well as units (whichever is nearer); a grazer fights back, and a hunter that kills one heals. Hunters of different kinds keep a tile apart; forced side by side, they fight.
- Population after history (Chandler/Modelski city estimates, HYDE and UN urban shares, the demographic transition): a city's people grow with the square of its size, scaled by age (a size 8 Dawn city about 64,000, a size 14 Classical city about a million, a size 20 Industrial city 4.8 million, a size 38 Modern city about 36 million). Countryside people are added so that 5% live in cities in the Dawn Age, 8% Classical, 10% Medieval, 40% Industrial, 75% Modern, 85% Dimensional. Before Medicine, cities above size 8 need 15% more food to grow for each size over 8 and risk an epidemic (1% a turn per size, halved by an Aqueduct); Medicine cuts the food needed by a quarter and ends epidemics; in the Modern Age, cities above 12 slow again. Life expectancy follows the age (25 years in the Dawn Age to 72 in the Modern). Shown on the city screen, the Cities table, the Economy city list and Civics ("Living in cities").
- Measured (Small map, Standard, 400 turns, harness): rivals know 31 of 99 technologies and reach the Industrial Age around turn 350; 84 animals of which 21 hunters at turn 50; largest nation 41 million and largest city 4.8 million at turn 400.

## Owner request 7 Nov: the living world, after RimWorld and Dwarf Fortress (save version 34)

Checked by Unity `RealmTools.Checks` (`ContentChecks.LivingWorldChecks`) and `GraphicsChecks`, a Windows build and `-frameProbe`. Not hand-played; balance unproven.

Implemented, a first version of each of the four ideas:
- People: every home civilisation has a ruler and each city a governor, with a name and two of ten traits (Ambitious, Loyal, Greedy, Honest, Paranoid, Stoic, Neurotic, Pious, Brave, Drunkard). Stress comes from unrest, hunger, war, debt, occupation and the city's scars. At 85 a governor snaps (tantrum: the city's production stops two turns; binge: gold lost; withdrawal: loyalty lost) and so can a ruler (purge of the least loyal governor, melancholy, follies). Ambitious or neurotic governors start feuds. Corruption grows with distance from the capital and greed, falls with honesty and a Courthouse, and skims production and gold. A governor below 15 loyalty for five turns leads a rising: a garrison of a third of the city's size puts it down (leaving a scar); otherwise the city defects to the nearest home neighbour, or strikes if there is none.
- Memory: cities keep permanent scars (Famine, Conquest, a put-down rising; up to two content citizens lost). Civilisations keep grudges that never fade (10 opinion each, up to 40): capture, rebellion, and two to six wrongs written into a short history before turn 1, shown in the Chronicle.
- Materials: soldiers get gear (Poor, Common, Fine, Masterwork) from a Workshop or Barracks, connected iron or bronze, and Military Science; gear wears in battle and is mended in a city with a Workshop or Barracks. A breakthrough's blueprint is kept in the city with the most science; capturing it gives half that technology.
- Living map: every tile remembers its battles; 2 make a battlefield and 6 dead a graveyard, marked on the map. A graveyard gives nearby cities +2 faith from pilgrims, can spread sickness, draws scavenging animals, and a people resents whoever holds the graves of its dead.
- Imperial priority (Civics, The court): None, Fortify, Feed the people, Expand, Learning or Commerce. A city follows it only if its governor's loyalty, corruption and scars allow; the rest see to their own needs, and corrupt ones skim gold.

Not built yet from the proposal: physical caravans, warehouses and supply lines; interest-group factions and ideological schisms; migration; per-material equipment slots; artifacts as map objects.

## Owner requests 7 Nov, later: faith tree, debt, stacks and a drunken guide (save version 33)

Checked by Unity `RealmTools.Checks` and `GraphicsChecks`, a Windows build, `-inputProbe`, and `-unitProbe` on a copy of the owner's TEST GAME 2 save. Not hand-played.

- Crownmere's stuck units (owner's save): a stack formed inside the city held a Spearman, four Horsemen and three Settlers. Open land holds two civilians, so the whole stack could not take a single step and nothing said why. Now units without room stay behind and leave the stack, stacks too large for open land are trimmed when a save loads, and an order that cannot start explains the reason. On the owner's save the stack now leaves the city with seven units; one Settler stays.
- Faith tree: 18 doctrines in three lines (Rites, Learning, Community) across the six ages, after Civilization VI's civics tree beside its technology tree. Devotion equal to faith per turn fills the chosen doctrine without spending faith. A later age's doctrines open only when science has reached that age, and each needs the one before it in its line. Effects use the technology effect types, plus faith percentages.
- Debt: with an empty treasury every city has one citizen fewer content and soldiers fight a point weaker (as before); from the second turn the costliest soldier deserts each turn; from the third, creditors seize and sell a building each turn. The top bar says IN DEBT and Civics explains.
- Upkeep: units standing in their own territory cost half.
- Wild animals: half their old attack and defence, never step inside borders and never attack a unit inside them. Workers inside borders no longer flee.
- Stacks: "All N" on the unit card and "All N … units together" in the tile picker gather every unit of one kind on a mixed tile into its own stack.
- Divus Maximus: the tutorial and his prompts are now written drunk and slobbish; the instructions are unchanged.

## Owner requests 7 Nov: streamlined technology, expansion, water and climate (save version 32)

Checked by Unity `RealmTools.Checks` and `GraphicsChecks`, a Windows build, `-autoShot`, `-inputProbe` and `-frameProbe`. Not hand-played; balance is unproven.

- Technology: 36 technologies, six in each of six ages, instead of 180. Each now has one lasting effect drawn from the small technologies it replaces. An age stays locked until a known technology leads into it. Older saves keep any small technologies already learned.
- Research time: the pace table is raised and each technology takes at least 10 turns. On a Small map the best rival learns about one technology per 29 turns, reaching new ages around turns 110 and 300 and 14 of 36 by turn 400. The earliest Transcendence was not measured and is probably past turn 800.
- Expansion: no cost up to 4 cities, then rising (6 cities 1 gold, 10 cities 7, 16 cities 26). A city not joined to another by road, river or sea costs 2 gold and has one citizen fewer content.
- Water: a port, boats and ships need a body of water of at least 50 tiles beside the city or a port site in its borders.
- Lists: buildings and units a place can never make are hidden, and a unit leaves the training list when its replacement can really be trained (technology known, resource connected). Upgrades show only once the technology is known.
- Workers: an animal within 3 tiles makes a worker with no soldier beside it run to the nearest city; with none within 5 it walks back and resumes.
- New Game: three columns, with Climate (Varied, Temperate, Frozen, Tropical, Arid) and Wild animals (None to Teeming). Climate applies to the home world only.
- Rivals average a small gold deficit on crowded Small maps under the new costs.

## Owner requests 6 Nov, fourth batch: freeze fix, armies, roads and gateways (save version 31)

Checked by Unity `RealmTools.Checks` and `GraphicsChecks`, a Windows build, `-inputProbe` and `-routeProbe` on a copy of the owner's save. Not hand-played; balance is unproven.

- Freeze: sending a unit to a tile with no room searched the entire map, several times over, and the unit card repeated a route search on every interface pass. On the owner's save this was about 15 seconds an order; it is now under 0.2 seconds. Any route search stops at 50,000 tiles. No error was logged at the time of the reported crash, so the freeze is the likely cause, not a confirmed one.
- Armies: soldiers cost about 2.5 times the production (Warrior 30, Spearman and Archer 50, Horseman 65, Catapult 100, Knight and War Galley 110, Rifleman 150) and 2 to 4 gold a turn, with +1 gold for every three soldiers beyond two per city.
- Stacks and escorts: units on a tile can be stacked (button or G) and move as one at the slowest member's speed. Three soldiers fit a tile of open ground, four a fort, five a town (1 Jan 2027), and two civilians; your own cities shelter any number of civilians. Attackers and animals must get through soldiers before civilians. Rivals do not form stacks yet.
- Roads: 1 gold a turn per 3 road tiles in your territory, not counting city tiles. Rivals and auto-develop workers build roads only while they can afford it, at most 8 per city, except to ports and improved resources. Road plotting: choose Road or R, point to see the course, new tiles, turns and upkeep; click to build, Shift-click for a bend, right-click to cancel.
- Wild animals move at half speed inside borders. Scouts exploring by themselves keep two tiles from animals they can see.
- Sealed gateway scene on first sight, once per gateway. A found gateway keeps a label, stays visible through mist and is marked on the minimap.
- Cities screen: every city's unit and building lines, changeable from the table.
- Auto-developing workers say what they are doing.

## Owner requests 6 Nov, third batch: faith prompt, food, animals, art and speed (save version 30)

Checked by Unity `RealmTools.Checks` and `GraphicsChecks`, a Windows build, `-inputProbe` and `-frameProbe`. Not hand-played; food and animal balance are unproven.

- Faith: when enough faith gathers, Divus Maximus asks you to name a god from the pantheon and explains why. It cannot be put off, and End Turn waits for the answer.
- Food: every unit eats (half a food; mounted, siege and large ships one). Each city's fields feed one food's worth; the rest comes out of city growth. When that runs out the empire is Hungry: the newest units cannot act or heal, and every city loses a content citizen. Plenty to spare (at least one food per city) is Thriving: +1 content citizen in every city. Shown on the top bar, unit card and Civics. Rivals stop training units and put cities on food when short. Saves from earlier versions start using this rule.
- Wild animals: one per 40 tiles of land (was 100), still three times that until a home civilisation passes the Medieval Age. Hunters do not hunt before turn 8.
- Art: unit pictures keep their full 128 x 128 detail; icons are four times their design size; sprites and zoomed-in ground twice; smooth filtering on sprites. Text already stayed sharp when scaled.
- Speed: End Turn no longer freezes the game; the turn runs in slices with the interface locked and a progress bar. Autosave runs on another thread. On a Huge map at turn 140 in the real build a turn fell from about 1,215 ms to about 460 ms. Rivals have fewer cities at that point (214 against 283), so some of the gain is smaller empires.

## Owner requests 6 Nov, second batch: research time, civics, legends and speed (save version 29)

Checked by engine checks, Unity `RealmTools.Checks` and `GraphicsChecks`, a Windows build's `-autoShot` screenshots, and `-inputProbe` (real clicks and keys sent to the game's own window; 9 of 9 pass). Not hand-played.

- Research: costs doubled for everyone. Time is science left divided by science per turn, at least 4 turns a technology (the Civilization III rule), and left-over science goes to the next. Rival eras now complete around turns 100 and 250 on a Small map; earliest rival Transcendence not yet measured.
- Army support: every soldier and warship costs gold (1, or 2 for Knight, Rifleman, Horseman, Catapult and War Galley). Free support now covers civilians only. Rivals' settler gold rule was loosened to match.
- Trade: +1 for each other city joined by road, river or sea, at most 4. River and sea need Sailing; sea needs linked ports on the same water.
- Workers cannot develop the tile a city stands on; cities count as on the road.
- Wild animals: three times as many and arriving from the start until a home civilisation passes the Medieval Age. None appear within borders; they can still wander in.
- City screen: Zoom to city; queue shown only above Rush with a scroll bar when long; chosen buildings greyed until built, right-click cancels; era-patterned influence bar. City plates show what is being made. Tile card grows until all text shows.
- Input: wheel ignored while a prompt waits; double click opens a city whatever stands on it; Ctrl+S shows "Game saved"; Save As asks before saving over; Load Game in the Esc menu (saved games are no longer loaded from the Save As list).
- Realms: globe north is at the top and Tilt north goes north (it was drawn upside down); Face my units removed.
- Legends: a world shows once a home civilisation has found a gateway to it; a people's detail grows through contact, friendship or agents (`SendAgents`: 50, 100, 150 gold). This is the only espionage in the game so far. While the gates are locked, agents are the only way to learn about these peoples. Close on a people's page now works.
- The Open Register is renamed the Ninefold Ledger.
- Civics tab: demographics ranked against home civilisations you have met, finances line by line, economy, military and society.
- Speed: Huge map at turn 200 fell from about 3.9 s to about 0.9 s a turn in the .NET harness (the real game on Mono will be slower). Autosave on maps over 60,000 tiles is every 10 turns. Rival paths may be slightly less direct; sealed peoples plan one turn in three after turn 40. Crowded Small maps with all 56 nations still reach 1 to 2.5 s late on.

## Owner requests 6 Nov, map, city screen, prompts and empire priorities (save version 28)

Implemented and checked by the engine checks, Unity `RealmTools.Checks` and `GraphicsChecks`, and a Windows build's `-autoShot` screenshots. Not hand-played: dragging sliders and scroll bars, hovering and clicking were not exercised by a person.

- Empire priorities: Science, Military and Finance sliders on the Empire screen, linked and always totalling 100 (`EmpireBalance.cs`). Science keeps its ceiling. Military is a share of Trade, added as shields to any combat unit in training; if none is training, the share goes unused and the screen says so. Finance of 40% or less is low tax, 70% or more high tax. Old saves start at 0 military, which matches the old rules exactly. Rivals stay at 0 military for now.
- After a discovery, the guide asks what to research next (the cheapest choice stays selected until you answer), then asks each city with an idle building line that gained a building, one city at a time. The tutor picture is local only; without it the panels show no face.
- City screen: influence bar with numbers (`NextBorderGrowth`); land view keeps its tile size and scrolls by bars, wheel (Shift for sideways) and right or middle drag.
- Map: unit feet stand on their ring (art is aligned on its lowest solid row), bolder borders, black mist over unexplored land, a faint route line for a selected unit with an order, guard pictures for fortified combat units, units listed on the tile card.
- Guard pictures are generated from the unit art (shield and upright weapon; pavise for archers, sandbags for riflemen, stakes for catapults). Supplied art named `Visuals/unit-NN-guard` replaces them; no such art exists yet.
- Chronicle uses Gabriola, an operating system font that is not shipped with the game; other systems fall back through Lucida Calligraphy, Monotype Corsiva and Palatino Linotype to the default font.
- Flashing horizontal lines: frame comparison traced them to the drifting cloud-shadow sheet (hard-edged blocks in separate rectangles). It is now one smooth sheet. `-flickerProbe <folder>` found 63 thin-band hits before and 0 after at 1422 x 783, over 180 idle frames at each of three zooms, and no map seams while panning. It cannot see display-level tearing.
- Unit suggestion on the city message only appears when both production lines and their queues are empty.

## Owner requests 6 Nov, wild animals and larger maps (save version 27)
- **Settling:** the found-city message no longer shows grid coordinates. The older settlement adviser screen still does.
- **Larger maps:** every map size in new games has 20% more tiles, on flat and globe maps, sealed worlds included, so saves and turns grow a little (Small globe 54 x 57 instead of 49 x 52). Saved games keep their size.
- **Wild animals (`Wildlife.cs`, `World.animals`, `World.wildlife`, new games only):** Cave lion, Smilodon, Cave bear, Dire wolf (hunters); Megatherium, Woolly mammoth, Woolly rhinoceros (grazers). Attack, defence and steps per turn are in `AnimalCatalog`. Animals belong to nobody, are kept in their own list and take no part in diplomacy or victory.
- **Behaviour:** hunters go for any civilisation's unit within 7 tiles, and strike when adjacent. Grazers attack only a unit right beside them, and never wander next to one, so one clear tile is safe. Units in cities or on water are safe; animals never enter cities. They spawn at random from turn 8, one try a turn at 1 in 3, on unowned land at least 6 tiles from any unit or city, favouring their own terrain, up to one per 100 tiles of open land, scaled by difficulty (40% to 150%). Home world only, not the sealed worlds. They heal 1 health a turn.
- **Fighting:** a soldier attacks by moving onto an animal, with the usual no-dice formula, and a kill counts as a victory. Workers and Settlers cannot attack. Routes go round animals, and rival soldiers hunt animals within 5 tiles when the result favours them; rival settlers avoid hunters. Attacks on your units appear in the notices.
- **Pictures:** drawn by code (`PixelArt.AnimalSprite`), no SpriteCook credits used. Rough; painted ones could replace them.
- **Measured (.NET harness, 4 pairs of full games with and without animals, 3 rivals, stand-in player kept out of rival war, not playtesting):** animals reach their limit by about turn 60 (6 on Tiny, about 15 on Small, 26 on Medium). Rival Transcendence came at turns 312 against 288, 292 against 294, 298 against 280, and 348 against 341. Rival city counts at turn 120 were about the same. Turn time rose about 0-45% in these runs, which ran side by side (Medium 221 ms against 153 ms). How dangerous they feel in a human opening is unknown: nobody has played it.
- **Checked:** engine and UI harnesses pass, Unity `RealmTools.Checks` (now including animals surviving a real save) and `GraphicsChecks` pass, and a build ran `-autoShot` with no exceptions (`Documentation/Unity-Screenshots-2026-11-06-Animals`, animals staged for the picture).

## Owner requests 6 Nov, glowing technologies, difficulty and messages (save version 26)
- **Technology borders:** on the research screen known technologies have a glowing gold border and the one being researched a glowing silver one, breathing slowly; the research card on the map has the silver glow too (`GlowBorder`).
- **Eight difficulty levels (`Difficulty.cs`, `World.difficultyLevel`):** Pilgrim, Novice, Apprentice, Steward (the plain rules, and what older saves play at), Veteran, Champion, Paragon, Ascendant. Chosen on New Game, which shows every number; also shown on the Identity screen. They change rival unit, building, wonder, growth and research costs, target cities, army limit, wish for war, the turn they may first attack you (140 down to 40), attitude to you and starting extras, and on the three easy levels your research and build costs. Rivals never see through fog; the sealed peoples are unchanged. The old `difficulty` field remains unread.
- **Measured (.NET harness, 2 Small games per level, 3 rivals, stand-in player kept out of war, not playtesting):** rival Transcendence at Pilgrim turn 435 and none by 450; Novice none by 450 on either; Apprentice 361 and none by 450; Steward 282 and 371; Veteran 280 and 284; Champion 244 and 266; Paragon 223 and 262; Ascendant 200 and 213. Ascendant is the only level where a rival completed era 5. Pilgrim and Novice are close to each other. How hard each level is against a person is unknown.
- **City finished message (`CityNotices.cs`, `CityNoticesUI.cs`):** when a city finishes a unit or building, a small message on the map says what, says what is next if something is queued, and otherwise suggests something with a reason and a button to make it. Open city and OK are always there; several wait in turn, and any left go when you end the next turn. Transcendence stages do not show one.
- **Leaders calling:** a proposal, counteroffer, denunciation or declaration of war brings up a message with the leader's portrait and a button to Diplomacy (`RivalCall`). A proposal's message goes when it is answered or expires. Denunciations and war were added beyond the request, because they are the warning before an attack.
- **Checked:** engine and UI harnesses pass, Unity `RealmTools.Checks` and `GraphicsChecks` pass, and a build ran `-autoShot` with no exceptions (`Documentation/Unity-Screenshots-2026-11-06-Messages`). Those screenshots stage the messages; the buttons have not been clicked by hand.

## Owner request 6 Nov, rival armies and war (`RivalWar.cs`, no save version change)
- **Why rivals never fought (logged):** they signed friendships and alliances with everyone they met, opinion climbed towards 100, and a friend cannot be attacked. Armies stayed Warriors at a limit of 14 units that also counted workers, and gold piled up.
- **Armies:** home rivals count only soldiers against a limit of 3 + 2 per city, half as many again at war; train line troops with one ranged unit in four; upgrade in cities at the player's price; replace an outdated soldier that cannot be upgraded; and buy what cities are making above a gold reserve, at the player's price (projects cannot be bought). War Galleys are capped at 3-4. No hidden bonuses or sight.
- **Going to war (`Ambition`):** from turn 40 (turn 80 against the player, `PlayerGrace`) a rival scores what it can see: agenda, traits, a small roll fixed per game, distance, relative strength, opinion, a neighbour with twice its cities, and any Transcendence project (+40). At 50 or more it offers no new treaties, denounces, and declares war 3 or more turns later once any friendship has run out. Reasons appear in the diplomacy log. **Owner decision, 6 Nov:** rivals may attack a peaceful player.
- **Fighting (`WarUnitAI`, `GoodFight`):** combat has no dice, so units use the exact result: they attack only if they kill, or deal at least what they take and survive. Hurt units (3 health or less) fall back to a city; units gather before storming a defended city.
- **Peace:** a rival asks only when clearly weaker or after 40 turns of war, and a clearly stronger rival refuses before then, including peace offered by the player.
- **Speed:** a rival's plain move no longer refreshes all fog, ports and victory checks, and rival workers plan once per empire per turn and look for work one turn in three after turn 80. Harness, late game: 16 nations at war about 0.5 s a turn; 54 nations about 1.1 s (was about 1.5 s at peace). Unity's runtime was not timed.
- **Measured (.NET harness, 8 side-by-side full games with computer rivals; player idle or kept out of war; not playtesting):** Small maps and five-rival Medium maps had war on 145 of 284 turns (the one Small game that ran to the end) and in every shorter game from about turn 46-88, with 2-18 cities changing hands and armies of Spearmen, Knights and Riflemen. Rivals still spend little gold when no war is near. Three-rival Medium maps (2 of 2) had no war at all: rivals were too far apart, and held 1,157-7,800 gold. An undefended idle player fell at turns 92-172 in 5 of 6 games. Games that reached the end were still won by Transcendence, at turns 284-321, with eras 5 and 6 still not completed. One earlier run had a rival reach 25 cities while three others lost everything, before the rule that a far larger neighbour draws enemies; that seed did not change with it, so runaways remain possible.
- **Checks added (`EmpireChecks.RivalWarChecks`):** soldier limit, upgrades, buying, reserve, exact fights, fallback, no hopeless attack, peace by the state of the war, ambition timing, warning before war, friends left alone, sealed peoples left out, a whole Tiny game. The pacing check keeps its idle stand-in out of war, because it now would be conquered.
- **Not hand-played:** nobody knows yet whether this is too hard for a new player; there is no difficulty setting to soften it.

## Owner request 5 Nov, fifty peoples of the sealed worlds and improvement research (no save version change)
- **Ten peoples per world:** the existing ten (two per world) plus forty new (`SealedPeoples.cs`, `SealedPeoples<World>.cs`, catalogue 39-78), each with a world history, epithet, background, history, leader, greeting, twelve cities, two traits, agenda, unique ability, unit, building and weakness. Inspired by biblical and apocryphal writing, other religions and myths, science fiction and fantasy; every name is invented and no figure sacred to a living faith appears. Source notes are in `Design/research_notes/Hex 4X improvement research/civilisation_inspirations.md`. Names were not checked against existing games or trademarks.
- **Rules from numbers:** the new peoples' rules are small integers (`PeopleRule`) and the text the player reads is written from them.
- **In a game:** New Game has a "Peoples in each sealed world" slider, 1 to 10, default 10. New `World.New` calls default to 2, so older checks are unchanged. Nations can reach 66 (`World.MaxNations`).
- **Legends of the sealed worlds:** the gates are locked, so the Realms screen has this new button to read each world's history and all ten peoples. Portraits are drawn by code (`PixelArt.PeoplePortrait`) because SpriteCook credits ran out; painted ones can be dropped in as `Resources/Leaders/leader-39.png` to `leader-78.png`.
- **Turn time (.NET harness, one game each, 54 nations, late game, averaged over 5 turns at turn 165):** Tiny 1.6 s, Small 1.5 s, Medium 1.5 s. Save about 6, 12 and 20 MB. Large and up not measured; Unity's runtime is probably slower than this harness, not measured either. To make this possible: a move no longer refreshes fog for every civilisation (also helps normal games: Small with 14 nations went from about 400 to about 190 ms at turn 165), contact checks skip peoples behind different gates, and sealed peoples at peace rouse idle troops, workers and caravans one turn in four. Natives still track home technology and reach about 5 cities each.
- **Research:** `Design/reports/Hex 4X improvement research deeper.md` replaces the first report (`Hex 4X improvement research.md`, which a fact-check found overstated in places); ranked list with sources and measured games, none of it built yet.
- **Text review, 6 Nov (`research_notes/Hex 4X improvement research deeper/peoples_review.md`):** priority A and B text changes applied: the Stiltwind Factors no longer read as plague, debt and expulsion; The Manifest and Flensers of Ummoth softened; unit Ravener renamed Grey Famisher (a Warhammer clash), the Unfed's leader renamed Gorrum; duplicate names and contradictions fixed; inspiration comments corrected or added. Optional renames (Firebreak Companies and others) not applied. Most leader, unit, building and city names were not searched, and no sensitivity reader was consulted; replacement names were not searched either.

## Owner request 5 Nov, hex grid (save version 25)
- **New games are on a hex grid (`World.hexGrid`, `Hex`, `Rows`; `World.New(...,hex:true)` from the New Game screen):** six neighbours in rows with odd rows half a tile east, on both flat and globe maps. Movement, distance (`Distance`), vision, borders, city reach, roads, rivers, pathfinding, settlement, religion spread, naval AI and map generation all follow it. `Step` is axial on hex maps and gives null at the two corners of a 3 x 3 block; loops wider than one tile use `StepIn(...,radius)`, which covers exactly the hexagon; `StepToward` replaces straight-line stepping.
- **Sizes:** the same tile count as before, nearly square in columns and rows, because rows are 30 of 64 pixels apart (Small 37 x 38 flat, 49 x 52 globe).
- **Picture:** pointed-top hexagons 64 x 40 (`PixelArt.HW/HH/HR`), `ComposeHex` for ground with the same organic borders, coasts and textures, hex versions of borders, roads, rivers, selection, farms and fog (`HexEdge`, `HexRoad`, `HexRiver`, `ToHex`), picking (`HexPickOf`), city screen, minimap and Realms map. Sprites are unchanged.
- **Not hex:** older saves keep the square or diagonal map they were made with (they cannot be converted without scrambling their land). Those games still draw and play as before. The classic view only draws square tiles, so it is switched off in hex games. The globe overview still paints each tile as a block.
- **Measured (.NET harness, Small, 4 civilisations plus natives, one game each, 200 turns, player's technology copied from a rival):** first rival era completions square globe 28/87/147/191 and 36/89/155; hex globe 35/93/143/187 and 38/95/153; square flat 39/93/149 and 47/100/157/202; hex flat 39/92/141/189 and 43/108/166. Technology at turn 200: square 81-88, hex 80-84. Cities and population similar, natives still track home. No rebalancing done. Turn time about the same.
- **Checks added (`ContentChecks.HexChecks`):** six reciprocal neighbours everywhere, distance equals walking the grid, radius 1-5 hexagons have exactly 3r(r+1)+1 tiles, globe wrap, flat edges, picking round trip, neighbours one hexagon apart on screen, tile picture shape with no gaps, 40-turn games on both shapes, version 24 save keeps its square map. The other engine checks still use square worlds (`World.New` defaults to `hex:false`).
- **Verified:** see the Unity check line in `CLAUDE.md`. Not played by hand; no human has yet clicked around a hex map.

## Owner request 5 Nov, gates locked and sealed worlds keep pace (save version 24)
- **Gates locked (`World.gatesLocked`, default true; `Realms.cs`):** the ancient gateways stand on both sides and are drawn as stone doors barred with iron and a gold lock (`PixelArt.SealedGate`), named "Sealed ancient gateway" on the tile card. A unit can stand on one but nothing crosses, for any civilisation, so the home world never meets the native peoples and the Realms screen lists only worlds already discovered. The crossing code is kept behind the flag. There is no way to open the gates in play yet. **Not requested by the owner:** while locked, native peoples cannot build Transcendence, since nobody could stop them.
- **Older saves:** version 24 locks the gates and sends stray land units back through their gateway (`RecallTravellers`). A colony already founded beyond a gate stays, with its garrison, cut off; it can still be viewed from the Realms screen.
- **Same rate as the home world:** before this change the Infernal and Ashen peoples often stalled at one size-1 city on no food. Fixes: (1) land in the Ashen Waste, Infernal Depths and Plague Marshes feeds its own people (`NativeGround`: ash, lava and bog 3 food, other land at least 2, all at least 1 trade, lava 2 shields) and stays harsh for outsiders; (2) the Drowned Deep has larger islands in new games (about 30% land, was about 5%); (3) research tracking (`KeepPace`): a people behind the home average (`HomeTechPace`, player included) gains one eighth of its current technology's cost per technology behind, and one more than 2 ahead cannot finish its next technology; (4) AI settlers scouting with no known site keep walking instead of turning back each turn, and a slow unit can always take one step (Spore Circle's 2-move units could never enter bog, cost 3; `StepCost`). Fix (4) also applies to home rivals.
- **Measured (.NET harness, Small, seeds 702 and 703, player's technology copied from a rival because nobody plays it):** home rivals at turns 60/120/180/240 hold 11/45/77/101 and 10/42/66/92 technologies on average, natives 13/46/74/100 and 12/44/68/92. Natives have 4 to 6 cities (home 4 to 6). Population at turn 240 is 130 and 97 for natives against 96 and 83 at home, so they run somewhat larger; not tuned further. Not played by hand: a slow human player pulls the average, and so the natives, down.
- **Checks added:** locked gate for player and rival, crossing when unlocked, version 23 upgrade, native and outsider yields, catch-up and ceiling, no native Transcendence, slow-unit step, natives within 12 technologies of home at turn 200.
- **Verified:** engine harness and UI harnesses pass; Unity `RealmTools.Checks` and `GraphicsChecks` pass; a Windows build ran `-autoShot` with no exceptions (`Documentation/Unity-Screenshots-2026-11-05-SealedGates`). Not hand-played; loading a real older save not tried (the upgrade is checked in code).

## Owner requests 31 Oct, full-size parallel worlds with native peoples (no save version change)
- **Full size:** each parallel world is as tall as the home world (`World.realmHeight` = `mapHeight`; games from the previous build keep their 20-row worlds). A map is now about six times the tiles of the home world. Measured in the .NET harness with 14 civilisations at turn 30: Small 15,912 tiles 89 ms a turn (save about 7.5 MB), Medium 28,128 tiles 118 ms (13 MB), Large 62,928 tiles 217 ms (29 MB); Huge and Massive not measured. Saves are now written as compact JSON.
- **Native peoples (`CivLore.cs` entries 29-38, `Realms.cs` `AddNatives`, `NativePortraits.cs`):** Sylvan Elves and Aerie of Wings (avians) in the Fae Wilds, The Iron Mind (machines) and Ashforge Clans (dwarves) in the Ashen Waste, Abyssal Throne (demons) and Bloodtusk Horde (orcs) in the Infernal Depths, Gnawing Swarm (ratkin) and Spore Circle (myconids) in the Plague Marshes, Tidebound Courts (merfolk) and Scaled Dominion (lizardfolk) in the Drowned Deep. Each has a leader, greeting, two unique traits, twelve city names, lore (background, history, strengths, weaknesses), a unique ability, unit, building and weakness, and an agenda. Up to ten join a new game (16 civilisations in all, so fewer with many home rivals; the New Game page says how many), each starting with a city, warrior and worker in its own world away from the gateway. They are full AI civilisations (research, expansion, diplomacy, war, gateways); they do not suffer their own world's dangers, do not found Earth religions, everyone distrusts the demons (-10 opinion), and they are not needed for conquest or Concord victories. Portraits are drawn placeholders with species features until painted ones are supplied as `Resources/Leaders/leader-29.png` ... `leader-38.png`. Names avoid trademarked game terms (ratkin, not the Warhammer name).
- **Interface:** the diplomacy chooser fits up to 15 leaders in two rows; long civilisation names shrink to fit.
- **Checks:** natives are created two per world with a city each, a 14-civilisation game has room for two, conquest and Concord count home rivals only; checks that fake very old saves or measure home-only rules use worlds without natives (`World.New(...,natives:false)`); pacing is checked for home rivals (in one Small game the natives reached the first era between turns 32 and 100). Engine harness, UI harness and Unity checks pass; a Windows build ran `-autoShot` with no exceptions, with screenshots of the native leaders in diplomacy and a full-size Infernal Depths. Not hand-played; natives' balance is untested.

## Owner requests 31 Oct, ancient gateways and parallel worlds (no save version change; new fields default to 0)
- **Five parallel worlds (`Realms.cs`):** Fae Wilds (enchanted forests and lakes; units heal 2 a turn), Ashen Waste (ash and ruins; -1 health a turn outside cities), Infernal Depths (lava and volcanic rock; -2 health a turn outside cities; iron and gold), Plague Marshes (bogs and dead forest; -1 health a turn, and units carry plague home for 5 turns: a city they enter loses 2 food a turn while it lasts) and the Drowned Deep (ocean, coral and small islands). Each is a band of 20 extra rows below the home world (`World.realmRows`, `Tile.realm`), walled off by two rows of impassable mountains (`realm` -1), so movement, fog, cities, combat and the AI work there unchanged and no unit can walk or sail between worlds. Relic sites (ruins) there give 2x rewards, 3x in the Ashen Waste and Infernal Depths. New games only; saves from before have no parallel worlds.
- **Ancient gateways:** one stone arch per world on the home world (open land, at least 8 tiles from any start and 10 from each other) and a twin inside that world (`Tile.gateLink`). A land unit that steps onto a gateway comes out at its twin (or the nearest free land beside it) with no moves left; rival units can cross too. Gateways cannot be settled. Satellites show the home world only.
- **Separate view per world (owner request):** the map shows one world at a time. The Realms button (screen now titled Realms) lists the home world and every parallel world you have discovered and switches the map between them; the map, minimap and Realms map show only that world, a banner on the map names the world with a Home world button, the globe is home only, and the map follows your unit through a gateway. The tile card names a gateway once you have been beyond it ("destination unknown" before). The tutorial mentions gateways.
- **Checked:** engine harness passes (all sections, with new checks for gateway pairs, sealed worlds, crossing into the Infernal Depths, burning, plague and its food cost, unsettleable gateways and validity; older map checks now measure the home world); UI harness passes; Unity RealmTools.Checks passes (fixed a migration case so every civilisation's map memory covers the parallel worlds); a Windows build ran `-autoShot` with no exceptions and screenshots show a gateway, all five worlds and the Realms switcher. Not hand-played; turn time on large maps with the extra rows is unmeasured.

## Owner requests 31 Oct, tutorial fix and civilisation groups
- **Tutorial stuck at 6/11:** steps 1-5 finish by themselves, but step 6 is the first with a Next button, and the map underneath took the click. The tutorial panel (or its minimised portrait) is now a HUD area (`TutorialRect` in `BuildHudRects`), so Next, Hide and End tutorial work.
- **Civilisation groups:** the New Game screen has two tabs, Fantasy Kingdoms (13) and Real World Civilisations (12), each ending with "Create your own"; a custom civilisation's portrait choice stays within its group (count shown within the group). The group is saved (`World.realWorld`, defaults false) and rivals are drawn from the same group first, then from the other if more are needed (`CivilisationCatalog.Offered(bool)`, `FirstReal` = 17). Checks: a Real World game, a Fantasy game and a Real World custom civilisation all meet rivals of their own group.
- **Checked:** engine harness passes (all sections); UI harness passes; Unity RealmTools.Checks passes; a Windows build ran `-autoShot` with no exceptions, and screenshots show both tabs, the Real World "Create your own" page and the tutorial's step 6 with its Next button. The click fix is reasoned from the code, not clicked by hand.

## Owner requests 31 Oct, tutorial (no save change)
- **Tutorial with a guide (`Tutorial.cs`):** "Divus Maximus", drawn from the owner's picture (`Resources/Tutor/guide.png` 1024 x 768 and `guide-face.png` 256 x 256, converted from the owner's WebP), talks the player through 12 steps: welcome (large card, skip possible), found a city, open the city, research, give a unit an order, end the turn (these five finish by themselves when done), then workers, growth and happiness, borders and the wider world, faith, other civilisations, ages and victory (Next buttons). The panel sits under the top bar, can be hidden to his portrait or ended; it replaces the opening help page when on. A checkbox on the New Game world page and in Settings switches it on or off, and Settings can restart it. Progress is kept on this computer (PlayerPrefs `RealmTutorialOn`, `RealmTutorialStep`), not in saves; the automatic screenshots restore the player's values afterwards.
- **Checked:** UI harness passes; Unity RealmTools.Checks and GraphicsChecks pass; a Windows build ran `-autoShot` with no exceptions, and `1a-tutorial-welcome` and `1b-tutorial-step` show the welcome card and the first step panel. Not hand-played through all steps.

## Owner requests 31 Oct, fifth batch: civilisations, priests and ages (save version 23)
- **Research:** a comparison with Civilization IV-VII, Humankind, Old World, Age of Empires II/IV, Stellaris and Dwarf Fortress is in `Design/GAME-COMPARISON-2026-10-31.md` (ranked improvement list with sources; the Civ fandom wiki refused automated reading, so some numbers there come from memory and are marked). Implemented from its list: unique units and buildings per civilisation (#4), leader agendas (#5), priests (#7, section c), and era score with ages (#2). Not yet: event cards (#1), barbarian camps (#3), great people (#6), score victory (#8), history log (#9), conquest unrest (#10).
- **Civilisations in full (`CivLore.cs`, `CivLoreUI.cs`):** 22 civilisations have an epithet, background, history, strengths, weaknesses, a unique ability, a unique unit (replaces a common one: name plus attack, defence or movement), a unique building (replaces a common one, extra yield), a real weakness, a leader agenda and traditional faiths. Ten are premade civilisations with portraits (Azure Crown, Oasis Sultanate, Holy Imperium, Sahel Empire, Hellenic League, Frostpeak Realm, Aurelian Republic, Rising Isles, Steppe Horde, Northmarch Kingdom); Lutetian Empire, Sunspire Emirate and Lionmarch Kingdom keep their two traits only.
- **Real civilisations (indices 17-28):** China (Qin Shi Huang), Egypt (Ramesses II), Rome (Augustus), Greece (Pericles), Aztec Empire (Moctezuma II), Inca Empire (Pachacuti), Maya (Pakal the Great), Ethiopia (Menelik II), Arabia (Harun al-Rashid), Persia (Cyrus the Great), India (Ashoka), Babylon (Hammurabi), each with two traits (unique pairs), twelve historical city names, a greeting and full lore. Their portraits (`Resources/Leaders/leader-17.png` ... `leader-28.png`, 300 x 400) were made with SpriteCook (Nano Banana 2 Lite, 8 credits each, 96 in all, owner approved; three of the owner's original portraits as style references); the generated silhouette (`PixelArt.LeaderPlaceholder`) remains only as a fallback if a file is missing. The owner's SpriteCook account had 8 credits left afterwards.
- **New Game screen:** 26 cards in two rows; the chosen civilisation shows its traits, four rules, strengths, weaknesses and agenda; "History and lore" opens the full background and history. The Identity screen shows your own civilisation's lore; the diplomacy screen shows the other leader's agenda and how it judges you.
- **Agendas:** eight kinds (merchant, wisdom, faith, wonders, land, peace, borders, strength) add -12..+12 to a rival's opinion (`World.AgendaOpinion`). The diplomacy and empire checks run with agenda-free rivals so they still measure the treaty rules alone.
- **Priests (`Priests.cs`, unit type 15):** trained (40 production) in a city that follows a faith and has a Temple, or bought for 50 faith on the Religion screen; carry their city's faith; Preach in or next to a city for +200 pressure (halved where a priest of another faith lives in that city), two sermons; keep 1 citizen content in their own city; heal your units on and beside their tile by 2 a turn. Rivals buy up to two and send them to the nearest city of another faith. Drawn robed figure with a staff (`PixelArt.PriestSprite`; slot `Visuals/unit-15`).
- **Era score and ages (`Ages.cs`):** deeds score points (city +2, keystone +1, wonder +4, battle won +1 up to 6, city converted to your faith +2, faith founded +3, first contact +1). Entering the next era starts a Golden Age (score >= 14 + 2 x era: +1 production, +2 gold, +1 content per city), a Heroic Age (Golden straight after Dark, plus +1 science), a Dark Age (score < 6 + era: -1 content, +2 faith per city) or a Normal Age, for 15 turns. Shown in the top bar and on the Empire screen.
- **Bug fixed:** religion used building 39 (Bank) where the Temple is 36, so founding a faith needed a Bank; now the Temple.
- **Saves:** version 23 adds a unit's faith and sermons (older units get none); Nation era-score fields default to 0.
- **Checked:** engine harness passes (all sections, with new checks for lore completeness, Keshig and Egyptian rules, agendas, priest training, buying, preaching, retiring, healing and content, Golden and Dark ages, and 22-to-23 migration); UI harness passes; Unity RealmTools.Checks passes; a Windows build ran `-autoShot` with no exceptions, and screenshots show the 26-card civilisation screen, the lore panel, the Religion screen and a priest on the map. Not hand-played; balance of the 22 rule sets is untested.

## Owner requests 31 Oct, diplomacy look (no save change)
- **Sharper leader portraits:** the 300 x 400 pixel-art portraits were imported resized to 256 x 512, compressed and mipmapped. `Assets/Editor/LeaderImport.cs` now imports `Resources/Leaders` at true size, uncompressed and point-filtered (the picture files are unchanged; their `.meta` import settings changed, GUIDs kept), and `RealmGame.Crisp` draws each from a 2x pixel-for-pixel copy with mipmaps, so they stay crisp when enlarged and shrink cleanly on cards.
- **Diplomacy background:** the leader chooser and the talks are drawn over the painted title landscape under a navy veil instead of plain black, and the chooser heading sits on a panel.
- **Checked:** Unity reimport and RealmTools.Checks pass; a 1920 x 1080 Windows build ran `-autoShot` with no exceptions; screenshots `4d-first-contact` and the new `4e-diplomacy-chooser` show the crisp portrait and the painted background. Not hand-played.

## Owner requests 31 Oct, fourth batch (no save version change; Tile.cleared is a new field that defaults to false)
- **City not growing (owner's game, turn 120):** Temur's Camp at size 1 had its only citizen as a scientist, so no tile was worked and food was +0. The city screen now has "Specialist → back to work" (entertainer first, then scientist, then tax collector) next to "Worker → Entertainer" (`World.ReturnToWork`), and the growth line says when specialists are why food has stalled. Loading the owner's autosave in the harness: without the scientist the city makes +8 food and grows in 2 turns.
- **City plates:** taller (24 px for your cities, 20 for others) and the name is never clipped vertically.
- **Trees are woodland:** savanna acacias and the tree groves on some grassland count as woodland like forests (`World.Wooded`): a worker clears them (Clear) before a farm or mine. Savanna and grassland keep their terrain and only lose the trees (`Tile.cleared`).
- **Farms replace the scenery:** a farmed tile shows only the farmland, with no grove, acacias or other scenery on it.
- **Savanna:** acacias drawn at 60% so the tile reads as grassland with scattered trees.
- **Clouds and units:** units are drawn again over the cloud banks of unexplored land, so clouds never cover them.
- **Developed land always visible:** tiles in your territory with a road, farm, mine or fort are always in view, never under the mist (`World.Developed`; also for rivals' own view).
- **Hills:** grassy mounds (2-3 per tile, lit from the north-west, `PixelArt.HillSprite`) over soft rolling relief in the ground (`HillDomes`); the supplied boulder picture `terrain-02` is no longer drawn for hills (file kept).
- **Grassland and steppe:** painterly ground: broad warm and cool patches, diagonal brush strokes and occasional blade dabs for grass; wind-combed straw streaks, bare earth patches and dry tufts for steppe.
- **Checked:** engine harness passes (all sections); UI harness passes; Unity RealmTools.Checks passes; a Windows build ran the `-autoShot` sequence with no exceptions, including new close-ups of hills (`6a-hills`) and open land (`6a2-open-land`). Not hand-played. Windows Smart App Control blocked a scratch preview tool once; it was not worked around.

## Owner requests 31 Oct, third batch (save version 22)
- **Menu:** the game menu has Return to Main Menu; the game stays open there under Resume Game.
- **City names on the map:** plates widen to fit the whole name; only very long names step the type down (to 8 pt at the smallest).
- **Settlers** cost 90 production (three times 30), so they take three times as many turns.
- **Worker activities:** Road, Farm, Mine and Clear (woodland, axe icon) are always on the worker's bar, and More lists every activity (Road, Farm, Mine, Clear woodland, Fort) with turns; any the civilisation lacks the technology for is greyed out and names it (`World.JobTechMissing`). There is no bridge activity in the game.
- **Borders:** cities of one civilisation share one territory, so their borders merge (already so; now covered by a check). Where two civilisations' reaches meet, a tile stays with its holder until influence moves it: each nearby city exerts influence (2 + half its size + Temple 2 + Colosseum 1 + 2 per wonder + its faith + 1 if it follows its owner's own faith), divided by 1 + distance. When a rival's total is stronger the tile swings 2-6% a turn towards it (shown on the tile card); at 90% it changes hands; if the holder is stronger the swing fades 3% a turn. Tiles next to a city never change hands (`Religion.cs`: `SpreadInfluence`; `RebuildTerritory` keeps current holders). A check shows a much stronger city takes a tile in 15-45 turns.
- **Religion (`Religion.cs`, `ReligionUI.cs`, Religion button on the left bar):** faith from the capital (+1), Temples (+2), a holy city (+3) and beliefs. A pantheon (6 folk beliefs, 25 faith) comes first. Founding a faith needs Mysticism, a city with a Temple (the holy city) and 60 faith (+20 for each faith already founded); a world holds 3-8 faiths. 23 faiths: 12 living (Christianity, Islam, Hinduism, Buddhism, Judaism, Sikhism, Taoism, Confucianism, Shinto, Jainism, Zoroastrianism, Baha'i Faith) and 11 of the ancient world (Egyptian, Mesopotamian, Greco-Roman, Norse, Manichaeism, Mithraism, Tengrism, Aztec, Inca, Celtic Druidism, Canaanite), each with its real origin, followers today and a tenet from its practice, and a founding technology matching its age (ancient faiths Mysticism; most classical ones Philosophy; Islam Education; Sikhism Printing Press; Baha'i Industry). Cities press their majority faith on every city within ten tiles (holy city 8, others 4, Temple +2); a faith needs 60 pressure to hold a city. Missionaries (40 faith, +150 pressure) reach cities within 12 tiles of a following city. Tenets help every city that follows the faith; the founder gets +1 gold per two following cities and +1 content in its own following cities. Rivals adopt pantheons, found faiths and send missionaries. The city screen shows faith, faith followed and influence. Sources: Pew Research Center (2015, 2025) and general histories; the mechanic follows Civilization V/VI and Old World.
- **Checked (31 Oct 2026, by Claude):** engine harness passes (all sections, including new religion, missionary, border-influence, merged-territory, settler-cost and version 21 to 22 checks, and the 50-turn rival campaigns); UI harness passes; Unity RealmTools.Checks passes; a Windows build runs the `-autoShot` sequence with no exceptions, and screenshots show the Religion screen, the Religion button, full city name plates and the city screen faith line. Not hand-played: the menu option, greyed worker buttons, border swings over many turns, rival religion behaviour and balance (rivals also pay three times as much for Settlers, so expansion and Stage 8 pacing will be slower; tune after playing).

## Owner requests 31 Oct, follow-up (no save change)
- **Technology zoom:** Ctrl + wheel now redraws the cards, text and buttons at the zoomed size (zooming around the pointer) instead of scaling the picture, which Unity clipped short inside the scroll view; cards now fill the whole tree area at any zoom and are cut only at its edge. The line above the tree is shorter and clipped to the panel. Checked in a 1920 x 1080 Windows build with automatic screenshots at 60% and 140% zoom (`AutoShot` 4b2, 4b3); not hand-played.

## Owner requests 31 Oct, second batch (save version 21)
- **Controls:** the left button selects; the right button directs (right-click a tile, or hold and drag to it). The Move button still works. City plates are small and see-through (name, size, flag, a thin production bar; what is being built shows on hover) sit just below the city tile, drawn after the land, and any unit overlapping a plate is drawn again on top, so plates never hide units. Unit and city card text shrinks to fit instead of being cut off. Continue is first in the game menu.
- **Diplomacy:** one leader at a time. The Diplomacy button opens a chooser of met leaders (mood and waiting proposals shown); the talk that follows has no switching; first contact and the leader portraits open the one-on-one talk directly. A leader answers each proposal in words (agree or refuse) in the greeting box (`World.LeaderReply`).
- **Technologies x5 (180):** the 36 keystones keep indices 0-35 and the era rule (4 of 6 keystones); 144 minor technologies (24 per era, `MinorTechnologies.cs`) each need one keystone of their era (some also a minor) and give a small lasting effect: +1 food/shields/trade on a terrain or resource, +% science/gold/production (each capped at +40%), +1 content (capped at +3), +1 attack/defence for a unit class (capped at +3). Minors cost about 40% of a keystone; rivals rate them at three times their cost so eras keep their pace. The Research screen shows one era at a time; a later era's tab opens once a known technology leads into it; Ctrl + wheel zooms the tree. Old saves gain the new technologies unknown.
- **Cities:** a city works tiles within 2, one ring more at size 10, 20 and 30 (then no more); territory follows; the city screen's land view widens to match. Where reaches overlap, the larger (then older) city works the tile; locking it from the other city takes it over. Cities grow past 20 with a Sewer system: to 30 with Electricity and 40 with Computing.
- **Rules:** clearing woodland needs Stone Tools (6 worker-turns), 4 with Bronze Working, 3 with Iron Working. The first Settler sees 4 tiles until it moves; a unit on a hill sees one tile further except past an adjacent hill or mountain (`SightRange`, `CanSee`).
- **Workers:** Auto develop (More panel) hands a worker to the same planner the rivals use; R arms road mode, then a right-drag builds a road along the cheapest route (one tile at a time), R again builds on the spot (`Workers.cs`).
- **World:** rare ancient ruins on open land (about one per 320 tiles), explored once by the first land unit for gold, research, a local map or veteran status (`SeedRuins`, `ExploreRuin`). Rivers are twice as common, rise on hills or mountains (or beside them), flow steepest-downhill and end in the sea, a lake or another river; one trapped in a hollow ends in a new lake.
- **Confirmed by the owner (31 Oct 2026):** "every 10 levels" means city size (2 at the start, 5 from size 30).
- **Checked (31 Oct 2026, by Claude):** the UI harness and the engine harness pass; Unity RealmTools.Checks passes in batch mode; a Windows build runs its `-autoShot` sequence with no exceptions in Player.log, and the screenshots show the era research tabs, the smaller plates below cities with units on top, and the widened city land view. Not hand-played: right-drag orders, road mode, auto develop, ruins, overlap takeover, Ctrl+wheel tech zoom and the leader replies are compiled and covered by checks only where noted in ContentChecks.

## Owner requests 31 Oct (save version 20)
- **Diplomacy:** the agreement type, its length and both resource choices are drop-down boxes; Discuss opens full width with no scroll bars (the mouse wheel scrolls up and down); the leader is framed at the art's true shape.
- **Leader portraits were stretched everywhere:** Unity imports the 300 x 400 pictures padded to power-of-two sizes (256 x 512), so code that kept the texture's shape drew them tall and thin. All portraits now go through `DrawPortrait` at 3:4 (the `.meta` files are untouched); the diplomacy backdrop likewise (`DrawCropped`).
- **Map:** city plates are taller so the production line is no longer cut off, and carry the owner's flag; borders have a wider bright line with a dark inner rim, and owned land a faint wash of the owner's colour; the unit card states the unit's activity (and time left) on its own line; the tile card names tribal villages (and who they joined), trails and forts.
- **Founding:** "Are you sure you want to settle here?", then a name box offering the next name (Enter or Found city). Every city in the world has its own name: each premade civilisation has its own list of twelve, then a shared pool (`CityNames.cs`); repeats and blanks are refused.
- **City and unit on one tile:** clicking it asks whether you mean the city or which unit (Esc or a click elsewhere closes it).
- **Rules:** in the Dawn Age buildings (not units, wonders or projects) cost twice as much; a road through woodland is a trail and gives combat units no road speed; land units on auto-explore keep to land, head for the nearest land beside undiscovered ground and skip targets they cannot reach. Arrow keys on staggered maps move straight north, south, east and west. Map orders no longer refuse destinations without a direct land route, so the head-for-the-coast fallback works from the map.
- **World:** mountains follow plate tectonics: 8-14 plates turning about their own axes; converging boundaries lift long ranges (fading over three tiles), diverging ones sink into rifts; hills fringe the ranges (`TectonicUplift`). Rocky shores only where high ground meets the sea or on some cold coasts. Resources follow real distribution: iron and gold in hills and volcanic ground (more beside ranges), placer gold on rivers, rare gold in desert shields, horses on steppe, grassland and savanna, wheat on temperate grassland and steppe (twice as likely beside fresh water), spices in the tropics (`PlaceLandResources`).
- **Flags (save version 20):** 14 layouts, 16 emblems and a 16-colour palette for the two fields and the emblem, with a live preview and a random button on the Identity screen; rivals get generated flags; flags fly on army banners, city plates and the diplomacy screen (`Flags.cs`, `FlagUI.cs`). Older saves migrate (the old Leaf, Star or Sun becomes the emblem).
- **Classic view on staggered maps:** half-height tiles in offset rows, with picking, scrolling, labels, plates, order lines and terrain blending following the rows on screen.
- **Leader attire by age (owner approved 360 credits):** 30 new portraits made with SpriteCook (Nano Banana 2.1, 12 credits each) from the owner's 15 originals as references: an ancient look (`leader-NN-e0.png`, Dawn and Classical ages) and a modern look (`leader-NN-e3.png`, Industrial age onwards); the Medieval age keeps the original portraits. `Portrait()` now falls back to the nearest earlier picture in the same group. Full-size pictures and a review sheet are in `Documentation/Leader-Era-Originals`.
- **Checked:** see the end of this batch's report.

## Owner requests 30 Oct evening (save version 19)
- **Clearing woodland:** Forest, Jungle, Arctic forest and Mangrove must be cleared before a farm or mine (new worker job 5, 4 worker-turns, needs Bronze Working for axes). They become Grassland, Grassland, Arctic tundra and Bog. Roads can still go through woodland. On a wooded tile the worker's Farm button reads Clear; rival workers clear tiles they want to farm (`InfrastructureAI`).
- **Esc** lets go of the selected unit (and any pending Move); with nothing selected it opens the pause menu as before.
- **Technology screen:** hold the mouse wheel (middle button) and drag to pan around the tree.
- **View button:** hovering names the view it switches to beside the pointer.
- **Orders into the unknown:** the player's routes treat unexplored tiles as passable land (without peeking at the real terrain) and are planned again each step. A land unit sent to an unexplored or known water tile heads for the reachable land closest to it and stops at the coast with a note (`NearestLandToward`). Rival routing is unchanged.
- **Mountains:** a connected range keeps at most about sqrt(tiles)/4 peaks (8 on Tiny); the lower rest become hills or tundra (`CapMountainRanges`), so small maps are not walled off.
- **Fog of war as dark mist:** unexplored land under dark drifting banks (the cloud puffs, darkened), land seen before but not watched now under a thin drifting veil and a darker tint; the void beyond the map is near-black.
- **Diplomacy screen** in the layout of the owner's mockup (`Design/Mockups/diplomacy-mockup.png`): the partner's leader framed before a painted coast cut from the mockup (`Resources/Visuals/diplomacy-backdrop.png`), a card per met civilisation, name and mood badge, greeting, active treaties, Your offer / Their offer with steppers, Propose Agreement, Discuss (the full detail panel with every earlier action, the inbox and confirmations), Leave and Declare War (`DiplomacyScreen.cs`).
- **Checked:** EngineChecks (with new Content checks for clearing and the mountain cap) and DiplomacyUIChecks pass; RealmTools.Checks and GraphicsChecks pass in Unity; Windows build and `-autoShot` run with no exceptions (diplomacy, mist and map screenshots reviewed). **Not yet played by hand.**
- **Staggered rows (save version 19):** every new globe game uses `mapShape` 2. Rows run east-west and wrap, the poles are the top and bottom rows (no crossing over them), odd rows sit half a tile east, so the map pans freely in every direction like Civilization V/VI instead of showing a diagonal band.
  - The rules did not change: they still move on the same 8-neighbour grid, now reached through `World.Step(x,y,di,dj)` (grid position i = x + (y + y%2)/2, j = (y - y%2)/2 - x). Every neighbour lookup in the game (about 45: movement, routes, borders, vision, territory, rivers, coasts, ports, naval AI, settling, generation) goes through it. `Distance` is the grid distance with the east-west wrap.
  - Map sizes keep their tile counts: W columns by 2W rows (Tiny 24 x 48 ... Massive 160 x 320), a 2:1 picture. The climate generator shifts odd rows' longitude by half a column.
  - Renderer: row-by-row drawing from the north, straight panning (right is east), diamond picking (`PixelArt.StaggerScreenOf/StaggerPickOf`), the minimap and atlas in half-height brick rows.
  - Older saves (shapes 0 and 1) keep their diagonal layout and play exactly as before.
  - **Not done:** the classic square view is not drawn for staggered maps (the view button explains this; older maps keep it). Flat maps (the New Game "flat" shape) still use the diagonal layout.
  - Harness: staggered globes are W x 2W and end at the polar rows; steps are reversible and neighbours one move apart; distance is symmetric and wraps; screen/pick round trips at every zoom; grid steps point the same way as in the diagonal view.

## Every art slot filled from SpriteCook (30 Oct 2026, later; no save change)
- **Sprites added** (SpriteCook Pixel Engine Image, 56 images, 336 credits on the owner's Starter plan): all 32 settlement slots (`city-0..3-0..3` with and without `-walled`; the three medieval pictures from the first batch were re-fitted the same way), farmsteads `hamlet-0..3`, cloud puffs `cloud-0..3`, ships `Visuals/unit-12..14` (Boat, Galley, War Galley; 128 x 128, reduced to the game's 64 x 64 unit sprite at load), terrain scenery `terrain-09/11/13/15/16/18/19/20`, grassland groves `terrain-00-0..3` (open meadow variants 4-7 stay drawn) and extra variants `terrain-01-1/2` and `terrain-05-1/2`.
- **Fitting:** most pictures came with their own small ground block. Each block's earth skirt was trimmed along its own lower edges and the picture shifted so the block's tip row sits on the tile centre row (44 for settlements, 40 for everything else). Leftover backgrounds (sunlight wedges, sun discs, a stray dot) were removed. Nothing was redrawn by hand. Savanna, glacier, steppe and similar scenery therefore show a painted patch of their own ground over the drawn ground.
- **Fix:** cloud puffs were looked up as `cloud-0` whatever their variant, because the variant is passed in the other argument; `cloud-1..3` now load (`IsoRenderer.IsoPicture`).
- **Checked:** RealmTools.Checks and GraphicsChecks (114 graphics assets) pass in Unity; the Windows build succeeds; the `-autoShot` run has no exceptions. Screenshots and a sheet of every map sprite over its tile are in `Documentation/Unity-Screenshots-2026-10-30-Sprites`: cloud banks, savanna, jungle, mangrove, mountain and forest variants, groves, farmsteads, the Galley and the castle city all draw in place. The DiplomacyUIChecks harness passes. **Not yet played by hand.** Hills have no slot and stay drawn; painted ground patches can show faint diamond edges on savanna and steppe.

## First painted sprites from SpriteCook (30 Oct 2026, no save change)
- **Sprites added** to `Assets/Resources/Sprites` (SpriteCook Pixel Engine Image, 64 x 64, transparent, 6 images, 36 of the owner's 40 free credits): `city-3-0` (medieval town), `city-3-1-walled` (walled town with blue spires), `city-3-3-walled` (castle city with blue spires; the same picture is also saved as `city-3-2-walled`), `terrain-05` (snowy peaks), `terrain-01` (conifer and autumn forest) and `port` (jetty, crane and warehouse).
- **Clean-up:** leftover background patches were removed from the castle city and the port, and the earth skirts under the town bases were trimmed below the tile diamond. Nothing was redrawn by hand.
- **Fix:** `ClearIso` (run on every zoom change) destroyed every cached map picture, including supplied sprites that the slot cache still held, so supplied art would vanish after the first zoom. It now leaves supplied art alone (`IsoRenderer.cs`).
- **Still drawn art (no sprite yet):** cities of the Stone, Bronze and Classical ages, medieval cities of size 4-11 without walls, 8 and over without walls and 1-3 with walls, other terrain scenery, farmsteads, clouds and ships. Each terrain has one picture, so long mountain ranges and forests repeat it.
- **Checked:** RealmTools.Checks and GraphicsChecks pass in Unity; the Windows build succeeds; the `-autoShot` run has no exceptions. Screenshots in `Documentation/Unity-Screenshots-2026-10-30-Sprites` show the castle city, port, peaks and forests on their tiles after zoom changes. The DiplomacyUIChecks harness (compiles all scripts) passes. **Not yet played by hand.**

## Diagonal view and closer match to the owner's mockup (30 Oct 2026, no save change)
The owner asked for the interface and the game to look exactly like the mockup, chose the mockup's diagonal view, and chose SpriteCook for painted art. SpriteCook was not installed when this was done, so the painted art is still to come. Everything else is in place, including slots the art drops into.
- **Diagonal (isometric) map:** each grid tile is drawn as a 64 x 32 diamond. Moving east goes down-right on screen and moving south goes down-left (`PixelArt.ScreenOf`/`PickOf`).
  - The ground is still composed on a square grid (now 48 x 48, `PixelArt.TW/TH`) with all its organic blending, and reshaped pixel for pixel into the diamond (`PixelArt.ToDiamond`). Farms, roads, borders, the selection marker and unexplored ground are reshaped the same way.
  - Tiles are drawn back to front by diagonal, so scenery overlaps correctly. Panning, picking, the minimap's view outline and the city screen's land view all follow the diagonal.
  - This replaces the horizontal view the owner asked for on 29 Oct.
- **Fog of war as cloud banks:** unexplored land lies under overlapping white cloud puffs (`PixelArt.CloudPuff`) that spill a little over the edge of the known world, as at the mockup's edges. Drifting cloud shadows are now drawn beneath them.
- **Mockup details:**
  - Armies carry a banner in their owner's colour.
  - Leader portraits show a mood face with the opinion score in green, gold or red.
  - The unit card gains **Move**: click it, then click a destination; right-click cancels.
  - The bottom status strip and Next unit button are gone, as in the mockup. The current message now leads the notification cards, and Tab still selects the next unit.
  - Unit name labels are no longer drawn on the diagonal map; stacks keep their count badge.
- **Art slots for painted sprites** (`Design/ART-SLOTS.md`): pictures in `Assets/Resources/Sprites` replace the drawn ones by name, one slot at a time. The slots are terrain scenery, settlements by age, size and walls, farmsteads, the port and cloud puffs; ships use the existing `Visuals/unit-NN`. The guide gives canvas sizes and the tile centre so generated art lines up.
- **Harness:** the projection check now tests the diagonal round trip and half-diamond steps, and that ground becomes an opaque diamond with clear corners. The northern-coast check measures ten positions, because the wavy coastline can lie wholly in the sea tile at some positions. The Unity stand-ins gained `Vector3` fields, `Color` addition and `Mathf.Abs`.
- **Checked:** all harnesses, RealmTools.Checks and GraphicsChecks pass; Windows build and screenshot run with no exceptions; screenshots of the diagonal map, fog, harbour and city screen reviewed. **Not yet played by hand.**
- **Not exact yet:** the mockup's painted castles, towns, ships, trees and mountains need painted sprites (SpriteCook or the owner). The drawn art is a stand-in. The mockup's Culture and Stability figures are not game mechanics.

## Interface in the style of the owner's mockup (30 Oct 2026, no save change)
- **Theme:** dark navy panels framed in gold with a dark inner line, cream text, and teal for progress bars and the active button. It replaces the light theme everywhere (menus, city, research, diplomacy and every other screen) through the shared skin.
- **Lettering:** titles, panel headings, city names and the End Turn button use **Cinzel** (`Assets/Resources/Fonts/Cinzel.ttf`, SIL Open Font Licence, with `Cinzel-OFL.txt`; downloaded from Google Fonts with the owner's approval). Body text stays sans-serif.
- **Map:** fills the whole 1280 x 800 screen (`HudTheme.MapView`). The widgets float over it, and clicks, dragging and the mouse wheel reach the map only where no widget is drawn.
- **Widgets** (`HudTheme.cs`):
  - **Top bar:** gold (with net income), science per turn, current age, order (share of your cities not in disorder), turn and date, help and menu buttons. The mockup's Culture and Stability are not mechanics in this game, so real figures are shown instead.
  - **Left rail:** Empire (Economy), Research, Diplomacy (red badge with waiting offers), Cities, Military, Realms (atlas and globe), Victory, Chronicle and Identity.
  - **Research card:** current technology, turns left and a progress bar; click to open Research.
  - **Leader portraits** of met civilisations (up to five) in their age's portrait, with a mood dot and how they feel about you. A red edge means war; click to open Diplomacy with them.
  - **Notification cards:** the newest messages from this turn and last; click for the Chronicle.
  - **Minimap:** the known world with the visible area outlined; click or drag to move. Zoom in, zoom out and view buttons sit beside it.
  - **End Turn:** a gold button with an Enter key cap, plus a Next unit button.
  - **Unit card:** picture, name, health bar, movement, strength, rank and activity. Action buttons with icons: Found, Road/Farm/Mine, Explore, Skip, Fortify or Sentry, and More, which opens every other order (the former side panel) above the card. For a city: settlement picture, size, yields, current production with progress, Open city and Next unit.
  - **Tile card** (bottom centre): terrain, road, farm, mine and known resource with food, shield and trade yields. Holding Alt shows the full tile details tooltip.
  - **City plates:** framed plates with a crown for capitals, the city name and size; your cities also show production and turns left with a progress bar.
- **Icons:** 30 gold-and-enamel pixel icons drawn by `PixelArt.HudIcon`.
- **Fix:** first contact now opens Diplomacy from `Update` rather than inside the GUI pass. Before, the screen could change between Unity's layout and repaint passes and raise a GUILayout exception.
- **Harness:** `DiplomacyUIChecks` now checks the rail's Diplomacy badge instead of the removed header button. The Unity stand-ins gained `Font`, `GUIStyle.font/clipping/padding/CalcSize` and the styled scroll view.
- **Checked:** all harnesses, RealmTools.Checks and GraphicsChecks pass; Windows build and screenshot run with no exceptions; screenshots of the map, city, research, diplomacy and New Game screens reviewed. **Not yet played by hand.**

## Stage 8: AI and balance (30 Oct 2026, no save change)
Measured with headless rival games in the .NET harness (the player founds a capital and then passes; 4 civilisations; standard speed).
- **Why rivals won early:** science, not cheap technology. The design's costs (20 x e^2 + 5 x e x i) were already in, but older rules multiplied science: the University gave +50% after every flat bonus, and each research pact added 2 science in every city. A city with 10 trade made about 52 science by turn 120.
- **Changes:**
  - University: +3 science, flat, as the design states ("buildings give flat bonuses").
  - Research pacts add their science once per civilisation, at the capital.
  - Research cost: the design cost times a per-era pace (`World.ResearchPace`): 150, 190, 280, 400, 420 and 420 percent for Dawn to Dimensional. Speed settings still scale on top.
- **Pacing measured:** nine games (Tiny, Small and Medium, three seeds each), averages over every rival.

  | Milestone | Target turn | Before | Now |
  |---|---|---|---|
  | Era 1 complete | 40 | ~31 | ~36 |
  | Era 2 complete | 80 | ~58 | ~77 |
  | Era 3 complete | 125 | ~80 | ~124 |
  | Era 4 complete | 170 | ~100 | ~170 |
  | Earliest Transcendence | ~230 | 138-155 | 222-250 |

  Era 5 is not completed before Transcendence: rivals go for the project once Computing is known.
- **Turn time:** pathfinding was about 95% of a slow turn. Routes now use A* with an admissible estimate (the tile distance times the cheapest step), so they are still the cheapest. Occupied tiles are collected once per search. Rival land units give up at once on goals they cannot reach over land, and do not chase detours longer than three times the direct cost. Your own units keep the full search.

  | Map size | Before (average / slowest) | Now (average / slowest) |
  |---|---|---|
  | Large | 207 ms / 0.76 s | 20 ms / 56 ms |
  | Huge | 38 ms / 0.47 s | 22 ms / 60 ms |
  | Massive | 246 ms / 1.4 s | 38 ms / 106 ms |

  Measured in .NET to turn 120, not in Unity; Unity drawing is separate.
- **Harness** (`EmpireChecks.StageEightChecks`): University flat +3; a pact adds 2 science only at the capital; research cost equals design cost times the era's pace; a full Small game in which no rival wins before turn 200 and every rival completes the first era between turns 25 and 60.
- **Still open:** combat and economy balance need real play; the pace values are tuned for a passive player and will want checking against a human game.

## Owner request: invasions by sea (29 Oct 2026, no save change)
- A rival at war with a civilisation whose city lies on other land (`NavalAI.InvasionTarget`: known city tile, on a landmass none of the rival's cities stand on, nearest a connected port) builds a Galley at a connected port.
- Landmasses ignore polar ice: a crossing over the pole is possible but is not treated as a road for an army.
- Spare troops (never a city's last defender), with no enemy to fight on their own land, march to the galley and board.
- The galley sails when two are aboard, or when no more are coming. It lands them on coastal land within 2 tiles of the target city, or attacks straight into the city from the deck when it is next to it. It then goes home for the next wave.
- Troops ashore follow the usual attack AI. A rival soldier at sea that is not on a galley steps ashore.
- Harness (`NavalAIChecks`, real turns): the overseas city is chosen as the target, the rival chooses to build a Galley, and the troops are carried across and land beside the enemy city.
- **Not seen in the simulations:** the generator puts every start on the largest landmass, so in 150-turn games the player could always be reached on foot and rivals attacked by land. Overseas targets appear only once someone settles another island, which those runs did not produce. The landing is covered by the harness scenario only.
- **Not done:** War Galleys do not escort invasion galleys; no shore bombardment.

## Owner request: naval AI (29 Oct 2026, no save change)
Rivals now use the sea (`NavalAI.cs`), with only what they know:
- **Research:** Sailing and Engineering are wanted once a city's borders reach the sea.
- **Ports:** coastal-reach cities put a port high on their list, and workers give the road tiles to an unlinked port a large bonus.
- **Boats:** one per civilisation, counting any being built, explores the seas.
- **War Galleys:** at war, one per linked port (two when enemy ships are seen). They hunt enemy ships within 8 tiles and otherwise return to guard their port.
- **Galleys:** when a settler has no site and nothing left to explore on foot, it waits on the shore and the civilisation builds one Galley. The settler boards; the galley sails to the nearest coastal land within 15 tiles that the rival has seen, is legal to settle and has room. The settler lands there and plans its city as usual.
- **Limits:** ships skip the general 14-unit cap, but not when the treasury is empty.
- **Land routes:** routes for land units no longer cross water (a unit boards a ship only when the ship is its destination), so armies on attack orders no longer get carried off by passing boats. A rival's land unit found at sea steps ashore.
- **Harness** (`EmpireChecks.NavalAIChecks`, played through real turns):
  - a rival ferries a settler from a full island to another island and founds a city there;
  - a rival War Galley attacks an enemy boat at war;
  - a rival worker builds the road that links its port.
- **Simulations** (6 games of 150 turns on Archipelago and Continents, 3 rivals): every rival built one boat; Galleys appeared where a ferry was needed; no land units left stranded at sea; state stayed valid. With war declared at turn 70, rivals built 5-12 War Galleys. These were measured with the .NET harness, not Unity play.
- Invasions by sea: see the section above.

## Owner requests: ships, ports, villages, hidden resources, camera, raised mountains (29 Oct 2026, save version 18)
- **Mountains:** raised peaks again (`PixelArt.MountainSprite`), drawn as clusters of 4-5 peaks in three variants.
  - Each peak has a jagged silhouette from ridged noise, a lit north-west face and a shaded south-east face split by a wandering crest, gullies, and snow reaching down the gullies.
  - The foot dithers into the ground, which stays rock and foothill relief without snow.
  - Volcanoes stay relief in the ground.
- **Camera:** ground tiles are 64 x 40 instead of 64 x 48. The ground is more foreshortened, so trees, mountains, towns and units stand taller against it: a more third-person view. The city screen's land view uses the same shape.
- **Hidden resources:** a resource is not shown, not named in tooltips and gives nothing until its owner knows the technology for it (`World.ResourceTech`). Fish, crabs, kelp and oysters are known from the start.

  | Resource | Technology |
  |---|---|
  | Wheat | Agriculture |
  | Iron | Iron Working |
  | Gold | Bronze Working (mining) |
  | Horses | Horseback Riding |
  | Spices | Currency |
  | Whales, pearls, seals, tuna, sponges | Sailing |
  | Offshore oil | Refining |

- **City names:** a name plate with the city's size sits under every settlement in both map views, in the owner's colour.
- **Tribal villages:**
  - The first visitor still gets a gift.
  - Any civilisation whose unit occupies a village gets the land within 4 tiles revealed, and the village's allegiance (`Tile.villageOwner`); a small flag in the owner's colour marks it.
  - An allied village pays 2 gold a turn while it lies inside its civilisation's borders or within 4 tiles of them.
  - Another civilisation can win it over by occupying it.
- **Boats, ships and ports** (`Naval.cs`):

  | Unit | Technology | Attack / Defence / Moves | Cost | Needs | Carries |
  |---|---|---|---|---|---|
  | Boat | Sailing | 0 / 1 / 6 | 20 | City beside the sea or a lake | 1 land unit; keeps to water next to land |
  | Galley | Engineering | 0 / 2 / 8 | 40 | Connected port | 3 land units |
  | War Galley | Engineering | 3 / 2 / 8 | 45 | Connected port | Fights ships |

  - **Port** (Engineering, 60 shields): needs the city's borders to reach the sea. It stands in the city if the city is on the coast, otherwise on the nearest coastal land tile of the city's territory within 3 tiles.
  - A port away from the city works only while a chain of road tiles joins them and no enemy unit at war stands on that road or on the port. The link is rechecked after every move and every turn, and the owner is told when it breaks or returns.
  - A connected port gives +2 gold a turn, +1 food on worked sea-resource tiles, and lets the city build Galleys and War Galleys, which launch beside the port.
  - Land units board a ship with room by moving onto it, travel with it and step off onto land. Units left at sea when their ship sinks are lost.
  - Ships move 2 points per water tile. Auto-explore works for ships.
  - The pixel view draws the ship on its tile rather than its cargo, a jetty with a crane and warehouse on the port tile, and a red "!" on your port while it is cut off.
- **Save version 18:** cities get no port and unconnected status; existing villages are unallied.
- **Harness:**
  - `EmpireChecks.NavalChecks`: boat and port requirements, port placement, road link, enemy and broken-road cut-off and return, launching, boarding, carrying, sinking with cargo, land units kept off open sea, lakeside boats.
  - Village checks: joining, revealing, tax in and out of reach, being won over.
  - The hidden-gold check in `StrategyChecks`.
  - The auto-screenshot run adds `6c-harbour`.
- **Checked:** all harnesses, RealmTools.Checks and GraphicsChecks pass; Windows build and screenshot run with no exceptions; screenshots reviewed. **Not yet played by hand.** Ships, ports and villages have not been tried in a real game.

## Owner request: cities that grow on the map (29 Oct 2026, no save change)
- A city is drawn from small buildings (`PixelArt.Settlement`) instead of one fixed picture. The supplied `Visuals/city-*.png` pictures stay in the project but are no longer drawn on the map, city screen or classic view.
- **Population:** 2 + size houses (up to 18), spreading wider as the city grows.
- **Age** (Stone Tools, Bronze, Iron, Feudalism, as before) sets the building style:
  - Stone Age: thatched round huts.
  - Bronze Age: mud-brick blocks.
  - Classical: whitewashed houses with terracotta roofs.
  - Medieval onwards: timber houses with red and blue roofs and chimney smoke.
- **Walls** appear only once the Walls building exists. They are a ring with a gate and towers, in the age's material: wooden palisade with watchtowers, mud brick, dressed stone, then castle stone with blue spires.
- **Seat of power** for the capital from size 4, and for any walled city from size 8: a chief's longhouse, a stepped mud-brick palace, a columned palace, then a castle keep with towers.
- **Buildings shown once built:**
  - Temple: standing stones, ziggurat, columned temple, then church with spire.
  - Market: striped stalls.
  - Granary: silo, then barn.
  - Library: domed hall.
- **Farmsteads:** from size 5, one neighbouring land tile of the city's own territory per two citizens (up to 8) gets two or three houses, in a fixed order per city. Not on forest, jungle, mangrove, volcano, mountains, water or ice. Pixel view only; the classic textures view shows only the city tile.
- Harness: `FoundationChecks.PixelChecks` confirms that settlements grow with size, gain walls and a castle only when flagged, and that farmsteads draw in every age. The auto-screenshot run adds `6b-grown-city`.
- Checked: town preview across all ages and sizes, all harnesses, RealmTools.Checks and GraphicsChecks, Windows build and screenshots with no exceptions. Not yet played by hand.

## Owner request: look like the gallery kingdom maps (29 Oct 2026, no save change)
Compared against the gallery's coastal kingdom, fantasy realm and enchanted forest maps:
- **Water:** brighter royal blue with more small white wave marks; turquoise shallows along every shore.
- **Coasts:** mostly grey rock with a cliff face where the sea lies to the south and a rocky rim elsewhere; sandy beaches in places and along deserts and savanna. The "rocky coastline" terrain is green turf with pale rock breaking through instead of bare grey stone; its boulders are paler and fewer.
- **Grass and trees:** richer yellow-green grass. Forests are denser, mixing dark conifers and round broadleaf trees with a little autumn colour, and spread further so neighbouring forest tiles join up. Open grassland has small groves and lone trees: eight variants placed differently so no pattern repeats, and none on farms, roads or cities.
- **Farms:** fenced plots of golden wheat beside a green crop plot, instead of stripes.
- **Borders:** a glowing line in the owner's colour that wanders gently, with a soft halo, instead of a thin straight line.
- **Start sites (sphere worlds):** the start clearing is round and only softens harsh ground (desert, tundra, bog, wasteland, jungle, rocky coast, mangrove), so capitals no longer sit in a square of plain grass. This changes newly generated worlds only.
- Checked: pixel previews, all harnesses, RealmTools.Checks and GraphicsChecks pass, Windows build and auto-screenshot run with no exceptions. Not yet played by hand.
- Not attempted: buildings, towers, ships, bridges and waterfalls on the map as in the gallery pictures (those need new art), and drifting clouds at the map edge.

## Owner request: organic mountains and volcanoes (29 Oct 2026, no save change)
- **Mountains** are no longer a peak sprite standing on the tile. They are relief in the ground, like hills. The height is a massif centred on each mountain tile plus ridged noise (1 - |2n - 1|, the usual technique for sharp crests and valleys), sampled on rotated axes so no grid shows. The relief fades in from the range's edge, is hill-shaded and is coloured by height: brown foothills, grey rock, then snow above a wandering snow line, blue-grey in shadow.
- **Volcanoes** are a cone in the ground with concave flanks, a summit crater of glowing lava, radial gullies, two lava streams that cool from orange to dark red, dark basalt, and a lighter south flank facing the viewer.
- **Hills:** stronger relief (shading x4.8 instead of x3.4), brighter crests and darker hollows.
- Fixed: the relief light came from the south-east, which made raised ground read as hollows; it now comes from the north-west as intended.
- Checked: pixel preview of a test patch, all harnesses pass, RealmTools.Checks and GraphicsChecks pass, Windows build and auto-screenshot run with no exceptions. Not yet played by hand.

## Owner requests, 29 Oct 2026 late (save version 17; in the 0.27 folder)
Implemented in source and checked by the .NET harness; see "Verification" at the end of this section for what ran in Unity.
- **Civilisations:** Crystal Dominion and Sylvan Court are set aside (still in the catalogue for old saves, never offered or given to rivals). Five new civilisations: Northmarch Kingdom (King Halvard; Seafaring, Industrious), Sunspire Emirate (Emir Rashid; Mercantile, Scholarly), Lionmarch Kingdom (King Aldous; Spiritual, Militaristic), Jade Dynasty (Empress Mei; Monumental, Scholarly) and Serpent League (High King Itzel; Agrarian, Militaristic). The first three use unused portraits from the owner's set. **Jade Dynasty and Serpent League have no portrait yet** and stay hidden until `Assets/Resources/Leaders/leader-15.png` and `leader-16.png` exist (they switch on by themselves). 13 civilisations are offered now; no two share a trait pair.
- **First contact** opens the Diplomacy screen by itself. Diplomacy shows both leaders side by side, with a greeting from the other leader that depends on relations (war, alliance, friendship, first meeting).
- **Leader clothing by age:** the loader looks for `Leaders/leader-NN-eE.png` (E = era 0 Dawn to 5 Dimensional) and falls back to the single portrait. **No era portraits exist yet**; they need new art (stone age hides and furs, classical robes, and so on).
- **Land types** on the New Game screen: Continents, One landmass, Archipelago (78% sea), Small continents, Inland seas (more land; small seas become lakes). Flat maps support them too.
- **Realistic biome neighbours** (Whittaker temperature and moisture classes): after generation, any land tile two temperature steps hotter than a neighbour is cooled one step, and dry ground beside wet ground is moistened, repeated until settled. No hot desert or jungle touches tundra or ice; no desert touches jungle or bog. Water, rivers, mountains and rocky coast are neutral.
- **Poles:** ice sheet and glacier can now be crossed, but each step takes a unit's whole move, units standing on ice lose 1 hit point a turn instead of healing, and nothing can be founded or improved there.
- **Ten sea resources** (placed by realistic zone: warm reefs, cold coasts, open ocean, lakes): Fish, Whales, Pearls, Crabs, Kelp, Oysters, Seals, Tuna, Sponges, Offshore oil (+3 shields once Refining is known). Each has its own pixel icon, shows on the map and in the city view, and the tile tooltip lists its yield.
- **Terrain art:** hills are drawn as shaded relief on their own biome ground instead of a separate sprite, so they sit in the grassland; desert has no cacti.
- **Orders:** dragging from a unit draws a dotted line to the cursor (both views). An order to a tile that cannot be entered (another civilisation's unit or border at peace, a full stack) goes to the nearest reachable tile beside it; a path blocked only by units waits and resumes; an order ends only when there is no way at all.
- **Auto-explore** now searches outward over known land for the nearest tile beside unexplored ground and follows a proper route there, so it no longer sticks in dead ends; it ends when nothing reachable is left.
- **Classic textures view** pans east and west for ever on sphere worlds.
- **Globe zoom:** on a sphere, once Mysticism (which includes astronomy) is known, zooming out past the smallest map size shows the known world as a globe; drag spins it, a click or zooming in returns to the map there.
- **Save version 17:** no data changes; the version marks the new resources, land types and passable poles.
- Harness additions: civilisation catalogue (17 entries, offered set, set-aside and art-less civilisations never used, art switching one on), first-contact queue and greetings, passable poles (cost, attrition, no founding), every land type valid with no biome clashes, sea resources only on water with yields, astronomy alias, order rerouting round a wall, beside an occupied tile and through a temporary jam, auto-explore coverage.
- Fixed while testing: once ice became passable, the coastline pass treated sea ice as land and turned polar ice into rocky coast (Small sphere 53% land instead of about 38%). World generation now uses `Barren` (water, peaks or ice) where it used `IsImpassable`.
- **Verification (29 Oct 2026, Unity 6000.3.25f1 batch mode):** all five .NET harnesses pass; RealmTools.Checks and GraphicsChecks pass; Windows build succeeded; the auto-screenshot run finished with no exceptions. Screenshots reviewed: New Game land types, first-contact Diplomacy (both portraits and greeting), city land view with resources, revealed map with sea-resource icons, globe zoom, classic view across the wrap line. The "Inland seas" label shortening came after that build and was only harness-compiled. Not yet played by hand: drag line, rerouting and auto-explore were checked by the harness only. Known limits: no portraits for Jade Dynasty and Serpent League, no era portraits, the classic view has a texture seam at the wrap line on large maps, and archipelago worlds may keep civilisations apart until ships.

## Owner requests, 29 Oct 2026 evening (save version 16; in the 0.27 folder)
- **Organic, level terrain.** Land and sea are on one level again everywhere, rocky coast included (the bank faces are gone). Each pixel looks up the terrain at its own position pushed sideways by smooth world-space noise (domain warping, the "noise-driven transition zone" approach used for tile-map terrain transitions), so coasts and biome borders meander across tile edges instead of following the grid; textures are sampled in world coordinates so they run seamlessly from tile to tile; near a border the two terrains dither into each other; shores get a wet-sand (or rock, or ice) lip, foam that moves with the water animation, and a band of lighter shallows. Rivers bend in an S between tile centre and edge and still join. Soft cloud shadows drift slowly across the map. Known limit: on sphere worlds the texture has a seam along the east-west wrap line.
- **Research screen:** every technology that can be researched now has a Research button on its card with the turns it will take; locked technologies only offer Inspect, and the details panel shows no research button for them.
- **City screen:** the build lists show only units and buildings the civilisation's known technology allows and that are not already built (completed wonders and finished Transcendence stages disappear); other limits such as size or resources still show as reasons. The land view is now a continuous slice of the pixel-art map (blended ground, scenery, roads, the city), with land beyond the city's reach dimmed; worked tiles carry small pips (green food, orange shields, gold trade), locked tiles a blue marker, hover shows a soft outline and a one-line description, click locks or releases.
- **Auto-explore** is available for every combat unit as well as Scouts; it stops when an enemy comes near.
- **12 civilisations** (`Civilisations.cs`), each with a leader portrait and two of twelve traits; every trait belongs to exactly two civilisations and no two share a pair (the two-traits-per-leader model of classic 4X games). Azure Crown (Seafaring, Mercantile), Oasis Sultanate (Mercantile, Agrarian), Sylvan Court (Agrarian, Spiritual), Holy Imperium (Spiritual, Monumental), Sahel Empire (Monumental, Diplomatic), Hellenic League (Diplomatic, Scholarly), Crystal Dominion (Scholarly, Stalwart), Frostpeak Realm (Stalwart, Industrious), Aurelian Republic (Industrious, Expansionist), Lutetian Empire (Militaristic, Horse Lords), Rising Isles (Militaristic, Seafaring), Steppe Horde (Horse Lords, Expansionist). Names, leaders and pairings are my proposal.
- **Traits:** Seafaring +1 food on worked water; Mercantile +2 gold per city; Agrarian +1 food per city; Spiritual +1 content per city; Monumental wonders and Transcendence stages a fifth cheaper; Diplomatic Concord in 15 turns; Scholarly +1 science per city; Stalwart +1 defence inside your borders; Industrious +1 production per city; Militaristic new military units are Veterans; Horse Lords Horsemen and Knights +1 attack; Expansionist Settlers a third cheaper.
- **Custom civilisation:** name, leader name, any of the 15 portraits, and any two different traits from the twelve.
- **New Game screen:** page 1 chooses the civilisation (12 portrait cards and Custom, with leader and traits, or the custom fields); page 2 is the world and game settings with a summary. Rivals take premade civilisations the player did not choose (seeded); beyond twelve they get stock names and two seeded traits. The Diplomacy and Identity screens show leader portraits, leaders and traits.
- **Leader art:** the owner's 15 portraits (`Paradigm-Realm-16bit-Leaders.zip`) are used as the characters: 300 x 400 copies in `Assets/Resources/Leaders/leader-00..14.png`, full-size originals untouched in `Documentation/Leader-Originals`. Generated variants (mirrored, recoloured robes) were tried and rejected: the recolour bled into skin, gold trim and sea. New characters need new art.
- **Save version 16:** the old single trait (Builders, Scholars, Traders) becomes Industrious, Scholarly or Mercantile for the player; existing rivals keep their names and get no traits, so a game in progress does not change.
- Harness: `FoundationChecks.PixelChecks` rewritten (level, opaque, deterministic tiles; borders blend in and wander; coasts shape only their side; cloud sheet), `EmpireChecks.CivilisationChecks` (catalogue structure, premade and custom set-up, rivals without repeats and with named cities, all twelve trait rules, version 15 conversion, tech-filtered build lists, auto-explore for combat units).

## Stage 7: interface (save version 15; source written 29 Oct 2026, in the 0.27 folder)
- **City screen in three panels**, as in the design. Left: the 5 x 5 tile ring the city can work (it used to grow to 9 x 9 and show tiles that could never be worked); each tile shows Food/Shields/Trade and whether it is the city, locked, worked or free. Middle: rename, Food/Shields/Trade totals with the science and gold split, a growth bar with the growth report, a content/unhappy bar with a disorder warning, citizens and specialists, and the list of buildings. Right: the build queue, with a Units / Buildings switch; the top of each line lists the next three items with cost and the turns until each is done.
- **Governor** along the bottom: Balanced, Growth (food), Build (shields), Science, Commerce (gold). These are the existing city focus settings; Commerce is kept alongside the design's four.
- **Tile locks:** click a tile to lock a citizen on it, click again to release. Locked tiles are always worked, even over the Governor's choice and even when the city is short of food; the Governor fills the remaining citizens. Locks are capped at the number of working citizens. Saved per city.
- **Specialists:** citizens with no tile left to work become entertainers automatically each turn. One click turns an entertainer into a scientist or a tax collector (the old "merchant", +3 gold) and back, and one more makes a worker an entertainer. The separate Citizens screen still exists.
- **Deviation from the design:** the design describes a single build queue of up to three items. The game keeps its two production lines (units and buildings, each getting full production) and its 8-item queues, which were earlier owner features; the screen shows three items per line.
- **New Game screen:** two columns. "Your civilisation": name, trait (with what each does) and game speed (with what it changes), seed. "Your world": shape, size (with tile count), land type and number of civilisations (you and N rivals, with the size's limit). A one-line summary above the start button.
- **Save version 15:** cities gain a list of locked tiles; older saves start with none.
- Harness: `EmpireChecks.StageSevenCity` (lock over the Governor, lock cap, both locks kept over a better tile, release, ring limit, lock kept when hungry, automatic entertainers, one-click conversions and refusal, version 14 conversion, invalid lock rejected); the UI program checks the three panels are drawn. All engine suites and API-double UI harnesses pass outside Unity.

## Stage 6: victory (save version 14; source written 29 Oct 2026, in the 0.27 folder)
- **Conquest:** hold every rival capital, or eliminate every rival. A capital is the first city a civilisation founds (saved per civilisation). Rivals can win the same way: one holding every other capital, yours included, ends the game in defeat. Eliminating everyone still wins.
- **Transcendence:** three projects in the building line, stage 1/2/3 at 300/400/500 shields, needing Computing and a city of size 8 or more. Stages go in order in one city; each activates over 10 turns; the third activation wins. Losing the project city (capture, or any loss of control) resets the whole project. Projects cannot be bought with gold and cost no upkeep. Rivals you have met trigger a warning when they complete a stage.
- **Researching the Transcendence technology no longer wins.** It now halves activation to 5 turns (my proposal, so the keystone still does something).
- **Concord** unchanged (20 turns of friendship or alliance with every surviving rival).
- **Victory screen:** three bars. Conquest counts rivals conquered; Transcendence shows stage, shields or activation turns left, plus the leading rival's status; Concord as before.
- **AI** builds Transcendence first in its project city, or its most productive city of size 8 or more, and only there.
- **Save version 14:** older saves record each civilisation's lowest-numbered city it still holds as its capital, and start with an empty project. A save that already knew the Transcendence technology does not win on load.
- **Fix found while testing:** an AI choosing an edict after the game had ended (for example a conquest earlier in the same turn) would have retried forever. It now stops.
- **Measured pacing (outside Unity, 4 seeds, 300 turns):** a rival still wins by Transcendence at turns 140-153, because rivals reach Computing around turn 95-100 (in the design it is a Modern-age technology, roughly turn 170+) and their best cities reach size 20 and build each stage in about 5 turns. The rules match the design; the speed of research and production is the Stage 8 balance task.
- Harness: `EmpireChecks.StageSixVictory` (capitals recorded and fixed, conquest by capitals with rivals still alive, rival conquest defeat, conquest by elimination, project costs and no upkeep, Computing and size gates, stage order, no rush, 10-turn activation, same-city rule, bar progress, loss on losing the city, 5-turn activation with the technology, three-stage win, rival defeat, AI choice, version 13 conversion, three bars) and the edict retry guard in `ContentChecks`. All engine suites and API-double UI harnesses pass outside Unity; Engine Checks pass inside Unity.

## Stage 5: technology compression, eras and edicts (save version 13; source written 29 Oct 2026, in the 0.27 folder)
- **36 keystone technologies in 6 eras** (`TechnologyCatalog.cs`). Dawn: Stone Tools (known at start), Agriculture, Archery, Bronze Working, The Wheel, Writing. Classical: Currency, Code of Laws, Mathematics, Mysticism, Sailing, Philosophy. Medieval: Engineering, Feudalism, Education, Banking, Printing Press, Military Science. Industrial: Industry, Electricity, Rifling, Chemistry, Medicine, Flight. Modern: Computing, Satellites, Nuclear Fission, Robotics, Genetic Engineering, Globalisation. Dimensional: Nanotechnology, Quantum Computing, Longevity Medicine, Fusion Power, Mind Uploading, Transcendence. All eight design milestones are keystones. The list and grouping are my proposal.
- **Every one of the 124 earlier technologies is folded into exactly one keystone** (for example Fire, Hunting and Cordage into Stone Tools; Steam and Railways into Industry; Calendar and Astronomy into Mysticism). Earlier ids still resolve, so every existing unlock and effect keeps working. A keystone's card lists the effects and original design unlocks of everything folded into it. The earlier tree is kept in `LegacyTechnologyCatalog.cs` only to convert old saves.
- **Costs** follow the design: 20 x era^2 + 5 x era x position (Dawn 25-50 up to Dimensional 750-900), times the game-speed multiplier, and a fifth cheaper once two civilisations you have met know it.
- **Settlers, Warriors and Scouts are available from turn 1** (Stone Tools), as in the design's turn-1 description. Settlers used to need Agriculture.
- **Eras and edicts** (`Edicts.cs`): knowing 4 of an era's 6 keystones completes it and offers 1 of 3 permanent edicts. The design names none; mine (proposal): Dawn: Common Granaries (+1 food/city), Stone Masons (+1 production), Sky Watchers (+1 science). Classical: Coinage (+2 gold), Civic Festivals (+1 content), Academies (science rate up to 80%, the design's post-edict cap). Medieval: Standing Army (+1 defence), Guild Charters (+2 production), Royal Charters (+2 science). Industrial: Rail Network (+3 production), Free Press (+1 content, +1 science), Conscription (new units are Veterans). Modern: Global Markets (+4 gold), Research Grants (+4 science), Welfare State (+2 content). Dimensional: Planetary Grid (+5 production), Open Knowledge (+5 science), Harmony (+3 content). The player chooses on the Research screen (a note announces each new age); the AI chooses content when unhappy, gold in deficit, otherwise science.
- **Bridging rule retired:** the +2 Trade per citizen from Stage 3 is gone; the city centre gives 3 base Trade instead of 2. Measured outside Unity (4 seeds, AI civilisations, 170 turns): Dawn complete around turn 40 (target 40), Classical 59 (target 80), Medieval 82 (125), Industrial 99 (170). Rivals research Transcendence, which currently wins at once, around turns 135-146 (with the old bridging rule: turns 93-96; design target about 230). Stage 6 (Transcendence as a three-stage project) will push this back; the remaining speed-up is Stage 8 tuning.
- **Save version 13.** Version 12 saves convert: a keystone is known if any technology folded into it was known (plus its prerequisites), progress on unknown keystones is the sum of their folded technologies' progress (kept short of completion), research moves to the matching keystone, and every civilisation gets empty edict slots to fill for eras already complete. Saves from version 1 upward still migrate step by step (the version 4 to 5 step now reads the earlier catalogue).
- Harness: `ContentChecks` rewritten (36 keystones in 6 x 6, all 124 earlier ids folded and resolving, milestones, cost formula and range, no prerequisite from a later era, turn-1 units, the one-fifth discount, era completion at 4 of 6, edict choice, permanence and effect, Academies 80% cap, AI edicts, version 12 and version 4 conversion, all earlier content checks). All engine suites and API-double UI harnesses pass outside Unity.

## Unity verification, 29 Oct 2026 (run by Claude on Matt's PC with Unity 6000.3.25f1 in batch mode, on the 0.24 copy)
- The whole project compiles in Unity with no errors (everything through Stage 4 and the new look).
- **Run Engine Checks** passes inside Unity, including Unity JsonUtility save round trip and migration up to save version 12.
- **Run Graphics Checks** passes: 114 art assets.
- A Windows player was built (`RealmTools.BuildWindowsBatch`) and run with `-autoShot`, which starts seed 421, founds the capital and saves screenshots. It ran with no exceptions in the player log. Screenshots are in `Documentation/Unity-Screenshots-2026-10-29`: horizontal map with level water, processed units on shadows and team rings, city screen and economy screen in the light theme.
- Fixed after the first screenshots: unit name labels covered the units' feet, shadow and ring (units now stand higher; health shows above the head only when hurt), and scrollbars and sliders were still Unity's dark default (now light).
- Not verified: interactive play (clicking, dragging, ending turns, save/load through the menus), performance on large maps, and combat balance in real wars. Matt's own editor project (`Desktop/Paradigm-Realm-main/Unity`) was not touched and does not contain this work yet.
- Dev aids added: `AutoShot.cs` (runs only with the `-autoShot <folder>` argument; writes BMP files because the project has no screenshot or image-encoding modules) and `RealmTools.BuildWindowsBatch` (batch build with `-buildPath`).

## Stage 4: combat rules (source written 29 Oct 2026; compiled and engine-checked in Unity, not yet played)
- Units have separate Attack / Defence (health 10). Design table: Spearman 1/2, Horseman 3/1, Archer 2/1. Scaled to match (my proposal): Warrior 1/1, Scout 1/1, Knight 4/2, Rifleman 5/4, Catapult 4/1; non-combat units defend at 1.
- Damage each side deals = max(1, 3 + own strength - enemy strength), both at once; ranged units (Archer, Catapult) take no retaliation, whether firing or attacking in melee. One exchange per attack, no randomness.
- Defence bonuses are added points: mountains and volcanic +3, hills +2, forest/jungle/arctic forest/mangrove +1, river +1, fortified +1, fort +1, walls +2; Spearman +2 against Knights and Horsemen. Rank adds to both values. Unpaid upkeep costs 1 point. (Old: percentage-like Power 0-13 with +2/+3 bonuses.)
- Only the best defender on a tile fights (highest defence, then health), and only it can die. Ranged fire now also hits the best defender on the target tile. Stack limit 3 military units per tile (unchanged).
- Horsemen ignore the forest slowdown. The exact preview ("You deal 2 (enemy health 10 to 8), you take 4 ...") uses the same function as the attack, and is shown in the map tooltip and under each Fire button.
- AI builds by Attack + Defence. Diplomatic military strength uses Attack + Defence.
- No new saved fields; save version stays 12.
- Harness: `EmpireChecks.StageFourCombat` (formula, design table, each defence bonus, the Spearman > Horseman > Archer > Spearman triangle, preview equals result, best defender only, no retaliation for ranged, walls, Horseman forest cost, stack limit). Pacing unchanged at 100 turns, but no AI rivals went to war in the six test games, so combat balance is untested by play.

## Look: horizontal map, level water, defined units, light interface (source written 29 Oct 2026; compiled and screenshotted in a Unity build, not yet played)
Owner request (29 Oct 2026): the map must run horizontally, not diagonally; water level with land with no step except rocky coastline; more defined units with a 3D look that stays 16-bit; a more ergonomic, smoother, lighter interface.
- **Map:** the diamond view is now a horizontal three-quarter view. Tiles are 64 x 48 rectangles in level rows (five zoom steps), drawn back row to front row so trees, hills, mountains and cities stand up over the row behind. Picking, panning, wrap-around on sphere worlds, selection and labels follow the new grid. The file is still `IsoRenderer.cs` so Unity references stay intact. The V key still switches to the classic textured view, which was already horizontal.
- **Water and banks (revised the same day at the owner's request: "3D look, horizontal rows"):** land stands 8 px above water. Wherever water lies in front (south) of land, a bank face shows below the raised surface: soil under grass, sand under desert, rock under rocky and mountain ground, ice under snow. Raised land shades the water at its foot, shores have shallows and irregular animated foam, west banks catch the light and east banks darken. Units, cities, roads, borders and selection sit on the raised surface; clicks pick the raised land first. (An earlier version that day had water level with land and only rocky coastline raised; the owner asked for the 3D look back.)
- **Units:** the supplied unit pictures are not changed. As the game loads, a copy of each is read through the GPU (no import-setting change), reduced to a crisp 64 x 64 sprite, given a top-left rim light, bottom-right shade and dark outline, and drawn 1:1 at the default zoom on a ground shadow inside a ring in the owner's colour, with a health bar below. If processing fails the original picture is used.
- **Interface:** light theme: blue-grey background, near-white panels and buttons with rounded corners and a soft shine, dark slate text, blue accent on hover and press; lighter modal dimming, light tooltips, labels and badges; softer map fog colour. Hard-coded dark backgrounds behind text were changed so nothing is dark-on-dark.
- Screenshots from a Unity build are in `Documentation/Unity-Screenshots-2026-10-29` (5-world shows the whole revealed map with banks; 6-coast-close a polar ice bank). `Documentation/Unit-Sprites-Preview.png` compares units before (top) and after (bottom).
- Harness: horizontal pick round trip at every zoom, level rows, land raised and water level, a bank face on every land type with water to the south and none with land to the south, water sitting Elev lower in its composite, unit sprite size, outline and footing. UI stand-ins extended (RenderTexture, Graphics.Blit, ReadPixels, Color.Lerp, Rect.center).

## Stage 3 slice 5: healing, victories and ranks (save version 12; source written 29 Oct 2026; NOT yet compiled or run in Unity)
Stage 3 of the 16-bit plan is now complete in source. None of it has run in Unity.
- Healing per turn, for units that did not move or are fortified: 1 in the open, 2 fortified, 3 in your own city, full with a Barracks in that city (design). Hospital (+2 in its city) and an adjacent Medic (+2) are kept on top. The old +1 for being inside your borders is gone.
- Ranks are earned automatically from victories: 2 make a Veteran (+1 strength), 5 an Elite (+2). A victory is killing the enemy unit in melee (attacking or defending) or with a ranged attack. The manual Promote button and experience points are retired (the field stays in saves, unused). The old system allowed three promotions (+3); Elite (+2) is now the top.
- Barracks and the War Academy wonder used to give new units 5 experience, worth exactly one promotion; they now train Veterans. A village "experience" reward now gives a victory.
- Save version 12 adds `victories`. Version 11 saves: ranks above Elite cap at Elite, unspent experience of 5 or more becomes Veteran, and victories are set to match the rank.
- UI: unit panel shows "Rank Veteran | Victories 3 (next rank at 5)"; map tooltip shows the rank beside strength; Barracks, War Academy and village texts updated.
- Measured outside Unity (6 seeds, three civilisations, passive test player): pacing unchanged from slice 4 (100 turns: 35.3 technologies, 11.3 cities, average size 12.6). Few units earn ranks in these runs because there is little fighting; balance of ranks needs real games.
- Harness: `EmpireChecks.StageThreeUnits` (each healing rate, Hospital, Medic, Barracks full heal and Veteran training, rank thresholds, top rank, a melee kill counts, v11 migration, invalid ranks rejected); the Foundation promotion check now uses victories. All engine suites and API-double UI harnesses pass outside Unity.

## Stage 3 slice 4: content and unhappy citizens, disorder (source written 29 Oct 2026; NOT yet compiled or run in Unity)
- Working citizens (population minus specialists) are content up to the city's content slots; the rest are unhappy. Slots = 4 + happiness buildings and other bonuses + 2 per entertainer. A city is in **disorder** when unhappy outnumber content: no production, no gold (including Market and road-connection income) and no growth. Science continues; the design only names production and tax.
- The existing modifiers become content slots at their old values: Temple +2, Gardens +2, Colosseum +3, Sun Gardens wonder +2, Monarchy +1, luxury +2 per level, Longevity +2, connected Spices +2; war weariness, revolution, Democracy's overseas wars, occupation -3 and unpaid upkeep -1 remove slots. Tax is now +/-1 slot (60% science is low tax, 30% or less is high tax), as in the design (was +/-2 happiness).
- The old score (5 - population / 2 + bonuses) is gone. `Happiness(c)` now returns content minus unhappy, so every existing "below zero" check (AI entertainers, AI luxury, growth) means disorder. Disorder used to halve production and science; it now stops production and gold.
- UI: city header and city list show "Content X / Unhappy Y" and DISORDER; the growth report puts disorder first. Building, government, luxury, entertainer and war-weariness text says "content citizens" instead of "happiness".
- No new saved fields; save version stays 11.
- Measured outside Unity (6 seeds, three civilisations), against 0.23: 50 turns 13.3 technologies, 11.3 cities, average size 5.6 (0.23: 12.2, 11.2, 4.5); 100 turns 35.3 technologies, 11.3 cities, average size 12.6, no city in disorder (0.23: 33.1, 11.3, 10.9). Gold keeps building up: about 1,889 per civilisation at turn 100 against 612.
- Harness: `EmpireChecks.StageThreeHappiness` (4 base slots, content up to slots, ties are not disorder, disorder stops production, gold and Market income, growth report, entertainer +2 slots, Temple +2 slots, specialists neither content nor unhappy); tax and war-weariness checks now compare content slots. All engine suites and API-double UI harnesses pass outside Unity. Nothing has run in Unity.

## Stage 3 slice 3: Trade and the science rate (save version 11; source written 29 Oct 2026; NOT yet compiled or run in Unity)
- Tiles now yield Food / Production / **Trade** (the third yield used to be gold from gold deposits only). Trade: Ocean, Lake and Coral reef 2; River, Rocky coastline and Mangrove 1; other land 0. A road adds 1 on open flat land (Grassland, Desert, Savanna, Dry steppe; the design's "plains" map onto Savanna and Steppe). A gold deposit adds 2.
- City centre: its own terrain Trade, +1 for the automatic road on open land, plus 2 base Trade (my addition, so every city makes some science and gold).
- **Bridging rule, not in the design:** each citizen adds 2 Trade (`World.CitizenTrade`). Measured outside Unity (6 seeds x 50 turns, three civilisations), design tile Trade alone gave 1.7 technologies and 3 cities per game against 12.2 and 11.2 under the old rules: grassland cities made 1 science, nobody reached Agriculture, so nobody trained Settlers. With 1 Trade per citizen it was 6.6 and 5.3; with 2 it is 13.3 and 11.3. Remove or reduce this once Stage 5 compresses the technology tree to the design's cheaper costs.
- Science rate: 0-60% in steps of 10 (Economy screen, Science -10% / +10%), default 50%. Each city's Trade x rate / 100, rounded down, becomes science and the rest becomes gold, so nothing is lost. The 80% cap after an edict waits for edicts (Stage 5). The old per-population tax income is gone.
- 60% science counts as Low tax, 30% or less as High tax, otherwise Normal (now +1 / -1 content slot; see slice 4).
- Library is now +2 science (was +4) and Market +2 gold (was +3), as in the design. University, Bank and Factory keep their old effects.
- AI moves its science rate between 30% (in deficit) and 60% (comfortable surplus).
- Save version 11 adds `scienceRate`. Version 10 saves migrate Low / Normal / High tax to 60% / 50% / 30%. Earlier versions migrate through 10 as before.
- Measured pacing gap still open: average gold after 50 turns is about 318 per civilisation, against 106 before (partly the cheaper upkeep from slice 2). Expect to tune upkeep or the default rate after playing.
- UI: city screen tiles show F / P / T; the city header and economy report show Trade, Science and Gold; map tooltips show Trade and road Trade. Harness: `EmpireChecks.StageThreeTrade` (terrain and road Trade, centre Trade, bridging rule, rate clamping, the split at every rate, Library, Market, happiness mapping, v10 migration, invalid rates rejected). All engine suites and API-double UI harnesses pass outside Unity. Nothing has run in Unity.

## Stage 3 slice 2: production costs, Settler population and upkeep (source written 29 Oct 2026; NOT yet compiled or run in Unity)
- Unit costs follow CORE-DESIGN-16BIT.md: Warrior 10 (was 18), Worker 20, Spearman 20 (was 24), Archer 20 (was 28), Horseman 25 (was 36), Catapult 40 (was 45), Settler 30 (was 36). Scout, Knight, Rifleman, Medic and Caravan are not in the design table and keep their old costs. Game speed multipliers still apply.
- A Settler now needs city size 2 and removes 1 population when it is trained. The AI already waited for size 2.
- Buildings sit in tiers of 40, 60 and 80 shields. 40: Granary, Library, Walls, Barracks, Gardens, Temple, Harbour. 60: Workshop, Market, Courthouse, Hospital, Aqueduct, Colosseum. 80: University, Bank, Factory, Sewer system. The tier choices are a proposal for Matt to confirm.
- Wonders cost 100 + 50 x era. Until the technology compression (Stage 5) the 14 catalogue eras are folded onto 6 (`1 + era x 6 / 14`), giving Grand Archive 150 (was 150), Sun Gardens 150 (was 140), Merchant Exchange 200 (was 180) and War Academy 250 (was 170).
- Upkeep: each city supports 3 units free, plus the government's existing support; every further unit costs 1 gold (per-unit upkeep of 1-4 is gone). 40-tier buildings and wonders are free; 60 and 80 tier buildings cost 1 gold each (previously every building cost 1, and the Library 1 more). City upkeep (1 + population / 4 + distance) is not in the design and is unchanged.
- No new saved fields, so the save version stays 10. Projects already in progress keep their stored shields and may finish sooner at the lower costs.
- Harness: `EmpireChecks.StageThreeEconomy` (each cost, tiers, wonder formula, Settler size gate and population cost, free unit support, building upkeep). All engine suites and the API-double UI harnesses pass outside Unity. The UI harness stand-ins (`Tests/UnityStubs.cs`) were extended for calls added by the globe, diamond view and victory screen. Nothing has run in Unity.
- Still to align in Stage 3 after slice 3: the happiness model (content and unhappy citizens, disorder), and healing and experience.

## Victory screen, Concord victory and first rules alignment (source written 29 Oct 2026; NOT yet compiled or run in Unity)
- `Victory.cs` / `VictoryUI.cs`: new "Victory" button in the header opens one screen with three bars (Conquest, Transcendence, Concord). Concord is a new win: friendship or alliance with every surviving rival for 20 consecutive turns (a lapsed treaty or an unmet rival resets it). The count is a new saved field `concordTurns` (defaults to 0, so older saves load unchanged).
- Rules alignment from CORE-DESIGN-16BIT.md, first two items only: growth now needs 10 + 4 x population food (was 12 + 6 x population), and buying costs 2 gold per remaining shield, doubled when nothing has been built yet (was 3 per shield). The tax split, upkeep, happiness, experience and cost tables are NOT yet aligned; Stage 3 is partly done.
- These two changes make cities grow faster and buying cheaper once production has started, so early pacing will shift; expect to tune in play.
- Harness: `VictoryChecks` (concord counting and reset, three bars, growth formula) and the rush price check in `EmpireChecks` were updated. Nothing has run in Unity.

## Stage 2: variable civilisation count (source written 29 Oct 2026; NOT yet compiled or run in Unity)
- New games can have 2 to 16 civilisations (slider on the New Game screen). Limit per map size: Tiny 4, Small 6, Medium 8, Large 12, Huge 14, Massive 16. Three civilisations is still the default and keeps the old start positions on flat maps.
- Save version 10 adds `civCount`. All per-civilisation arrays (`nations`, `met`, `war`, `openBorders`, war weariness, diplomacy pairs) are sized from it. Diplomacy pairs are stored in (0,1),(0,2)... order and found by index. The single `rivalWar` flag is replaced by a per-pair `atWar`, so rivals can be at war with some civilisations and at peace with others. Version 9 saves migrate (the old flag is copied onto the rival pair).
- Start sites: sphere worlds pick one site per civilisation on the largest landmass with spacing that shrinks as the count grows; flat maps use farthest-point spacing for counts other than three.
- Diplomacy AI runs for every rival: contact between any two civilisations, proposals, war and peace. The diplomacy screen lists met civilisations in rows of four. Sixteen map colours and fifteen rival names exist.
- Harness: `CivChecks` (array sizes, pair lookup, distinct starts, six turns stay valid, clamping, v9 migration). Only the logic is checked there; nothing has run in Unity. Turn time with many civilisations on large maps is unmeasured.

## Diamond view, procedural pixel art and globe (source written 29 Oct 2026; NOT yet compiled or run in Unity)
- `PixelArt.cs`: procedural 64x32 diamond tiles with 8 px land elevation, cliff skirts, ramp-grouped neighbour blending, animated water, scenery sprites, farms, roads and overlays. Deterministic; no image files needed.
- `IsoRenderer.cs`: diamond renderer (back-to-front), camera in lattice coordinates that wraps east-west on sphere worlds, picking (raised surface first), five zoom steps, selection/destination/stack-label overlay, per-frame paint budget and texture cache.
- The old square renderer is kept; press V or use the "View" button to switch. Diamond is the default.
- WASD / middle-drag pan, wheel and Zoom buttons change diamond zoom. The Known World screen shows a rotating globe on sphere worlds (drag to spin; click land to centre the map).
- Art pass 2 (29 Oct 2026): redone toward the gallery look: saturated deep-blue animated water with ripple dashes and thick shoreline foam, mottled grass with flowers, dense forests of tiered pines and round trees, jagged snow-capped mountains, rocky cliff faces. Resource badges are now drawn after all tiles so they are no longer half covered. Art pass 3: much denser forests (about 24 trees per tile), taller jagged rocky coast with pebbly ground, larger mountains.
- Harness: `PixelChecks` (size, determinism, non-empty, pick round trip). These only prove the maths; nothing here has been compiled or looked at in Unity. Art quality and performance are unverified.

## Performance pass 1 (source written 28 Oct 2026; NOT yet measured in Unity)

Cause found by reading the code (no profiler data yet): every frame the map drew each tile three times, rebuilt a text key and an array for every tile's terrain picture, asked a slow visibility question per tile, and painted any new tile's 64 x 64 picture pixel by pixel in one go. City yields scanned the whole map. Changes:
- Map drawing: pictures are drawn on Repaint events only; the player's visibility is computed once per frame; each tile's remembered view, unit stack and city are looked up once, not per pass; roads use a few strips instead of hundreds of small squares.
- Terrain pictures: flat ground with the same type all round now shares one picture per type (pixel-identical to before). Other tiles are cached with a number key (no text). New tile pictures are built within a 6 ms per-frame budget; tiles still waiting show the plain supplied texture for a moment, then switch. Tiles with no river nearby skip the river search.
- Flicker fix (owner report): the plain-texture placeholder looked different from the finished tile, so tiles flickered and seemed to rearrange. Each tile now keeps showing its previous picture while a new one is built; a tile never drawn before waits as flat ground of its own type (the same picture most finished tiles use). Not yet confirmed in Unity.
- Rules code: city workable tiles, adjacent water, resource checks, territory rebuild and the settler frontier search look only near the cities instead of scanning every tile. Pathfinding uses a heap and reusable arrays (same routes as before). Technology lookups use a dictionary.
- Not done: the Known World screen, AI turn processing and autosave have not been profiled. The 64 x 64 art size is unchanged. The new diamond renderer will replace much of the drawing code.
- Verification: `SpeedChecks()` compares territory, workable tiles, adjacent water and the visibility cache with the plain definitions they replaced, checks routes are valid and repeatable on flat and sphere maps, and times a Massive sphere. It was NOT compiled or run here. No frame times have been measured; Unity feedback is needed.

## Sphere worlds and climate generator (source written 28 Oct 2026; NOT yet tested in Unity)

- Save version is now 9. New field `mapShape`: 0 = flat map with edges (every older save, and the default for `World.New`), 1 = sphere. Version 8 saves load unchanged as flat maps.
- Sphere maps are 2:1: Tiny 48x24, Small 72x36, Medium 96x48, Large 144x72, Huge 192x96, Massive 320x160. The New Game screen has a Flat / Sphere picker (Sphere is the default there).
- On a sphere, columns wrap east-west and leaving the top or bottom row re-enters the same row half a world away. Movement, distance, fog, borders, the settlement adviser and ranged attacks all use the wrapped geometry. `World.Distance` is now an instance method.
- `WorldClimate.cs` generates sphere worlds from 3D noise, temperature and moisture bands, a Whittaker table, rivers that run downhill, lakes, coral, polar ice and coasts. All three civilisations start on the largest landmass.
- Not done: the on-screen map still draws as a flat rectangle and does not scroll seamlessly across the wrap (the diamond renderer will); no globe view; new procedural art.
- Verification: `SphereChecks()` in FoundationChecks.cs covers wrap and pole crossing, distance, walking across the seam and a pole, fog equivalence, shared landmass, land share, biome coherence and v8 migration. It was NOT compiled or run here (no C# compiler in the session). The generator algorithm was only prototyped in Python. Unity results are needed.

## Stage 1: map sizes and save deletion (source written 28 Oct 2026; NOT yet tested in Unity)

- Map size is chosen on the New Game screen: Tiny 32x20, Small 48x30 (default, same as before), Medium 80x50, Large 120x75, Huge 180x110, Massive 320x200. Save version is now 8; version 7 saves load as Small.
- Rivals and starts scale with the map but there are still exactly three civilisations on every size. More civilisations are Stage 2.
- Only on-screen tiles are drawn, fog of war updates only around units and cities, and the terrain-art snapshot refreshes only the visible window on maps over 4,000 tiles. The Known World screen scales to the map; maps over 4,000 tiles draw it as one small texture. There is no separate minimap overlay yet.
- The Load Game screen has a Delete button with a confirmation for every save, including autosaves. Deleting also removes the .bak copy.
- Autosave on maps over 9,000 tiles runs every fifth turn because saves are large.
- Pathfinding is still a brute-force search; its speed on Large, Huge and Massive maps is unmeasured.
- Verification: the pure C# checks were extended (all map sizes, fog equivalence, v7 migration, delete) but could NOT be compiled or run in the session that wrote them; only bracket balance was checked. Compile and Play Mode results from Unity are needed.

See [Diplomacy implementation](DIPLOMACY-STAGE-3.md) and [Play instructions](../START-HERE-DIPLOMACY.md).

Implemented: bilateral relationships for all three civilisation pairs; negotiated timed borders, friendship, defensive alliances, research, trade, peace and border promises; joint war; gold/resource contracts; grievances, denunciation, embargoes and war weariness; AI offers/counteroffers; inbox, acceptance previews, save v7 migration and regression checks.

Not implemented: world congress, espionage, city-states, vassalage, diplomatic victory, city transfers, advanced war objectives or naval systems. Unity playtesting remains outstanding. Existing artwork and terrain are preserved.

## Previous stage retained below

# Settlement strategy — Stage 2

This stage adds gameplay to the existing terrain/city update. Artwork and terrain
rendering are unchanged. No ships or naval gameplay are added.

## What the player can do

Select a Settler and choose **Compare settlement sites**. The adviser lists up to
five reachable, safe suggestions within 12 tiles. It explains estimated output
at three citizens, nearby known resources, early population limit, city upkeep,
travel distance and how many surrounding tiles remain unexplored. Hovering a tile
with a Settler selected also shows settlement benefits or a specific blocker.

**Travel to...** issues ordinary movement orders and returns to the map. It never
founds a player city automatically. Found the city with B or the Found city button.

## Rules and trade-offs

- River city centre: 3 food / 2 production, instead of 2 / 2.
- Hill city centre: 2 food / 3 production, instead of 2 / 2.
- A lake or river on or adjacent to the centre gives an early population limit
  of 8; other sites have 6. Ocean and reef water do not count as fresh water.
- Aqueducts set the cap to 12 and sewers to 20; water bonuses do not stack on top.
- Existing food consumption, happiness, specialists, tile ownership, resource
  connection requirements and upkeep still apply. Nearby resources are potential
  access; they do not become connected automatically when a city is founded.
- Existing cities also receive the derived site bonuses. No existing population,
  terrain, researched technology or orders are deleted, and no city cap is reduced.

Decision: choose food and population capacity, productive terrain, resource access
and defensibility while considering travel and distance upkeep. Better sites may
require longer travel, exploration and roads. A higher cap still requires food and
happiness. These are site-dependent advantages, not free policy bonuses.

## AI and information boundaries

AI settlers score known food, production, resources, fresh water, upkeep and
travel. They keep valid routes, avoid visible military threats and competing
settler destinations, and explore a local frontier when no suitable site is known.
Settler training requires population 2+, positive food, Agriculture and a treasury
reserve, and retains the current four-city target. AI uses the same founding,
movement, production and city bonus rules as the player.

Player suggestions use visible or remembered terrain and ownership, not hidden
live changes. Rival nations have no per-tile memory structures in save v6, so
this planner conservatively uses only their currently visible tiles. The planner
tries the best 24 scored candidates for reachability; it is a bounded heuristic,
not a guarantee of the globally best site. Resource and output estimates omit
future improvements, buildings, specialists and policy modifiers.

## Compatibility and tests

Save schema remains version 6; this stage adds no serialized fields. Existing
movement orders and saves round-trip through the supplementary test harness.
Foundation, Content, Empire, Strategy and new Settlement checks pass under .NET.
Coverage includes site yield/cap rules, cold founding, hidden geography/resources/
foreign cities, sustainable site ranking, stable ties, threats, treasury constraints
and an AI founding a fresh-water colony. Existing campaign simulations also pass.

API-double UI tests cover adviser opening, displayed explanations, travel without
automatic founding, no state mutation by recommendations, and saved travel orders.
Existing UI and renderer harnesses pass. Actual Unity compilation, JsonUtility,
Play Mode layout and frame-time checks remain unverified in this environment.

Next gameplay priorities: richer land-combat decisions and AI, diplomatic
consequences and objectives, and additional victory progress/counterplay.

---

The previous-stage audit and implementation notes follow for history. Current
rules above supersede the earlier description of the base 6/12/20 growth caps.

# Terrain and city strategy — stage 1

## Audit of the supplied graphics-update project

The project has working code for movement orders, fog, cities, separate unit and
building production, improvements, resource networks, research, economy,
diplomacy, trade, combat, AI, conquest/science victory and save version 6.
Foundation, Content and Empire test suites exercise those systems. The supplied
project had no AGENTS.md or Design directory; its START-HERE instructions and
artwork notes were read. Unity target: 6000.3.25f1.

The renderer used straight rectangular crossfades, sampled river tiles without
connections and repeatedly queried world visibility during texture generation.
The city allocator ranked base yields, ignored improvements unlocked by research
while choosing tiles and could select low-food production tiles during famine.
Growth blockers were poorly explained, food could accumulate without a bound at
the cap, and AI buildings were selected in catalog order. AI research selected
the cheapest available technology and workers heavily favoured roads.

The technology catalog has 124 entries but many future unlocks remain design text.
Ships, aircraft, other realms, difficulty presets, additional victory routes and
advanced diplomacy have not been implemented in this stage.

## Implemented: terrain

- Pure C# TerrainPainter samples a shared world-space field. Edge and diagonal
  contributions aggregate repeated biomes correctly, including multi-biome corners.
- Warped boundaries, limited dithering, 5-bit colour channels and intermediate dry
  colours replace straight soft rectangular crossfades.
- Shared water fields shape land banks, shallow water, lake outlines and ocean coast.
- River tiles draw connected channels with rounded bends, junctions and mouths.
  Their movement costs, yields and gameplay terrain types are unchanged.
- TerrainPalette prepares periodic samples from existing textures, keeping their
  orientation and lighting rather than mirroring them. The ocean artwork supplies
  lake interiors; coast artwork is sampled from its land portion so baked shorelines
  do not appear twice. All original PNG files remain unchanged.
- Seeded variations remain stable between frames and save/load.
- A per-draw remembered-terrain snapshot prevents unseen live terrain from
  influencing edges. Unknown neighbours use neutral grass, never their hidden type.
- Cache keys contain seed, coordinates and the complete influencing 5x5 neighbourhood.
  The 2048-entry cache fits the fixed 1440-tile map with headroom for changed edges.
  Textures and source caches are released on world changes and destruction.
- Raised scenery, resources and existing connected roads remain. Unseen terrain
  receives a final opaque mask so raised sprites cannot protrude into unexplored land.
- Terrain Transition Review is an independent Editor diagnostic window with all
  21 terrains, islands, narrow land, bends, junctions and lake/ocean mouths. It uses
  the exact new rasteriser and can export PNG without editing the current world.

## Implemented: city strategy

Decision: choose a city focus, specialist mix and infrastructure appropriate to
local food, production, science and treasury needs.

Connections: population consumes food; specialists replace tile workers;
improvements and research affect usable tile yields; happiness and infrastructure
control growth; buildings incur the existing upkeep; production remains split
between the existing two concurrent production lines.

Trade-offs: automatic workers try to cover food needs before their focus, but
specialists can still cause a shortage. Science focus retains its existing +2
science / up-to-2-production cost. Commerce values gold deposits without a free
gold bonus. Growth focus sacrifices other output for food. Higher caps require
research, production and upkeep. No new free AI yields are added.

- EffectiveTileYield is now shared by allocation, city totals and tile labels.
  Irrigation, chemistry, steam and harbour effects are counted exactly once.
- Workers swap low-food tiles for higher-food alternatives only as necessary to
  cover consumption. Deterministic ties and existing shared-city tile ownership
  are retained. The allocator is a heuristic, not a global optimiser.
- Citizens screen explains food sources/consumption, workers, specialists and
  output. City screen names growth blockers and estimates growth/starvation turns.
- Growth, starvation and newly reached growth blocks have event messages.
- Blocked storage is bounded to the next growth threshold on a turn; granaries
  retain half that threshold after growth. Existing population is not reduced by
  a growth cap. Starvation still reduces population and normalises specialists.
- AI manages its own focus and specialists using the same yield rules, prioritises
  relevant growth/happiness/economic buildings and uses prerequisite-aware research
  scoring toward usable improvements and current city needs.
- AI workers score worked tiles, hunger, resource improvements, connected roads,
  distance, other workers' jobs and visible threats, using normal job restrictions.

## Save and art compatibility

Existing v6 worlds load without regeneration. No new serialized fields are needed;
focus 4 is Commerce. All existing asset bytes/GUIDs, Packages and ProjectSettings
are retained. Original units, cities, resources, theme and gallery remain available.
Back up saves: turn processing now changes stored food and worker assignments.

## Validation

See Documentation/Validation.txt. Actual Unity compilation and Play Mode have not
been run. CPU-rendered comparison uses the supplied artwork at 56 pixels/tile;
it does not include raised sprites or the game UI and is not a Unity screenshot.

## Remaining priorities, in order

1. Unity visual/performance acceptance: play through the diagnostic cases and
   actual campaign fog, inspect overlays and zoom at the user's screen resolution.
   IMGUI scaling remains fractional on some windows; point filtering avoids blur
   but this is not an integer-only pixel-perfect camera. Dense source art can still
   show repetition; shore and relief palettes need further artistic tuning.
2. Coherent new-world geography and stronger settlement-site scoring. Existing
   generated worlds remain unchanged; landform generation is still simple.
3. Extend city roles with site-dependent building choices and full production,
   science, happiness and treasury modifier breakdowns. Current breakdown is most
   detailed for food. Housing remains the existing 6/12/20 population cap system.
4. Land combat: tactical AI, defensive fronts and clearer strategic war objectives.
5. Diplomacy: persistent grievances, treaties and readable rival intentions.
6. Additional victory paths with progress and counterplay. Keep future technology
   unlocks explicitly planned until their complete gameplay and AI support exist.

No claims of full Civilisation VI-equivalent depth or finished balancing are made.

## Roads round farm fields (owner report, 13 Dec 2026, night)

Built, drawing only, no save change. On a farmed hexagon tile that is not a river or town tile the road no longer follows the fixed curve through the middle: it is the cheapest way from side to side over a field in which the solid parts of the farm picture (everything but its lawn) cost far more than any way round (`FarmRoads.cs`). It enters and leaves by the middle of each side, a crossroads sits where the routes meet, a dead end stops at the farm, and flour carts take the same line. Where a picture leaves no gap the shortest crossing is still drawn. Measured in the look test on 7 farm tiles: 40 pixels of farm picture under the road, 596 before. ChatGPT review taken: very dear blocking so a clear way always wins, the crossroads on routed tiles, the picture mask read independently of the one-a-frame tinted copy, the hill farm placement, carts sharing the line, bounded caches. Not done: a priority queue for the search (not needed at this size). Engine checks pass; build and `-lookOnly` 15 of 15 probes pass. Not hand-played.

## Owner's play report, nine points (13 Dec 2026, night)

Built, drawing only, no save change. (1) With the new look nothing is drawn on a town's tile but the town: no trees, resource marker or ruin (the resource is still in the rules and still counts), and a tree of a neighbouring tile that would stand among the houses is left out. (2) Scenery keeps 13 design pixels back from any side the player knows to be water, except mangrove. (3) A gateway in woodland has the new canopy behind it in place of the old cut-out trees. (4) Wasteland has six new pieces (fifth batch). (5) The city screen's land view is drawn in the new look, by rows. (6) The unit card shows the unit's current picture when fortified. (7) Hexagon roads, river roads and farm roads are painted at four times the resolution, softened and smooth-filtered. (8) Grassland and dry steppe ground are mixed further towards a smooth tone. (9) Farm pictures are drawn at 62% of the tile's width (hill farms at half) on the continuous farmland. ChatGPT review taken: one known-town test everywhere so the mist gives nothing away, the old sprite suppressed before the fallback, the next row's ground laid before a row's scenery on the city screen, the farm rectangle shared with the road finder, design-pixel indexing kept for river and ford. Not done: a bound on the road picture cache (pictures are made only for road shapes on screen); tundra, volcano and meadow tufts still use earlier pictures; wasteland ground itself is unchanged. Engine checks pass; build and `-lookOnly` 16 of 16 probes pass (162 pieces pulled back from a shore, 12 left out of a town, 0 pixels of farm picture under a road). Not hand-played.
