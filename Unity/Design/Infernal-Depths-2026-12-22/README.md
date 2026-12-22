# The Infernal Depths, stage one (22 December 2026)

Owner's order: "start constructing a hellish world, fleshing out unique biome tiles. a unique technology tree. unique demonic
wild animals", then "confer with chat gpt, act as a world class game making company".

**What this is.** The third sealed world (realm 3, already called the Infernal Depths, already the home of the ten demon
peoples) now has land, knowledge and wild creatures of its own. **Since the owner said "Add the Depths" (22 Dec) it is in every new game from the menu**
(`World.WorldsInPlay` is `WorldBit(3)`; the other six worlds stay locked), with four demon peoples by default. It is
reached through its gateway by the existing gateway rules. Older saves keep the worlds they were made with. Nothing in
the home world changes. Found while switching it on: the save rules (`DimensionDataValid`) refused a world in which
anyone knew Infernal lore; fixed and now checked.

## Seven biomes

No new kind of land was added to the rules: each biome is one of the existing terrain numbers, with its own name, ground,
scenery and (with the lore below) yields, **in realm 3 only**. Saves, movement, combat and every older rule read the same
numbers as before. Names come from `World.LandName(terrain,x,y)` (`Infernal.LandName`).

| Biome | Rules terrain | Share of the land (10 seeds) | What it is |
|---|---|---|---|
| Cinder plains | 20 dry steppe | 20% | Black ash grass, red shoots, ember cracks. The settling ground; it farms. |
| Bloodroot forest | 1 forest | 17% | Twisted red trunks, crimson crowns. Cover and timber. |
| Brimstone flats | 10 wasteland | 11% | Yellow sulphur shelves and smoking fissures. |
| Obsidian ridges | 2 hills | 14% | Black glass high ground. |
| Soulfen | 9 marsh | 10% | Turquoise pools, pale reeds, old bones. |
| Magma fields | 17 volcano | 12% | Burns land units 2 health on entry and each turn (the existing volcano rule). |
| Hellspire peaks | 5 mountain | 13% | Basalt with glowing vents. Impassable, and the world's rim. |

The mix is made in `Realms.cs` (`RealmTerrain`, case 3; new worlds only). Measured over ten seeds: 45-60% of the land can
be farmed, magma is never more than a fifth, and from the gateway a traveller reaches Cinder plains without crossing magma.

**Look** (`PixelArt.Skin` 2, put on by `SyncLandSkin` while the Depths are on screen; `HellTones`, `Embers` in
`FantasyLand.cs`; `HellLook` in `LookSample.cs`): charcoal, sulphur yellow, glowing turquoise, bone ivory and deep crimson,
on ChatGPT's advice not a uniformly red world. 36 scenery pictures in `Resources/Look` (`hroot`, `hcinder`, `hbrim`, `hfen`
six each; `hglass`, `hpeak`, `hmount` four each), painted with SpriteCook from the game's own trees and mountains as the
style, cut by `cut.ps1`. Hills are the continuous relief every hill is, in black glass tones; **the four `hglass` pictures
are in the project but the game does not draw them yet** (hills have had no stamped pictures since 17 Dec). No ground or
air life is drawn there except volcano smoke. No weather.

## Infernal lore: a tree of twelve discoveries

A fourth family in the local-knowledge model (`AdaptationCatalog.ByFamily[4]`, `Infernal.Family`), shown first on Empire >
Gates and colonies > Local knowledge. It is **not** the home research tree and costs no science: it is learned only in the
Depths, by any people (native or visitor) with a town or a full colony there; nobody is born knowing it. 2 points a turn,
+1 with three towns or a study colony, +1 with six towns, 4 at most (`InfernalLoreRate`). A Scout's foothold teaches
nothing. One discovery is studied at a time; what is learned is kept.

| Tier | Discovery | Points | Needs | Effect in the Depths |
|---|---|---|---|---|
| I Survival | Cinder Husbandry | 8 | Agriculture | +1 food on your Cinder plains |
| | Ashwalking | 8 | Toolmaking | your units lose 1 less health a turn |
| | Sulphur Gathering | 8 | Currency | +1 trade on your Brimstone flats |
| II Exploitation | Bloodroot Cultivation | 14 | Cinder Husbandry; Agriculture, Engineering | +1 food on your Bloodroot forest |
| | Glass Quarrying | 14 | Sulphur Gathering; Bronze Working, Engineering | +1 production on your Obsidian ridges |
| | Basalt Masonry | 14 | Ashwalking; Bronze Working, Feudalism | +1 defence in a town or colony |
| III Mastery | Soulfen Tending | 22 | Bloodroot Cultivation; Mathematics | +1 food on your Soulfen |
| | Obsidian Edges | 22 | Glass Quarrying; Bronze Working, Military Science | +1 attack |
| | Cooled Paths | 22 | Glass Quarrying and Basalt Masonry; Engineering | entering Magma fields no longer burns; standing there still does |
| IV Dominion | Beast Wardens | 32 | Soulfen Tending and Ashwalking; Philosophy | the wild creatures do not attack your units |
| | Living Glass | 32 | Obsidian Edges and Cooled Paths; Industrialisation | +1 production on your Magma fields |
| | Mantle Engineering | 32 | Cooled Paths and Soulfen Tending; Engineering, Industrialisation | Magma fields burn for 1 instead of 2 |

