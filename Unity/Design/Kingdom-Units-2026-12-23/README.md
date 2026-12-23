# Five bespoke units for every Earth kingdom (23 Dec 2026)

Owner: "create at 5 bespoke units for every earth kingdom all fully animated", then, on the cost of the art: **"Rules now, art later"**.

**State: the seventy units are in the game's rules (`KingdomUnits.cs`). None has its own picture or clips: each is drawn and
animated as the common unit it replaces. Balance is untested and nothing was hand-played.**

## How it is built

- A kingdom unit **is its common unit** in the save and in every rule that asks a unit type. Its owner's kingdom names it,
  adds its edge and gives it one signature rule (`World.KingdomUnitOf(owner,type)`, `KingdomUnits.Of(civ)`). No unit type
  number is new and the save version is unchanged (`Unit.struck`, `Unit.extraMove` load as 0).
- The unit each kingdom already had (Carrack, Camel Rider, Templar...) is one of its five, unchanged, except that
  **Frostpeak's Crossbow Warden now replaces the Crossbowman, not the Archer** (a Frostpeak Archer in an older save becomes a
  plain Archer).
- Names: `UnitNameFor` / `UnitName`. Strength: `KingdomStrength` (inside `CivStrength`, so previews, rivals and fights agree).
  Other hooks, one for each kind of rule: `KingdomEasyStep` (StepCost), `KingdomStartMoves` (turn reset, kept in
  `Unit.extraMove`, part of `MaxMoves`), `KingdomSight`, `KingdomHeal`, `KingdomNoFortify`, `KingdomAfterShot`,
  `KingdomAfterStrike`, `KingdomStruck` / `KingdomSank` (after a real blow only), `KingdomVeteran`, `KingdomArms`,
  `KingdomRouteGold`, `KingdomSermons`, `KingdomPreachReach`, `KingdomUpkeep` (army line of the budget).
- Shown on Military > Forces (name, strengths, and the rule in the hover) and on New Game ("Own soldiers" and the lore page).
- Checks: `KingdomUnitChecks` (with `-ruleChecks`, 19 sets): the table, and every signature rule on and off.
- **A new kingdom unit needs its row in the table, its case in the hook for its kind of rule, and its check. Its text must
  say only what the code does.**

## Where the build differs from the design below (and why)

- **Movement** is written in the game's points, as the older units' texts are (an open tile costs 2). Every "+1 movement"
  and "+2 movement" of the design is **+2 points: one more step on open ground**.
- **Two names were already soldiers of the orcs and dwarves**: Berserker is **Northmarch Berserker**, Frostpeak's Forge
  Bombard is **Frostpeak Bombard**.
- **Rules that the game could not honour as written** were replaced by one in the same spirit:

| Unit | Design | Built | Why |
|---|---|---|---|
| Marine Crossbowman | no penalty attacking from a ship | +1 attack beside water | the game has no such penalty |
| Well Warden | desert next to an oasis or river | desert beside a river | the game has no oasis |
| Dune Rifleman | desert costs no extra movement | +1 attack on desert | desert already costs none |
| Salt Caravan | desert costs no more than open land | (only the +2 gold for a route) | caravans keep to roads |
| Tonjon Bowman | victim loses 1 health next turn | +1 attack against a wounded unit | no short-lived effects (a turn is many years) |
| Naffatun | town loses 1 defence this turn | +1 attack against a unit in a town | the same |
| Frostpeak Bombard | +1 attack against walled cities | +1 attack against a fortified unit | a siege engine's first shot removes the walls |
| Velite | no damage back from riders | +1 defence when a rider attacks | archers already take no blow back |
| Scorpio Battery | attacks without damage back | +1 attack against a unit outside any town | the same |
| Hemiolia | may attack and still move | attacking alone loses 2 movement, not half | lone attackers already keep half |
| Sofa Rifleman, Northmarch Jaeger | savanna / snow and tundra too | woodland costs no extra movement | savanna and tundra already cost none; ice is deadly to all |
| Grassland Trebuchet | grassland costs no extra | +1 attack on grassland or dry steppe | grassland already costs none |
| Gendarme | costs 1 more | costs a tenth more arms | 1 arms in 110 is nothing |
| Brasswell Musketeer | +1 gold a turn in your borders | costs 1 gold less to keep there | so the budget shows it on the army line |
| Admiralty Fusilier, Dawn Lancer, Gilded Lancer | +1 movement on coast / roads | +2 points on a turn begun there | movement is set once a turn |
| Lantern Fleet Escort | near a friendly port | within two tiles of one of your towns | |
| Crown Convoy Escort | beside a transport | beside one of your Boats or Galleys | |

