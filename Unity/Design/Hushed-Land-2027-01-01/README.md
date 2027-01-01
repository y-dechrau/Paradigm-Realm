# The Hushed Land: a continent the old world poisoned (1 Jan 2027)

**In the game since the evening of 1 Jan 2027** (owner: "A & B", with these risk numbers, up to 60 credits; 28 spent). Every number is a first guess; not hand-played. How it was built: last section.

Owner's words: small radioactive areas near ruins, and in some games "small continents being radioactive and mutated animals and trees dominating them"; then "i think we'll go with the eerie and overgrown feeling. i think some trees should be deadly. i like 'make the mutated continent a rare surprise or a New Game option' please (with the assistance of GPT) design 3 different looking types of biome for this, with 5 different creature types. what do you think the risk/reward would be. please use sprite cook for this".

Pictures: `in-the-game.jpg` (from the running game); `hushed-land.jpg` (the first SpriteCook pictures).

## Three lands

| Land | What is seen | Colours |
|---|---|---|
| The Combwood | crooked trees with branches on one side only, hung with ivory needles, all combed one way over dark ferns | `#203538 #38504A #747937 #B29B43 #DED5AE` |
| The White Sea | tall bone-white grass in swells, giant seed heads, lone broad trees | `#EEE5CA #D8C99F #B09A70 #79773D #514638` |
| The Drowned Streets | too-clear petrol-blue water over the plan of a sunken town, black stilt trees, a broken cooling tower | `#194343 #306965 #75A09A #252F29 #909446` |

Kept apart from the Infernal Depths (no red, no fire) and the fantasy world (no mushrooms, purple, crystals or glow). What is left of the old world is stone and concrete only: ChatGPT's pylons, cars and rails were not taken, since nothing stands there that would not last a thousand years.

## Two trees that kill

- **Strangler** (White Sea): hanging roots closed into a cage. A unit that ends its turn under it loses 2 health.
- **Needle pine** (Combwood): all its spears point at one neighbouring tile. Entering that tile costs 2 health, once a turn.

Both are shown in the route preview before the unit moves. The direction of the needle pine needs a clear mark on the ground (the ochre patch).

## Five creatures

| Creature | What it does that no other animal does |
|---|---|
| Blackrunner | never fights; while it circles a unit, beasts come from twice as far. A soldier can spend his move to drive it off. Its reach is shown. |
| Spademouth | comes up beside a unit from up to 3 tiles away, with nothing seen between |
| Steeple heron | strikes across one tile of water |
| Rattlejaw | follows wounded units only |
| Hillback | slow giant; where it walks, the Combwood is easy to cross afterwards |

