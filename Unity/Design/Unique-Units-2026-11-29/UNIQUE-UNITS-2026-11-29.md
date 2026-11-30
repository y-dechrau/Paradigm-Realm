# Unique unit suites, 29 Nov 2026

Owner request, 29 Nov 2026: design a suite of units unique to every civilisation in the game, including the hidden real-world civilisations; make prototypes with the Paradigm Sprite Forge, using the game's sprites as the style template; research other games for what units to make. The owner was asleep and left the decisions to Claude. Everything below is a proposal: **nothing here is in the game's rules yet**, and every number is a first guess.

## What was decided, and why

- **Who gets a suite.** Every playable civilisation: the fantasy kingdoms switched on (0-16, without the Sylvan Court and Crystal Dominion, which the owner set aside), the Zarevan Crown, and the twelve real-world civilisations, 28 in all. The parallel-world peoples (the 10 natives, 40 sealed peoples and 75 species peoples) are AI-only, already draw on their species' own art (`SpeciesPeoples.ArtFile`), and number 125; they are left for a later pass (see the end).
- **Four units each.** Research (below) points to three or four as the sweet spot: enough for a civilisation to feel different in every age, few enough to balance. Each suite keeps the civilisation's existing unique unit and adds three, so that the civilisation has one in each part of the game: the Dawn, the Classical age, the Medieval age and the Industrial age (the ages the game's units span today).
- **Each replaces a common unit**, as in Civilization and Rise of Nations: it is trained instead of that unit, from the same technology, so the rules stay one list and nobody is left without a unit for a role. A replacement is worth about two points over the unit it replaces (+1 attack and +1 defence, or +2 movement, and so on), the size of the existing unique units' edge.
- **Each has one signature rule** besides its numbers, as in Civilization VI and Age of Empires IV, so it plays differently and not just harder: the Peltast may move after attacking, the Treasure Ship earns gold entering foreign waters, the Siege Tower lets others ignore walls. Each rule is short enough to show on a unit card.
- **Mixed roles.** Most units fight, but where it suits a people a suite has a civilian: the Oasis Sultanate's Salt Caravan, the Inca Llama Caravan, the Holy Imperium's Cathedral Bishop, Ethiopia's Tabot Priest. Humankind and Civilization VI both do this.
- **No two civilisations share a unit.** Where a real and a fantasy civilisation draw on the same history, they are kept apart: Greece has the Trireme and Hoplite, the Hellenic League the Hemiolia and Peltast; Rome has the Onager and Equites, the Aurelian Republic the Scorpio Battery and Velite; the Aztecs keep the Eagle Warrior, the Serpent League has the Serpent Fang Warrior; Persia has the Savaran, the Zarevan Crown the Gilded Lancer.
- **Five kingdoms had no lore** (Lutetian Empire, Sunspire Emirate, Lionmarch Kingdom, Jade Dynasty, Serpent League: names, leaders and traits only, no unique unit). Their suites are built from their names, city names and traits, and give each its first unique units.

## Research: how other games do it

