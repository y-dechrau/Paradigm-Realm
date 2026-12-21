# More soldiers, and soldiers of each people: research and proposal, 21 Dec 2026

Owner's words, 21 Dec 2026: "i dont think there are enough military unit types in the game. and units that are particular to individual units and races. please carry out a full research investigation with gpt and use early fantasy, fictional and non fictional literature to help. suggest different ways in which these can be tied into research and also what is required to construct them."

**This is a proposal. Nothing here is in the game.** Every number is a first guess. Claude wrote it; ChatGPT (read-only) ran its own investigation from the same brief, and its full answer is in `CHATGPT-INVESTIGATION.md` beside this file. Section 8 says what was taken from it and what was not. Section 9 lists what the owner must decide.

It builds on, and does not replace, `Unity/Design/Unique-Units-2026-11-29` (four units for each human kingdom, also not built).

## 1. What the game has today

| | |
|---|---|
| Soldier types | 8: Warrior, Archer, Spearman, Horseman, Catapult, Knight, Rifleman, War Galley |
| Upgrade lines | Warrior to Spearman to Rifleman; Horseman to Knight. Nothing else upgrades |
| Last new soldier | Rifling (Industrial Age). Flight, Computing, Robotics and the Dimensional Age add none |
| Needs to raise | One technology, sometimes one resource (copper, horses or iron), service points, arms. Horses also limit mounted formations (2 per connected pasture) |
| Each people's own | One unit: a common unit with +1 or +2 on a number. Elves, orcs and dwarves have their own pictures for warrior, scout, archer, cavalry and siege, but the same rules as everyone |

Three things follow. Whole roles are missing (no swordsman, pikeman, crossbow, gunpowder siege, later cavalry, later ships, nothing modern). A long game has stretches of a hundred turns with no new soldier. And an elf army plays exactly like an orc army.

## 2. What the books say an army is made of

The sources agree on a few points that should shape the roster.

**Armies are several arms that beat one another.**
- The *Mahabharata* counts an army (an akshauhini) in fixed shares of four arms: one chariot and one elephant to three horse and five foot. Kautilya's *Arthashastra* keeps the same four arms and says which ground suits each (book 10).
- Polybius (18.28-32) explains why the Roman legion beat the Macedonian phalanx: the pike block cannot be met from the front on level ground, and falls apart on broken ground. That is a terrain rule and an "anti-cavalry, weak on hills" unit in one paragraph.
- Xenophon's *Anabasis* (3.3-3.4): the Ten Thousand are helpless against Persian archers and slingers until they raise two hundred Rhodian slingers, who outrange them. Light missile troops are a role, not a weak archer.
- Herodotus (1.80): Cyrus puts camels in front at Thymbra because horses cannot bear their smell, and the Lydian cavalry is useless. A beast with a special effect on another beast.
- Maurice's *Strategikon* (about AD 600) is built on the mounted lancer-archer, and its book 11 tells the general how each neighbouring people fights (Persians, Avars and "Scythians", Franks and Lombards, Slavs) and how to beat each. This is the best non-fiction model for "units particular to peoples".
- Charles Oman's *Art of War in the Middle Ages* treats the period as a contest of systems: the knight, the English longbow, the Swiss pike, the Hussite war wagon. Froissart's account of Crécy (longbows against Genoese crossbows, then against knights) is the classic scene.

**Good soldiers are scarce and made, not bought.** Vegetius (*De Re Militari*, book 1) says few trained men beat many untrained, and spends a book on choosing and drilling recruits. Machiavelli's *Art of War* wants a citizen militia and distrusts mercenaries. Both support the game's service points and the idea that an elite unit should come from a particular kind of town.

**Beasts and materials are state business.** The *Arthashastra* (book 2) has superintendents of horses, elephants and chariots, and keeps elephant forests as a royal reserve: "a king's victory depends on elephants". The game already has Horses, Camels and Elephants as resources, and Saltpetre, Sulphur, Coal, Oil, Rubber and Uranium waiting for a use.

**Weapons are learned from enemies.** Polybius (1.20-21) says Rome built its first fleet by copying a wrecked Carthaginian quinquereme. Anna Komnene (*Alexiad* 10.8) describes the crossbow as a western weapon unknown to the Greeks. The *Romance of the Three Kingdoms* credits Zhuge Liang with the repeating crossbow, and its southern campaign (ch. 90) has rattan-armoured troops whom nothing can cut, until fire is used. The game already keeps blueprints of technologies in cities, which captors half-learn (`Artifact` in `LivingWorld.cs`): the same idea could carry a unit.