None is stronger than a Warrior, and none gives a reward for being killed (owner's rule).

## Risk and reward

- **Sick ground** (about nine tenths): 1 health a turn, no healing; it never takes the last point. A unit at 2 health or less cannot go further in, only back towards clean land (against ChatGPT's "immortal scout").
- **Dead ground** (about a tenth, round the old works): 2 a turn, and it can kill.
- **Late protection**, one technology of the Industrial Age: sick ground does no harm, units heal there and towns may be founded; dead ground costs 1 and is never built on. Farms on sick ground give half.
- **What is won:** twice as many works of the old world as elsewhere; surface finds a quarter richer; depths three quarters richer, still behind their own technologies; Heavy Sand, a resource found nowhere else, of use only late.
- **Early** it is a raid: a healthy unit has about four turns in and four back. **Late** it is a colony.
- Biggest danger: the first people there running away with research. The depths stay behind their technologies, and no people begins on or beside it.
- Rivals go only when they have health enough for the way back, and colonise after the protection.

## When it appears

By surprise in one new game in twenty; on New Game: Surprise (default), Always, Never. Never on the Earth map or the fantasy world. Small patches of sick ground by old power stations and some ruins are the same rule on a small scale and could come first.

## ChatGPT

`CHATGPT-design.txt`, `CHATGPT-review.txt`. Taken: the names, the three lands, two trees instead of three (no tree that puts units to sleep: a turn is many years), the five creatures, richer finds (+25%, +75%), Strangler 2 instead of 3, driving off the Blackrunner, the fix for the dying scout, healing under protection. Changed by Claude: no metal in the lands; the Spademouth does not pass "impassable woodland", which the game does not have; the Blackrunner calls beasts, not rival peoples; the Hillback eases the way instead of clearing the wood. To do: make the Rattlejaw's legs easier to tell apart when it is cut for the map.

## SpriteCook

42 credits (six pictures, two of them repaints). Combwood `ca298372-340c-4e08-9599-078e0359c668`, White Sea `6f4cfda5-f0a6-4bb4-810c-0fd0c2f6151f`, Drowned Streets `be1070ed-aed2-45e0-b771-837d14f46521`, creatures `9e18f629-f562-4914-9168-7f0e61e15688`. Not used: `cf55dd39-1c7e-4ac0-802b-555d4b1850fa`, `f4f2f00d-7759-457c-9197-7be11ae55dbc`. The land pictures show a look; the map would need trees, grass and ruins as separate sprites on transparent ground, in the style of the other lands.

## How it was built (1 Jan 2027, evening)

- **Rules** `HushedLand.cs`. `Tile.blight` (0 none, 1 sick, 2 dead) is not saved with the tile but as the short list `World.blightCells`; older saves load without one. **A new way of copying a tile must copy `blight`.** The three lands are terrain 1, 20 and 9 on tiles with blight, named through `World.LandName(terrain,x,y)`: no new terrain number. Mountains stay; hills and rivers there are levelled.
- **Where it lies:** `ChooseHushedLand` takes a whole landmass nobody begins on (about 40 tiles up to a quarter of the land), or raises an island in the widest ocean, taking in the empty islets it touches. `DressHushedLand` deals out the three lands, `SeedHushedLand` its old works, dead ground and Heavy Sand. In fifteen test worlds it was 43 to 137 tiles.
- **Protection:** Chemistry. Heavy Sand (resource 128) is known with Nuclear Fission and gives 3 production and 2 trade to a mine.
- **The trees** follow from the tile's place (`StranglerAt`, `NeedleAim`), so nothing is saved; they go when the tile is worked, owned or has a road.
- **A unit at 2 health or less** may keep to the same distance from clean land or come back, never go deeper (`HushTooWeak`). Dead ground and the strangler can take the last point, the sickness cannot (`HushAfter`).
- **Measured** in six computer-played games of 150 to 220 turns: no fault, every save round trip sound. **But no rival ever settled it**, even when all knew Chemistry from the start: rivals had hardly seen it (none to one tile after 150 turns). They cross the sea only for a Settler with no site at home, to a coast they know within 15 tiles. That is how they treat every far land, so it was left for the owner to decide.
- **Rivals** and the player's own explorers on automatic do not go in before Chemistry. The design had rivals raiding it early "with health enough for the way back"; that is not built.
- **Creatures** are animal kinds 28 to 32, only on this land, with their own limit (`HushedAnimalLimit`, about one to six tiles, at least six), no reward for killing any.
- **Looks** `HushedMap.cs`: four painted grounds (`LandGround` kinds 16 to 19), scenery `Resources/Look/hush-*`, creatures `Sprites/animal-28..32`, `Sprites/res-128`. **All loose in `ParadigmRealm_Data\Look` and `\Units` of both `BUILDS\0.29` until an editor build.** The fan of ochre spears lies on the tile a needle pine points at.
- **New Game:** a row under Climate: Surprise, Always, Never. Development runs never get it by surprise, so that a test does not hang on luck.
- **Checks:** `-ruleChecks <folder> -only hushed`; `-hudShot <folder> -hushedOnly [-hushedSeed n]` (15 probes); `-soak <folder> -soakHushed`.
- **ChatGPT** reviewed code and pictures (`CHATGPT-code-review.txt`, `-look-review`, `-second-review`). Taken: all eight points of the first code review, three of the second; darker torn dead ground, a larger bright fan of spears, a thinner Combwood with smaller trees, more grass and smaller stranglers in the White Sea, more of the drowned town's walls. Not taken: removing the cooling towers (concrete, and the power station is one of the game's old works); square maps (new games have none); a second clearance round islets (sea still lies between).
