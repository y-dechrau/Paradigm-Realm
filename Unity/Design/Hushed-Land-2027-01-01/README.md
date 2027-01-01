# The Hushed Land: a continent the old world poisoned (1 Jan 2027)

**Design and pictures only. Nothing of this is in the game.** Every number is a first proposal and waits for the owner.

Owner's words: small radioactive areas near ruins, and in some games "small continents being radioactive and mutated animals and trees dominating them"; then "i think we'll go with the eerie and overgrown feeling. i think some trees should be deadly. i like 'make the mutated continent a rare surprise or a New Game option' please (with the assistance of GPT) design 3 different looking types of biome for this, with 5 different creature types. what do you think the risk/reward would be. please use sprite cook for this".

Picture: `hushed-land.jpg` (screen captures of the SpriteCook pictures; the full files have not been downloaded).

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