Yield discoveries count on tiles **you own** (`InfernalGround`, called from `TileYield`). A visitor holds colonies there,
and colonies do not work tiles, so for a visitor the yield discoveries matter only once it holds a town in the Depths; the
survival, combat and magma discoveries work for everyone. The native demon peoples still burn on magma like anyone else
(existing rule, left alone).

## Seven wild creatures

Animal kinds 13-19, appended (saved numbers never move). None is stronger than a Warrior (attack and defence at most 2),
none gives a reward for a kill, none enters borders: the owner's standing rules. They live only in the Depths, and the
home world's animals never appear there (`AnimalGround`). Their numbers are separate from the home world's
(`InfernalAnimalLimit`: open land / 60, at least 4), and none appears within 5 tiles of a gateway.

| Kind | Creature | Attack / defence / moves | Lives on | Nature |
|---|---|---|---|---|
| 13 | Ember hare | 0 / 0 / 3 | Cinder plains, Brimstone flats | timid grazer |
| 14 | Ashhorn | 1 / 1 / 2 | Cinder plains, Brimstone flats | grazer |
| 15 | Bloodroot boar | 1 / 2 / 2 | Bloodroot forest | grazer |
| 16 | Cinder hound | 1 / 0 / 3 | Cinder plains, Bloodroot forest | hunter, in pairs |
| 17 | Glassback | 1 / 2 / 1 | Obsidian ridges, Brimstone flats | grazer |
| 18 | Fen maw | 2 / 2 / 1 | Soulfen only | hunter by the water |
| 19 | Furnace cat | 2 / 1 / 3 | ridges, flats, plains | hunter |

Stills `Resources/Sprites/animal-13..19` (SpriteCook, one sheet). **No walking or attack clips**: they glide as stills.

## Lessons from comparable games

- *Age of Wonders: Shadow Magic* (the Shadow World): a second layer is worth visiting when it is hostile first and rich
  later, and when what you learn there is earned there. Hence lore learned only on the spot, survival before yield.
- *Master of Magic* (Myrror through the Towers): a fixed doorway makes the other plane a place with a front door, and its
  special land is the prize. Hence creatures kept back from the gateway and the best yields behind the later tiers.
- Not taken from either: guardian armies on the doorway and loot from lairs (no hunting rewards, owner's rule).

## ChatGPT's part (read-only; its full advice is `CHATGPT-ADVICE.txt`)

Taken: reskin existing terrain numbers and add none; the seven biomes and the five-colour palette; lore as its own branch
of the local-knowledge model, open to natives and visitors alike, with its own points capped at 4; a Scout's foothold not
enough; the seven creatures and their strengths; no hunting rewards; creatures kept from gateways on a budget of their own.

Not taken, or changed: it advised a smaller first stage (three discoveries, two animals) and all twelve and all seven were
built; its fixed limit of 12 creatures became land / 60; four of its discovery names and effects were replaced (Ashwalking,
Basalt Masonry, Cooled Paths, Beast Wardens); its colony supply and self-sufficiency effects and gold funding for lore
are not built.

## Checked

- `InfernalChecks` in `-ruleChecks` (16 sets pass): ten seeds of land (all seven biomes, nothing else, shares, farmable
  land, the gateway's way to the plains, the home world unchanged), lore rate, learning, order of needs, each yield and
  strength effect, magma burns, a save round trip, creatures filling to their limit and staying in their world and on
  their land over 12 turns, Beast Wardens.
- `-hudShot <folder> -infernalOnly`: 20 probes pass in the built game; pictures in `screens/`.
- These are csc-built checks and screenshots of the built game, **not Unity playtesting**. Unity is still signed out, so
  the 43 pictures are also loose files in `ParadigmRealm_Data\Look` and `\Units` of both `BUILDS\0.29`
  (`SpriteSlot` reads a loose `animal-*` from `Units`); after an editor build, delete the loose copies.

## Not built, not measured

- Not hand-played. No whole game has been run with the new land: how the demon peoples'
  towns grow on it, and whether rivals cope with the creatures, is unmeasured. Every number is a first guess.
- Rivals and natives do not choose what lore to study by plan (they take the cheapest open discovery).
- No resources of the Depths' own, no buildings or units from lore, no creature dens, no creature clips, no ambient life.
- `Editor/GraphicsChecks` still counts 13 animal kinds (it could not be compiled here).
- SpriteCook: 108 credits (nine sheets, one repainted), 430 left.