## 3. Proposed common roster

34 soldier types in place of 8: **22 essential**, 12 optional (marked *opt*). Technologies are the game's own; where a unit names a folded technology (iron, steel, gunpowder) it would come with the keystone that holds it unless that minor is active in the tree.

Strength is shown as attack / defence on today's scale, which would have to stretch past 5 for the later ages.

**Foot, hand to hand**

| Unit | Technology | Needs | A/D | Note |
|---|---|---|---|---|
| Warrior | Stone Tools | — | 1/1 | as now |
| Swordsman | Mathematics (iron) | Iron | 3/2 | the missing Classical line soldier |
| Man-at-Arms | Feudalism (steel) | Iron, Barracks | 4/3 | |
| Grenadier *opt* | Military Science | Saltpetre | 5/3 | bonus against towns |

**Foot, against riders**

| Unit | Technology | Needs | A/D | Note |
|---|---|---|---|---|
| Spearman | Bronze Working | Copper | 1/2 | as now; bonus against mounted |
| Pikeman | Feudalism | Iron | 2/4 | Polybius: strong on level ground, no bonus on hills or in woods |
| Musketeer | Military Science (gunpowder) | Saltpetre | 4/4 | pike and shot; lines merge here |
| Rifleman | Rifling | Iron | 5/4 | as now |
| Infantry | Industry | Iron, Coal | 7/6 | |
| Mechanised Infantry | Flight (combined arms) | Oil | 9/8 | moves 6 |
| Drone Infantry *opt* | Robotics | Rare Earth Ore | 11/10 | |

**Missile troops**

| Unit | Technology | Needs | A/D | Note |
|---|---|---|---|---|
| Slinger *opt* | Stone Tools | — | 1/1 | ranged, cheap; Xenophon's Rhodians |
| Archer | Archery | — | 2/1 | as now |
| Crossbowman | Engineering | Iron | 3/2 | ranged; needs no long training, so 1 service point |
| Machine Gun *opt* | Industry | Iron, Coal | 6/7 | defends only; ends cavalry charges |

**Riders**

| Unit | Technology | Needs | A/D | Note |
|---|---|---|---|---|
| Chariot | The Wheel | Horses, Timber | 2/1 | Dawn Age rider; open ground only (Caesar 4.33, the *Iliad*) |
| Horseman | The Wheel (horseback) | Horses | 3/1 | as now |
| Horse Archer *opt* | Archery + The Wheel | Horses | 2/1 | ranged, may move after shooting (Herodotus 4 on the Scythians) |
| Knight | Feudalism (chivalry) | Horses, Iron | 4/2 | as now |
| Lancer | Military Science | Horses | 5/3 | |
| Cavalry | Rifling | Horses | 6/3 | last of the horse |
| Tank | Chemistry (combustion) + Industry | Iron, Oil | 9/7 | replaces both rider lines |
| Modern Armour *opt* | Computing | Oil, Aluminium Ore | 12/10 | |
| War Elephant *opt* | Mathematics | Elephants | 4/3 | frightens horses; slow; any people that holds the resource |
| Camel Rider *opt* | The Wheel | Camels | 2/2 | desert costs nothing; horses fight worse beside it (Herodotus 1.80) |

**Siege**

| Unit | Technology | Needs | A/D | Note |
|---|---|---|---|---|
| Battering Ram *opt* | Bronze Working | Timber | 2/1 | only against walls, must stand beside them |
| Catapult | Mathematics | Iron, Timber | 4/1 | as now |
| Trebuchet | Engineering | Timber | 5/1 | |
| Bombard | Military Science | Saltpetre, Iron | 6/1 | walls count for less |
| Field Artillery | Rifling (ballistics) | Iron | 7/2 | range 2 |
| Rocket Artillery *opt* | Satellites (rocketry) | Oil | 10/3 | range 3 |

**Sea**

| Unit | Technology | Needs | A/D | Note |
|---|---|---|---|---|
| War Galley | Engineering | Timber | 3/2 | as now |
| Frigate | Printing Press (navigation) | Timber, Iron | 5/4 | first true ocean warship |
| Ironclad | Industry (steam) | Iron, Coal | 7/7 | |
| Battleship | Chemistry (combustion) | Iron, Oil | 10/9 | may bombard a coastal town |
| Submarine *opt* | Electricity | Oil | 8/3 | unseen until beside it |