- **Civilization (IV to VI)**: one or two unique units per civilisation, each replacing a common unit in its era, with a stat edge and often one special ability. Simple to balance, but a civilisation feels unique only for one age.
- **Humankind**: each culture has an emblematic unit tied to its era, and an empire collects several over a game as it changes culture each era, so its army carries its history ([Humankind wiki: Culture](https://humankind.fandom.com/wiki/Culture), [Era](https://humankind.fandom.com/wiki/Era)). Paradigm Realm keeps one people for the whole game, so a suite spread across the ages gives the same feeling.
- **Rise of Nations**: each nation has several unique units (four to eight) that replace a standard line and are somewhat stronger than it, drawn from history, with later-age units for nations that history cut short ([Wikipedia](https://www.wikipedia.org/wiki/Rise_of_Nations), [Wikibooks: units](https://en.wikibooks.org/wiki/Rise_of_Nations/Units)). Closest to this design.
- **Age of Empires IV**: "semi-symmetrical" civilisations: every civilisation has at least one unique unit filling a common role in a different way, some lack a common unit entirely, and unique technologies change roles ([Age of Empires wiki](https://ageofempires.fandom.com/wiki/Melee_infantry_unit_(Age_of_Empires_IV)), [Tom's Guide preview](https://www.tomsguide.com/news/age-of-empires-iv-preview)). Players there argue three or four unique units a civilisation is the balance sweet spot ([forum](https://forums.ageofempires.com/t/how-should-civilizations-be-designed-by-aoe4/61502.md)).
- **Old World**: two unique units a nation, tied to its identity (Rome's Hastatus and Legionary, Babylon's archers, Assyria's siege) ([Old World wiki: Nations](https://wiki.hoodedhorse.com/Old_World/Nations)).
- **Endless Legend, Heroes of Might and Magic, Warcraft** (other genres): whole rosters differ by faction. Strongest identity, hardest to balance and the most art; a later step if suites prove themselves.

## How the prototypes were made

- The Paradigm Sprite Forge (installed copy, 29 Nov 2026) in its "Painted (like Paradigm Realm)" style, at 128 x 128 like the game's units.
- **Template**: each prototype starts from the game's own sprite of the unit it replaces (`Resources/Visuals/unit-NN`), repainted at strength 0.85. Trials (sheet `trials.png`): at 0.65 the result was the template repainted (a "samurai" stayed a Greek hoplite); at 0.85-0.9 the figure changes while the game's framing, size, three-quarter view and painted-pixel shading carry over; the Forge's pixel style came out blocky, and painting without a template drifted to a realistic look. Units with no fitting template (camels, an elephant, llamas, a mountain goat) were first painted without one; they came out with sand and scenery behind them, so they were painted again from the nearest template (the Horseman, Knight or Caravan) at strength 0.92, which keeps the clean cut-out and lets the animal change.
- Pale and green ground-shadow scraps under the feet and loose specks were cleared after generation (only in the bottom fifth of the figure).
- Known misses, to fix when the art is redrawn: the Obsidian Slinger holds a bow (the Archer template won over "sling"), the Kassite Chariot is a rider rather than a chariot, the Mysorean Rocketeers hold bows (the Archer template again), and several Industrial riflemen share the template's red coat.
- Two attempts per unit; the sheets show both, the chosen one first. These are prototypes: the art for the game should be redrawn or cleaned to the final painted style once the owner chooses the look (see `OWNER-PRIORITIES-2026-11-29.md`).

## Putting it in the game (when approved)

1. `CivEntry` gets a list of unique units (`UniqueUnitDef`: name, base unit, age, attack, defence, moves, rule id, text) in place of the single `Unit` fields; the existing unique unit becomes the first entry, so saves and checks keep working.
2. `World.UniqueUnit(owner, base)` returns the replacement for a common unit from its age; build lists, costs, strengths and names go through it (today `UniqueUnit(owner, type)` answers yes or no for the single unique unit, with its age in `CivEntry.UnitEra`).
3. Signature rules as small hooks in the combat, movement and yield code, each with a check, in the way `CivStrength` handles the unique abilities today.
4. Art in `Resources/Visuals/Unique/<civ>-<unit>` at 128 x 128, drawn through `UnitSprite` like the species art.
5. Rivals use them automatically, since they train through the same build lists.

## The parallel-world peoples (not in this pass)

125 AI-only peoples in the other worlds. They already differ by species art (archer, cavalry and siege per species) and each has a unique unit in its lore. A suite for each would be 375-500 more units. Suggested later approach: one suite per species world (seven), shared by that world's peoples and coloured by people, as Endless Legend does per faction.

## The suites

Each civilisation's sheet (`sheets/`) shows the game sprite used as the template, the chosen prototype and the other attempt. `overview.png` shows every suite at once; `sprites/` holds the chosen prototypes at 128 x 128.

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

### Jade Dynasty

*monumental, scholarly dynasty of jade palaces (no lore yet).* Sheet: `sheets/015-jade-dynasty.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Terracotta Guard | Warrior | +1 defence | +1 defence in or next to a city with a wonder. |
| Classical | Dragon Lancer | Horseman | +1 attack | +1 attack against units on open ground. |
| Medieval | Fire Lance Battery | Catapult | +1 attack | Early gunpowder: +1 attack more against walls. |
| Industrial | Jade Banner Rifleman | Rifleman | +1 defence | +1 defence while fortified. |

### Serpent League

*agrarian, militaristic league of feathered serpents (no lore yet).* Sheet: `sheets/016-serpent-league.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Serpent Fang Warrior | Warrior | +1 attack | +1 attack in jungle and forest. |
| Classical | Obsidian Slinger | Archer | +1 movement | Cheaper: costs a fifth less. |
| Medieval | Feathered Serpent Priest | Priest | +1 charge | +1 faith in a city it starts the turn in. |
| Industrial | Serpent Guard Rifleman | Rifleman | +1 attack | +1 attack in jungle. |

### Zarevan Crown

*sun throne of paradise gardens, silk and dye.* Sheet: `sheets/159-zarevan-crown.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Sun Throne Archer | Archer | +1 attack | +1 attack when next to a city with gardens. |
| Classical | Lion Guard (existing) | Spearman | +1 attack, +1 defence | As now (Replaces the Spearman). |
| Medieval | Gilded Lancer | Knight | +1 attack | +1 movement on roads. |
| Industrial | Silk and Dye Caravan | Caravan | +1 movement | +2 gold more from any trade route it founds. |

### China

*the Middle Kingdom.* Sheet: `sheets/017-china.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Ge Infantry | Warrior | +1 defence | +1 defence against mounted units. |
| Classical | Chu-ko-nu (existing) | Archer | +1 attack | As now (Replaces the Archer: a repeating crossbow). |
| Medieval | Treasure Ship | Galley | +1 defence, +1 movement | +2 gold when it first enters another civilisation's waters. |
| Industrial | Green Standard Rifleman | Rifleman | +1 defence | +1 defence in cities. |

### Egypt

*gift of the Nile.* Sheet: `sheets/018-egypt.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Khopesh Warrior | Warrior | +1 attack | +1 attack on river tiles. |
| Classical | Medjay Archer | Archer | +1 movement | Desert costs it no extra movement. |
| Classical | Maryannu Chariot (existing) | Horseman | +1 attack | As now (Replaces the Horseman). |
| Industrial | Nizami Rifleman | Rifleman | +1 attack | Trains a fifth faster in river cities. |

### Rome

*senate and people of Rome.* Sheet: `sheets/019-rome.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Equites | Horseman | +1 defence | +1 attack when next to a Legion. |
| Classical | Legion (existing) | Spearman | +1 attack, +1 defence | As now (Replaces the Spearman from the Classical Age). |
| Medieval | Onager | Catapult | +1 attack | +1 attack against walled cities. |
| Medieval | Quinquereme | War Galley | +1 defence | Boarding corvus: +1 attack against other ships. |

### Greece

*cradle of democracy.* Sheet: `sheets/020-greece.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Cretan Archer | Archer | +1 attack | +1 attack from hills. |
| Dawn | Hoplite (existing) | Spearman | +2 defence | As now (Replaces the Spearman). |
| Classical | Companion Cavalry | Horseman | +1 attack | +1 attack when attacking a unit already damaged this turn. |
| Classical | Trireme | War Galley | +1 attack | Ram: +1 attack more against ships. |

### Aztec Empire

*people of the sun.* Sheet: `sheets/021-aztec-empire.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Eagle Warrior (existing) | Warrior | +2 attack | As now (Replaces the Warrior). |
| Dawn | Atlatl Thrower | Archer | +1 attack | Cheaper: costs a fifth less. |
| Classical | Cuachic | Spearman | +1 attack, +1 defence | Never retreats: +1 defence when below half health. |
| Classical | Acalli War Canoe | Galley | +1 movement | Lakes and rivers: +1 attack on lake tiles. |

### Inca Empire

*the four parts together.* Sheet: `sheets/022-inca-empire.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Chasqui Runner | Scout | +2 movement | Roads and hills cost it no extra movement. |
| Dawn | Awqa Maceman | Warrior | +1 attack | +1 attack on hills. |
| Classical | Warak'aq (existing) | Archer | +1 attack, +2 movement | As now (Replaces the Archer: slingers). |
| Medieval | Llama Caravan | Caravan | +1 movement | Mountains and hills cost it no extra movement. |

### Maya

*keepers of the long count.* Sheet: `sheets/023-maya.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Holkan (existing) | Spearman | +1 attack, +1 defence | As now (Replaces the Spearman). |
| Dawn | Blowgun Hunter | Archer | +1 movement | Poison: a unit it damages loses 1 more health next turn. |
| Classical | Ah Kin Priest | Priest | +1 charge | +1 science in a city it starts the turn in. |
| Medieval | Trading Canoe | Boat | +1 movement | +1 gold a turn while at sea next to a friendly city. |

### Ethiopia

*land of the highlands.* Sheet: `sheets/024-ethiopia.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Shotel Warrior | Warrior | +1 attack | +1 attack against units with shields (Spearmen). |
| Classical | Chewa Horseman | Horseman | +1 defence | +1 defence on hills. |
| Medieval | Tabot Priest | Priest | +1 charge | Cities it passes through are calmer: +1 content for a turn. |
| Industrial | Mehal Sefari (existing) | Rifleman | +1 defence | As now (Replaces the Rifleman). |

### Arabia

*house of wisdom.* Sheet: `sheets/025-arabia.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Bedouin Camel Archer | Archer | +1 movement | Desert costs it no extra movement. |
| Classical | Dhow | Galley | +1 movement | +1 gold a turn while on a trade route. |
| Medieval | Mamluk (existing) | Knight | +1 attack | As now (Replaces the Knight). |
| Industrial | Desert Rifleman | Rifleman | +1 movement | Desert costs it no extra movement. |

### Persia

*king of kings.* Sheet: `sheets/026-persia.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Immortal (existing) | Spearman | +1 attack, +1 defence | As now (Replaces the Spearman). |
| Classical | Scythed Chariot | Horseman | +2 attack, -1 defence | Loses 1 more health when it attacks. |
| Medieval | Savaran | Knight | +1 defence | +1 attack on open ground. |
| Industrial | Jazayerchi | Rifleman | +1 attack | Long musket: +1 attack when attacking from a hill. |

### India

*empire of dharma.* Sheet: `sheets/027-india.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Magadha Bowman | Archer | +1 attack | +1 attack when fortified. |
| Classical | Maratha Horse | Horseman | +2 movement | Light cavalry: may move after attacking. |
| Medieval | War Elephant (existing) | Knight | +1 attack, +1 defence, -2 movement | As now (Replaces the Knight). |
| Industrial | Mysorean Rocketeers | Catapult | +1 attack | Iron rockets: attacks two tiles away. |

### Babylon

*gate of the gods.* Sheet: `sheets/028-babylon.png`

| Age | Unit | Replaces | Over the common unit | Signature rule |
|---|---|---|---|---|
| Dawn | Composite Bowman | Archer | +1 attack | +1 attack against Warriors and Spearmen. |
| Dawn | Sabum Kibittum (existing) | Spearman | +1 attack | As now (Replaces the Spearman). |
| Classical | Kassite Chariot | Horseman | +1 attack | +1 attack on flat open ground. |
| Medieval | Siege Tower | Catapult | +1 attack | Units attacking a city beside it ignore its walls. |