- Not built: rivals do not plan round these rules (a rival Peltast does not use the movement it keeps after shooting);
  research cards still name the common unit; no pictures or clips.

## ChatGPT's part

It proposed the fifth units and the corrections (`CHATGPT-ADVICE.txt`), and reviewed the code read-only. Taken from the
review: a change of civilisation no longer leaves a unit more movement than its new people allows; a Steppe Carbineer
is truly never fortified (rivals' included); a Privateer is paid for a warship that dies attacking it; the Forces page shows
a unit's real movement; the upkeep pass is skipped for kingdoms without an upkeep rule. Not taken: teaching rivals to use
kept movement after a shot (their behaviour, left for a later order).

## What the art will cost (unchanged)

A still and walk, attack and guard clips are about 65 SpriteCook credits a unit, about 4,500 for seventy; 298 in hand.
Pictures go in `Resources/Visuals/Kingdoms/<kingdom>-<unit>` and are played where the common clips are; until then the
common unit's are used.

---

# The design as proposed (before building)

## Corrections to the November proposals (the newer soldiers make these right)

- Marine Crossbowman (Azure Crown) and Crossbow Warden replace the Crossbowman, not the Archer.
- Forge Bombard replaces the Bombard.
- Teppo Ashigaru (Rising Isles) and Brasswell Musketeer replace the Musketeer.
- Lucienne Cuirassier (Lutetian Empire) and Steppe Carbineer (Steppe Horde) replace the Cavalry.

## The fifth unit of each kingdom

| Kingdom | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Azure Crown | Crown Convoy Escort | Frigate | +1 defence, +1 movement | Gains +1 attack beside a friendly transport. |
| Oasis Sultanate | Astronomer's Battery | Bombard | +1 attack, +1 movement | Sees one tile further on desert. |
| Holy Imperium | Cathedral Bombard | Bombard | +2 attack | Gains +1 defence beside a friendly Priest or Bishop. |
| Sahel Empire | Gold Road Guard | Pikeman | +2 defence | Gains +1 attack beside a friendly Caravan. |
| Hellenic League | Academy Gunners | Bombard | +1 attack, +1 defence | Gains +1 attack from hills. |
| Frostpeak Realm | Ironhold Guard | Infantry | +2 defence | Gains +1 attack against siege units. |
| Aurelian Republic | Consular Cavalry | Cavalry | +1 attack, +1 defence | Gains +1 defence beside friendly infantry. |
| Lutetian Empire | Lucien's Grand Battery | Field Artillery | +2 attack | Gains +1 attack beside friendly cavalry. |
| Rising Isles | Shogun's Horse Guard | Cavalry | +1 attack, +1 movement | Begins service as a veteran. |
| Steppe Horde | Grassland Trebuchet | Trebuchet | +2 movement | Grassland and plains cost no extra movement. |
| Northmarch Kingdom | Jarl's Privateer | Frigate | +1 attack, +1 movement | Gains 5 gold for each enemy warship sunk. |
| Sunspire Emirate | Lantern Fleet Escort | Frigate | +1 defence, +1 movement | Gains +1 attack within two tiles of a friendly port. |
| Lionmarch Kingdom | Lion Banner Pikeman | Pikeman | +1 attack, +1 defence | Gains +1 defence beside a friendly Priest. |
| Zarevan Crown | Peacock Guard | Musketeer | +1 attack, +1 defence | Gains +1 defence on silk or dye tiles. |

## The first four of each kingdom (from the November design, unchanged apart from the corrections above)

### Azure Crown

*sea-kings of harbour towns and merchant fleets.* Sheet: `sheets/000-azure-crown.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Harbour Watch | Spearman | +1 defence | +1 defence more on coast tiles. |
| Classical | Carrack (existing) | Galley | +1 defence, +2 movement | As now (Replaces the Galley). |
| Medieval | Marine Crossbowman | Archer | +1 attack | No penalty when attacking straight from a ship onto land. |
| Industrial | Admiralty Fusilier | Rifleman | +1 attack | +1 movement on any turn it starts on a coast tile. |

### Oasis Sultanate

*desert queens of wells, caravans and astronomers.* Sheet: `sheets/001-oasis-sultanate.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Well Warden | Spearman | +1 defence | +2 defence on a desert tile next to an oasis or river. |
| Classical | Camel Rider (existing) | Horseman | +1 attack, +1 defence | As now (Replaces the Horseman). |
| Medieval | Salt Caravan | Caravan | +1 movement | Desert costs it no more than open land; +2 gold when it founds a route. |
| Industrial | Dune Rifleman | Rifleman | +1 defence | Desert and dunes cost it no extra movement. |

### Holy Imperium

*cathedral empire of pilgrims and heavy cavalry.* Sheet: `sheets/003-holy-imperium.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Pilgrim Militia | Warrior | +1 defence | Heals 1 extra each turn inside your borders. |
| Classical | Cathedral Bishop | Priest | +1 charge | Spreads its faith one tile further. |
| Medieval | Templar (existing) | Knight | +2 defence | As now (Replaces the Knight). |
| Industrial | Imperial Grenadier | Rifleman | +1 attack | +1 attack against units of another faith's civilisation. |

### Sahel Empire

*gold and salt empire of griots, libraries and spearmen.* Sheet: `sheets/004-sahel-empire.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Mandekalu Spearman (existing) | Spearman | +1 attack | As now (Replaces the Spearman). |
| Classical | Tonjon Bowman | Archer | +1 attack | Poisoned arrows: a unit it damages loses 1 more health next turn. |
| Medieval | Farari Horseman | Knight | +1 defence | +1 attack on savanna and grassland. |
| Industrial | Sofa Rifleman | Rifleman | +1 movement | No extra cost to enter savanna or forest. |

### Hellenic League

*free cities of the wine-dark sea: science, diplomacy, steady infantry.* Sheet: `sheets/005-hellenic-league.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Peltast | Archer | +1 movement | Javelins: may move after attacking. |
| Classical | Phalanx (existing) | Spearman | +1 defence | As now (Replaces the Spearman). |
| Medieval | Hemiolia | War Galley | +2 movement | May attack and still move away the same turn. |
| Industrial | Evzone | Rifleman | +1 defence | +1 defence more on hills. |

### Frostpeak Realm

*holds beneath the snow: hills, forges and crossbows.* Sheet: `sheets/007-frostpeak-realm.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Shieldwall Thane | Warrior | +1 defence | +1 defence more on hills and mountains. |
| Classical | Goat Rider | Horseman | +1 defence | Hills cost it no extra movement. |
| Medieval | Crossbow Warden (existing) | Archer | +1 attack, +1 defence | As now (Replaces the Archer). |
| Industrial | Forge Bombard | Catapult | +1 attack | +1 attack more against walled cities. |

### Aurelian Republic

*senate and people of Aurelia: discipline and order.* Sheet: `sheets/008-aurelian-republic.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Velite | Archer | +1 movement | Skirmisher: takes no damage back when it attacks a mounted unit. |
| Classical | Legionary (existing) | Warrior | +1 attack, +1 defence | As now (Replaces the Warrior from the Classical Age). |
| Medieval | Scorpio Battery | Catapult | +1 attack | Ranged bolt thrower: attacks without taking damage back. |
| Industrial | Praetorian Fusilier | Rifleman | +1 defence | +1 defence in or next to your capital. |

### Lutetian Empire

*Emperor Lucien's militaristic horse lords of river-palace cities (no lore yet).* Sheet: `sheets/009-lutetian-empire.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Fleurmont Archer | Archer | +1 attack | +1 attack when next to one of your mounted units. |
| Classical | Lucienne Cuirassier | Horseman | +1 attack | Charge: +1 more attack on the first attack each turn. |
| Medieval | Gendarme | Knight | +1 attack, +1 defence | Costs 1 more to train. |
| Industrial | Grenadier of the Guard | Rifleman | +1 attack | Veteran on training. |

### Rising Isles

*island lords with elite samurai and training halls.* Sheet: `sheets/010-rising-isles.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Yumi Bowman | Archer | +1 attack | +1 attack when attacking from a hill or forest. |
| Classical | Samurai (existing) | Spearman | +2 attack | As now (Replaces the Spearman). |
| Medieval | Atakebune | War Galley | +1 defence | +1 attack against ships next to land. |
| Industrial | Teppo Ashigaru | Rifleman | +1 attack | +1 attack when two or more are on the same tile. |

### Steppe Horde

*riders of the endless grass.* Sheet: `sheets/011-steppe-horde.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Steppe Outrider | Scout | +1 movement | Sees one tile further on grassland and plains. |
| Classical | Keshig (existing) | Horseman | +1 attack, +1 defence | As now (Replaces the Horseman). |
| Medieval | Mangudai | Archer | +2 movement | Mounted archer: may move after attacking. |
| Industrial | Steppe Carbineer | Rifleman | +2 movement | Mounted: cannot fortify. |

### Northmarch Kingdom

*jarls of the cold coasts: raids, longships and feasting halls.* Sheet: `sheets/012-northmarch-kingdom.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Berserker | Warrior | +2 attack, -1 defence | +1 attack more when below half health. |
| Classical | Huscarl | Spearman | +1 attack, +1 defence | Costs 1 gold more upkeep. |
| Medieval | Longship (existing) | War Galley | +1 attack, +2 movement | As now (Replaces the War Galley). |
| Industrial | Northmarch Jaeger | Rifleman | +1 movement | Snow, tundra and forest cost it no extra movement. |

### Sunspire Emirate

*mercantile, scholarly emirate of minarets and lantern souks (no lore yet).* Sheet: `sheets/013-sunspire-emirate.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Sunspire Archer | Archer | +1 attack | +1 defence in desert. |
| Classical | Dawn Lancer | Horseman | +1 attack | +1 movement on roads. |
| Medieval | Naffatun | Catapult | +1 attack | Fire pots: a city it attacks loses 1 more defence this turn. |
| Industrial | Brasswell Musketeer | Rifleman | +1 defence | +1 gold a turn while inside your borders. |

### Lionmarch Kingdom

*spiritual, militaristic kingdom of the lion banner (no lore yet).* Sheet: `sheets/014-lionmarch-kingdom.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Yeoman Militia | Warrior | +1 defence | +1 defence when fortified. |
| Classical | Lionmarch Longbowman | Archer | +1 attack | Volley: +1 attack against mounted units. |
| Medieval | Pride Knight | Knight | +1 attack | +1 attack when attacking from your own territory. |
| Industrial | Redcoat Line | Rifleman | +1 defence | +1 defence when another of your units is beside it. |

### Zarevan Crown

*sun throne of paradise gardens, silk and dye.* Sheet: `sheets/159-zarevan-crown.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Sun Throne Archer | Archer | +1 attack | +1 attack when next to a city with gardens. |
| Classical | Lion Guard (existing) | Spearman | +1 attack, +1 defence | As now (Replaces the Spearman). |
| Medieval | Gilded Lancer | Knight | +1 attack | +1 movement on roads. |
| Industrial | Silk and Dye Caravan | Caravan | +1 movement | +2 gold more from any trade route it founds. |