**Air** is left out of the first roster on purpose. Aircraft need a new kind of rule (based in a town, strike within a radius, no tile of their own), which is a project in itself. Suggested later: Fighter and Bomber with Flight.

**Dimensional Age:** one common soldier, the **Gate Warden** (needs Aether Crystals), so the last age has its own. More should wait until the other worlds return.

To make 34 types readable with fixed, no-luck combat, each unit carries at most two plain words from a short list shown on its card: **Ranged**, **Mounted**, **Against mounted**, **Siege**, **Skirmish** (moves after attacking), **Guard** (stronger fortified). The first two exist already.

## 4. Soldiers of each race

The human kingdoms have their suites in the 29 Nov document. This section is the three playable races, then short notes for the four locked worlds.

The principle, from the *Strategikon*: a race should not be "humans with +1". It should **lack** something humans have and **have** something humans lack, so that it fights in its own way. Three or four units each is enough.

### Elves: few, long-trained, at home in woods

Sources.
- The Irish *Cath Maige Tuired* (Second Battle of Moytura): the Tuatha Dé Danann arrive in a mist, fight with druids and craftsmen beside the warriors, and the physician Dian Cécht keeps a well that restores their wounded each night.
- The Welsh *Cad Goddeu* ("Battle of the Trees", Book of Taliesin): Gwydion raises the trees themselves as a host. The first branch of the *Mabinogion* gives Arawn of Annwn his white, red-eared hounds.
- The Prose Edda divides light elves from dark; the Middle English *Sir Orfeo* and the ballad of *Tam Lin* show the fairy king's riding host.
- Lord Dunsany, *The King of Elfland's Daughter* (1924): Elfland is a border that advances and withdraws; its knights do not age. Spenser's *Faerie Queene* has elfin knights.
- Non-fiction for the bow: Gerald of Wales on the archers of Gwent (their arrows pinned a knight's thigh to his saddle through mail), and Froissart on Crécy.

| Unit | In place of | What it does | To raise it |
|---|---|---|---|
| **Greenwood Bow** | Archer | Ranged; +1 in and from woodland; keeps its place in the line to the end of the Medieval Age | A home town with 3 or more woodland tiles; Hardwood halves the arms cost |
| **Stag Rider** | Horseman, Knight | Woodland costs it no extra movement; weaker than a Knight on open ground | Deer in place of Horses: elves need no pasture |
| **Wild Hunt** | none (new) | Riders and hounds: sees two tiles, strikes first against a damaged unit | Promoted from a Veteran Stag Rider; one per three towns |
| **Mist-Singer** | Medic | Support: the stack it stands with heals 1 extra a turn in its own land and is not seen from more than one tile away | Gardens and a Shrine in the home town; paid partly in faith |

What they lack: no Battering Ram, Bombard or Machine Gun. Elf formations cost **one more service point** (a long-lived people has few to spare) and arrive Veteran. So an elf army is small, hard to replace and deadly in woods.

### Orcs: many, cheap, proved in battle

A caution on sources: the war-orc is a twentieth-century invention. Before it there is the word (*orcneas* among the monsters of *Beowulf*, line 112), the man-eating *orco* of Ariosto's *Orlando Furioso* (canto 17), and the tunnelling goblins of George MacDonald's *The Princess and the Goblin* (1872). So the orc roster leans on myth and on history's "outsider" hosts, and on what this game's own orc peoples already are (ring fighters, spirit drummers, scrap smiths, ember farmers).

- Snorri's *Ynglinga saga* (ch. 6): Odin's men "went without mail and were mad as dogs or wolves, bit their shields". The berserker.
- The Prose Edda (*Gylfaginning* 49): the giantess Hyrrokkin arrives riding a wolf with vipers for reins. The oldest wolf-rider in print.
- Tacitus, *Germania* (ch. 6-14): the war band sworn to its chief, the wedge, the war chant. Polybius (2.28-29) on the Gaesatae, who fought naked in the front rank at Telamon.
- Single combat between champions decides wars in the *Iliad*, in the Irish *Táin* and in the *Shahnameh* (Rustam). The game's orcs already have a Ring Champion.
- Robert E. Howard's Picts and Cimmerians for the tone: proud, clever, not stupid.

| Unit | In place of | What it does | To raise it |
|---|---|---|---|
| **Warband** | Warrior, Swordsman | 1 attack more when two or more share its tile; poor defence | Half the service cost (rounded up); no building |
| **Wolf Rider** | Horseman | Skirmish; fast in hills and forest; weak against spears | A Kennel (new building, needs Hides or Wild Game near); no Horses |
| **Berserker** | none (new) | +2 attack below half health; cannot fortify; no armour, so no iron | Promoted from a Warband that has won 3 fights |
| **Ring Champion** | Man-at-Arms | Elite; once in a siege may challenge the best defender alone | Colosseum (the orcs' Ring) in the home town; one per town |
| **War Drummer** | Medic | Support: the stack loses no strength when below half health | Temple or Shrine |

What they lack: Crossbowman and Field Artillery come one age late (they throw scrap instead: the existing Scrap Thrower keeps the Catapult's place longer). An orc army is large, cheap, and gets better only by fighting.

### Dwarves: armour, engines and the ground itself

Sources.
- The Eddas: the *Völuspá* lists the dwarves; in *Skáldskaparmál* the sons of Ivaldi and the brothers Brokk and Sindri forge the gods' best weapons (the spear Gungnir, the hammer Mjölnir, the ship Skíðblaðnir). The makers, not the wielders.
- The *Nibelungenlied*: the dwarf Alberich guards the hoard with a cloak of invisibility and loses it to Siegfried.
- Non-fiction on their trades: Agricola, *De Re Metallica* (1556) on mines, pumps and ore; Biringuccio, *Pirotechnia* (1540) on casting guns; Vegetius (book 4) on mining under walls.
- Non-fiction for how short, heavy foot beat cavalry: the shield wall in *The Battle of Maldon*; Oman and Delbrück on the Swiss pike square and on Jan Žižka's Hussite war wagons, which broke knights from behind a wall of carts with handguns.

| Unit | In place of | What it does | To raise it |
|---|---|---|---|
| **Hearthguard** | Swordsman, Man-at-Arms | +2 defence, Guard; moves 3 | Iron and a Workshop in the home town |
| **Sapper** | Battering Ram | After 3 turns beside a town its walls count for nothing | A home town with a mine in its land |
| **War Wagon** | Horseman, Knight | A moving fort: Guard, Against mounted, carries a ranged attack; slow | Timber and Iron, no Horses: dwarves field no cavalry |
| **Forge Bombard** | Bombard | Arrives one age early (with Engineering) | Sulphur or Saltpetre; Workshop |
| **Runesmith** | Medic | Support: mends the gear of its stack (the game's gear wear) and raises its quality one step | Promoted from a town with Workshop and University |

What they lack: every mounted unit and the Horse Archer. Dwarf soldiers move slower. A dwarf army is slow, costly in iron, and the best there is at taking and holding towns.

### For later: the locked worlds

| Race | Sources | Direction |
|---|---|---|
| Demons | Milton, *Paradise Lost* book 6: the rebel angels drill in ordered legions and **invent cannon**; Dante's Malebranche (*Inferno* 21-22) | Disciplined, gunpowder early, paid for in faith |
| Tree people | *Cad Goddeu*; Birnam Wood in *Macbeth*; Ovid's dryads | Soldiers grown on woodland tiles over many turns, not raised; cannot leave land for long |
| Minotaurs | Plutarch, *Life of Theseus*; Ovid, *Metamorphoses* 8; Minoan bull-leaping art | Few very strong shock troops; a Labyrinth that guards the capital |
| Insects | Ovid's Myrmidons, men made from ants (*Metamorphoses* 7); H. G. Wells, "The Empire of the Ants" (1905) and the castes of his Selenites; Maeterlinck, *The Life of the White Ant* | Castes in place of units: workers that fight, soldiers hatched in batches, no upkeep in gold but in food |

## 5. Ways to tie soldiers to research

Seven ways. They can be mixed.

| | Model | How it works | Cost to build | View |
|---|---|---|---|---|
| A | **Technology gate** (today) | A unit needs one technology | None: it is the rule now | Keep as the base. The tree already has iron, steel, gunpowder, ballistics, combustion, combined arms, rocketry and more with no soldier attached |
| B | **Equipment research** | Some technologies do not give a unit but improve a line already in the field (stirrups: riders +1; drill: muskets +1 defence), delivered through the existing Refit order | Small: Refit and gear quality exist | **Recommended.** Fills the long gaps cheaply and needs no new pictures |
| C | **Two keys** | A technology shows the unit; a second thing (a building, or a number of fights won) lets you raise it | Small | Good for elites only |
| D | **Learned from others** | Fight a foreign unit several times, capture a town holding its blueprint, or sign a pact with a "military mission" clause, and you may raise your own (weaker) version | Medium: blueprints exist; needs counters and Court wording | **Recommended as flavour.** It is Polybius's quinquereme, and gives war and diplomacy a new prize |
| E | **Race lore** | Each race has three or four technologies of its own in the tree (Greenlore, Deep Forging, Law of the Ring) in place of ones it lacks | Medium: tree, icons, AI weights | **Recommended for races**, a few each |
| F | **Faith and patrons** | Holy orders need a faith institution level or a patron god's favour | Small to medium | Later; suits the Templar and Mist-Singer |
| G | **A tradition tree** | A separate "Art of War" page like the Faith Tree, fed by battles and Barracks, teaching shield wall, combined arms, siegecraft | Large: a new screen and currency | Not now. It is a third research screen, against the owner's rule of clarity first |

**Recommendation: A + B as the base, E for the races, D as the first extra.**

## 6. What it takes to raise them

These all sit on top of Forces and Muster (service points, arms, a home town for each formation). None replaces them.

| | Requirement | How it works | Cost to build | View |
|---|---|---|---|---|
| 1 | **Resources** | Up to two per unit in place of one (Bombard: Iron and Saltpetre). Choice to make: hard lock, or "without it, half as much again in arms" | Small | **Recommended**, with the softer rule for the second resource so nobody is locked out by the map |
| 2 | **A building in the home town** | Barracks for drilled foot, a new **Stable** for riders, Workshop for siege, Harbour for warships, Factory for machines, Temple for holy orders | Small; one new building and icon | **Recommended.** It makes "where do my knights come from" a real choice, and Muster already records the home town |
| 3 | **Beasts** | The horse rule made general: each connected source of Horses, Camels, Elephants (and Deer for elves, a Kennel for orcs) keeps so many formations | Small: the rule exists for horses | **Recommended** |
| 4 | **The home town's land** | A formation takes one word from where it was raised: hill town, hill-fighter; coastal town, marines; woodland town, rangers | Small | **Recommended.** Cheap, needs no pictures, and gives every town a character |
| 5 | **Promotion, not purchase** | Elites (Wild Hunt, Berserker, Guards) are a refit of a Veteran formation, never raised new | Small: ranks and Refit exist | **Recommended for elites.** It is Vegetius: good soldiers are made |
| 6 | **Timber, stone, arms** | Engines and ships draw timber (today), heavier units more arms | None to small | Keep |
| 7 | **Faith** | Holy orders paid from the town's faith, as faith buildings are | Small | With model F, later |
| 8 | **Upkeep in kind** | A unit whose resource is lost is not disbanded but under-supplied: 1 attack less until it is restored | Small | **Recommended** over disbanding; the game's rule is that limits never delete units |
| 9 | **Mercenaries for gold** | Hire a formation outright, high upkeep, may desert | Medium | Later; Statecraft's notes already plan it |

## 7. Risks and a staged plan

- **Pictures are the real cost.** Each new soldier needs a painted 128 x 128 picture and, to match the others, walk, attack and guard clips. On 19 Dec 48 clips cost 960 SpriteCook credits, and 814 credits were left. 26 new common soldiers with three clips each is about 1,600 credits for the human kingdoms alone, and the same again for each race that is to look different. The roster must be staged by what can be painted.
- **Balance.** Fixed combat makes every point of attack matter. More types need the wider scale and a measured pass with the automated games (only when the owner asks for them).
- **Rivals.** They choose soldiers by strength and cost today (`ForcesAI`, `CityCare`). They must learn roles, or they will raise one type only: the 12 Dec playtest already found archers dominating rival armies.
- **Saves.** Unit numbers are saved, so new types must be appended after Priest (15), never inserted. The tables are plain arrays and can take it.
- **Clutter.** 34 soldiers on the Forces page needs lines that fold: only the newest of each line shown, older ones under "earlier".

**Stages**

1. **Fill the worst holes** (rules, 8 pictures): Swordsman, Pikeman, Crossbowman, Trebuchet, Musketeer, Bombard, Cavalry, Frigate. Two-resource rule, Stable, the six card words, full upgrade lines.
2. **Give the races their own way to fight** (rules, about 12 pictures): the three tables in section 4, beasts, promotion of elites, what each race lacks.
3. **Ties that need no pictures:** equipment research (B), home-town words (4), upkeep in kind (8).
4. **After Rifling:** Infantry, Field Artillery, Tank, Ironclad, Battleship, then the optional ones.
5. **Later:** learned from others (D), race lore technologies (E), aircraft, the locked worlds, the human kingdoms' suites of 29 Nov.

Stage 3 could come first if the owner would rather see a change before any painting is paid for.

## 8. Working with ChatGPT

See `CHATGPT-INVESTIGATION.md` for its answer in full.

ChatGPT read the code and the 29 Nov proposal, looked its sources up online, and proposed a 38-unit roster with four units for each race. The two investigations agree on the main lines: roles and counters before numbers, replacements not additions, the Refit order as the way research reaches soldiers already in the field, beasts as the horse rule made general, towns as where soldiers come from, and the first step being about eight common soldiers.

**Taken from ChatGPT**
- **A people's own unit beats its race's unit** for the same place in the line, and their bonuses never add together.
- **Unique units need not all come early.** The 29 Nov suites put all four in the first four ages; a scholarly or industrial people may deserve its defining soldier later.
- **Timber and stone costs must follow the materials setting** (`MaterialEconomy.cs`): a game without building materials must not ask for them.
- **Aircraft as wings based in a town** with a fixed radius and standing orders, when they are built at all.
- **Race research as other uses of ordinary technologies first**, so there is one tree to keep. (The owner has since asked for a fantasy research tree of its own; see `Unity/Design/Fantasy-Research-2026-12-21`.)
- **Its sources**, which add to section 2: Teucer shooting from behind Ajax's shield (*Iliad* 8) for a shield unit that covers archers; the miners of Avaricum (Caesar 7.22) for sappers; Polybius 1.22 on the boarding bridge; Pliny (11.36) on ants.
- **A check on my own bias.** It points out that this game's orcs are gardeners, judges, scholars and monks as well as fighters, and its elves are lake traders and scholars as well as foresters. Section 4's orc table leans on the war-band. Its alternatives (Oathband: stronger beside another formation; Hornbow Riders after Herodotus's Scythians; Veilguard shielding archers; Silverwake lake warship) fit the written peoples better in places and should be weighed against mine unit by unit.

**Not taken, and why**
- **Shield Infantry as a common unit.** It makes a third foot line beside sword and spear; the Spearman's Guard word does that work. Kept as a race unit (elf Veilguard, dwarf Vault Shield).
- **Military Traditions under Statecraft** (Professional Drill, Mounted Warfare and so on). It is a fair idea and smaller than a whole new tree, but it is still a new set of choices on a screen that is three weeks old. Left as model G, for the owner.
- **No penalty when a resource is lost.** ChatGPT would only stop new raising. I keep the proposal of 1 attack less while under-supplied: without any cost, a resource is needed only on the day a unit is raised.
- **Dimensional soldiers now** (Matterguard, Phase Lancer, Plasma Battery, Aether Cruiser, Ascendant Host). Five late units no one can test while the other worlds are locked; one Gate Warden is enough for now.
- **Some of its citations are loose.** The Mabinogion passage does not support a "Starglass" anti-aircraft company, as it says itself; its *Prose Edda* link is to a summary site, not the text. The table in section 4 keeps to passages I am sure of.

**For the owner to weigh:** whether orcs and elves should fight as the old tales suggest (section 4) or as this game's own written peoples suggest (ChatGPT's tables). They can be mixed.

## 9. For the owner to decide

1. Is 34 about the right size, or should the first step be the 8 of stage 1 only?
2. May a race **lack** units (dwarves with no cavalry, elves with no gunpowder siege)? It is what makes them different, but some players dislike being denied a unit.
3. Second resource: hard lock, or dearer without it?
4. Orc Wolf Riders: a Kennel building, or tied to the wild wolf dens on the map? (You said no to hunting rewards on 12 Dec, so the proposal uses a Kennel.)
5. Spend SpriteCook credits on new soldiers now, or do stage 3 first, which needs none?
6. Aircraft: wanted at all?
