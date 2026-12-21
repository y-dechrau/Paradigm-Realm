# Paradigm Realm — Military expansion research and design

**Advisory report for Matt and Claude | 21 December 2026**

## 1. Overall finding

I agree with Matt that the game needs considerably more military variety. The largest opportunity is to give players different reasons to raise different formations throughout the history of their civilisation.

At present, the game can represent an ancient army reasonably well, a medieval army partially, an industrial army through a single infantry formation, and virtually nothing of the military developments that follow.

There is also an opportunity particular to Paradigm Realm. A civilisation that has developed alongside dimensional gateways, encountered other intelligent species and eventually mastered the manipulation of matter should have military possibilities beyond the conventional progression from swords to firearms.

I recommend three layers of military identity.

| Layer | Purpose | Recommended scope |
|---|---|---|
| Common formations | Give every civilisation access to essential military capabilities | 38 soldier types across six ages |
| Species formations | Express differences in physiology, craftsmanship, society and warfare | Four distinctive formations per playable non-human species |
| Civilisation formations | Express the history and traditions of individual peoples | Eventually four per civilisation, including existing uniques |

Most species and civilisation formations should replace common formations. This keeps recruitment understandable while allowing substantial variety between campaigns.

The following is proposed design, with historical and literary inspiration identified separately from invented gameplay.

---

## 2. What the present game is missing

I checked the relevant scripts. Matt's description is substantially accurate.

`World.cs`, lines 142–162, contains sixteen unit types, including eight military formations. The Scout has an attack value but is outside the regular military service system. `Forces.cs`, lines 22–33, confirms that distinction.

Three details particularly influence my recommendations.

- Flight belongs to the **Industrial Age** under the current technology ordering.
- The technology catalogue preserves earlier technologies as minor discoveries associated with larger keystones. These provide numerous opportunities for military development without expanding the main research tree.
- `Forces.cs`, lines 107–123 and 157–158, already provides a refit mechanism. This is an excellent foundation for military progression.

### The missing roles by age

| Age | Principal gaps |
|---|---|
| Dawn | Light infantry, skirmishers, defensive infantry and early maritime warfare |
| Classical | Disciplined heavy infantry, mounted archery, siege assault and differentiated warships |
| Medieval | Professional archers, anti-cavalry formations, improved siege engines and maritime specialisation |
| Industrial | Gunpowder progression, artillery, industrial warships, mobile firearms and early aviation |
| Modern | Mechanised warfare, armour, air defence, advanced naval combat and robotics |
| Dimensional | Exotic materials, warfare across worlds, autonomous formations and advanced protection |

The most important immediate addition is a system of **military roles and counters**. Thirty-eight formations whose only meaningful difference is their attack rating would add considerable work without delivering corresponding strategic depth.

---

## 3. Proposed common military roster

The following roster contains **38 formations**, including all eight existing military types. A star marks an optional formation which could follow the essential expansion.

Ages indicate proposed availability. Existing technology associations should generally be preserved.

| Age | Formation | Principal purpose | Research |
|---|---|---|---|
| Dawn | Warrior | Affordable general infantry | Stone Tools |
| | Slinger | Cheap ranged harassment | Hunting |
| | Archer | Ranged support | Archery |
| | Spearman | Defence against mounted troops | Bronze Working |
| | Horseman | Mobility and pursuit | Horseback |
| | War Canoe ★ | Early coastal combat | Rafting |
| Classical | Swordsman | Assault infantry | Iron |
| | Shield Infantry | Holding ground against missiles | Code of Laws |
| | Horse Archer | Mobile ranged warfare | Horseback + Archery |
| | Battering Ram | Assaulting walls | Construction |
| | Catapult | Siege bombardment | Mathematics |
| | War Galley | Close naval combat | Engineering |
| | Boarding Galley ★ | Attacking transport and missile vessels | Shipbuilding + Engineering |
| Medieval | Pikeman | Advanced cavalry defence | Steel |
| | Crossbowman | Penetrating heavy protection | Machinery |
| | Knight | Heavy mounted assault | Chivalry |
| | Trebuchet | Advanced siege bombardment | Engineering + Invention |
| | Man-at-Arms | Professional heavy infantry | Feudalism |
| | War Carrack ★ | Durable ocean-going warship | Navigation |
| Industrial | Musketeer | Early firearm infantry | Gunpowder |
| | Rifleman | Accurate professional infantry | Rifling |
| | Dragoon ★ | Mobile firearm infantry | Rifling + Horseback |
| | Field Cannon | Bombardment outside sieges | Ballistics |
| | Ironclad | Industrial naval supremacy | Steam + Metallurgy |
| | Fighter Wing | Air interception | Flight |
| | Bomber Wing ★ | Attacking fortified positions | Flight + Ballistics |
| Modern | Mechanised Infantry | Mobile combined-arms warfare | Combined Arms + Computing |
| | Tank | Breaking defensive lines | Combustion + Combined Arms |
| | Anti-Air Battery | Protection against aircraft | Radar |
| | Rocket Artillery | Advanced bombardment | Rocketry |
| | Destroyer | Fleet escort and interception | Computing + Radar |
| | Submarine ★ | Attacking shipping | Stealth |
| | Drone Legion | Autonomous ground warfare | Robotics |
| Dimensional | Matterguard | Advanced protective infantry | Nanotechnology |
| | Phase Lancer | Assault across dimensional boundaries | Spacetime |
| | Plasma Battery | Advanced siege warfare | Fusion |
| | Aether Cruiser | Late naval and gateway defence | Fusion Drive |
| | Ascendant Host ★ | Final advanced formation | Transcendence |

Some proposed technology combinations fall across age boundaries under the present catalogue. Spacetime, for example, is attached to Transcendence. These should be checked against the desired arrival dates before implementation. Earlier access could come through a preceding discovery or a new military application of Quantum Computing.

### Upgrade families

I would organise the Forces screen around these families.

- **Assault infantry:** Warrior → Swordsman → Man-at-Arms → Musketeer → Rifleman → Mechanised Infantry → Matterguard.
- **Defensive infantry:** Spearman → Pikeman → Rifleman.
- **Missile infantry:** Slinger → Archer → Crossbowman → Musketeer.
- **Mounted assault:** Horseman → Knight → Tank → Phase Lancer.
- **Mobile missiles:** Horse Archer → Dragoon → Mechanised Infantry.
- **Siege:** Catapult → Trebuchet → Field Cannon → Rocket Artillery → Plasma Battery.
- **Fleet:** War Canoe → War Galley → War Carrack → Ironclad → Destroyer → Aether Cruiser.

Shield Infantry, Rams, aircraft, submarines and autonomous formations can have specialist recruitment or separate refit routes.

Historical continuity is less important here than preserving the experience of a formation. A knightly order becoming an armoured regiment is a convincing expression of a civilisation surviving thousands of years.

### Historical foundations for these distinctions

**Xenophon, *Anabasis*, III.3–4.** During the Greek retreat, Xenophon identifies the advantage of Rhodian slingers capable of using lead ammunition and organises cavalry to answer enemy harassment. This is an excellent precedent for inexpensive specialists becoming valuable because of an enemy's capabilities. [Text of the Anabasis](https://adfonteslibrary.org/work-xenophon-anabasis)

**Polybius, *Histories*, Book I, especially chapters 20–23.** Rome develops a fleet against an experienced maritime adversary and employs boarding bridges to exploit its infantry strength. This supports separate shipbuilding expertise, naval doctrine and boarding formations. [Polybius, Book I](https://penelope.uchicago.edu/Thayer/E/Roman/Texts/Polybius/1%2A.html)

**Caesar, *Gallic War*, VII.22.** The defenders of Avaricum employ mining expertise and ingenious countermeasures against Roman siege works. This supports specialist engineers and gives technologically accomplished defenders something interesting to do during sieges. [Caesar's account](https://penelope.uchicago.edu/Thayer/E/Roman/Texts/Caesar/Gallic_War/7c%2A.html)

The historical USS *Monitor*, with its steam-operated rotating turret, demonstrates how machinery fundamentally changed naval fighting. An Ironclad deserves a distinctive defensive role beyond improved Galley statistics. [US Naval History and Heritage Command](https://www.history.navy.mil/content/history/museums/nmusn/explore/photography/ships-us/ships-usn-m/uss-monitor-ironclad.html)

Modern combined-arms doctrine likewise emphasises mutually supporting capabilities. I would represent the principle through a few transparent relationships between infantry, armour, artillery and air protection. [US Army engineering and combined-arms doctrine](https://rdl.train.army.mil/catalog-ws/view/100.ATSC/FA642DB2-B516-4330-9EE1-6DD14E9D71E1-1418143315407/atp3_34x22.pdf)

### Keep combat readable

With ten health and deterministic damage, a single additional combat point can be significant. Start with modest conditional bonuses.

- Spears and pikes receive +2 defence against mounted attackers.
- Shield infantry receive +1 defence against ordinary missiles.
- Crossbows receive +1 attack against heavy armour.
- Tanks receive +1 attack on open ground.
- Siege specialists receive their advantage against fortifications.
- Anti-air formations protect their own stack against aircraft.

Display every applicable modifier in the combat forecast. Avoid percentage evasion, random critical hits and numerous overlapping abilities.

For aviation, initially use wings stationed in suitable towns. Give them a permanent operational radius and explicit interception or bombardment orders. This avoids aircraft occupying ordinary land hexes, complicated fuel rules and temporary effects.

---

## 4. Species-specific warfare

The species should possess recognisable military traditions while retaining internal diversity. The existing civilisation descriptions already provide an unusually good foundation for this.

### Elves

I would emphasise skilled observation, coordinated missile warfare, knowledge and waterways. Forest archery alone would overlook much of the society already written for them.

| Formation | Replaces | Distinctive rule |
|---|---|---|
| Boughwatch | Archer | Additional sight in wooded country |
| Veilguard | Shield Infantry | Protects accompanying missile formations |
| Silverwake | War Galley | Improved defence in coastal and inland waters |
| Starglass Company | Anti-Air Battery | Increased detection radius |

**Literary foundations.** In Homer's *Iliad*, Book VIII, Teucer shoots from beneath the protection of Ajax's shield. This provides a particularly attractive model for the Veilguard and the cooperation of different formations within a stack. [Iliad, Book VIII](https://bootthanoo.github.io/iliadodyssey/The%20Iliad/Individual%20Books/theiliad-book-8.pdf#page=10)

The First Branch of the *Mabinogion* describes Pwyll and Arawn exchanging appearances and responsibilities across two realms. Its treatment of knowledge, identity and otherworldly relationships suggests elven institutions trained to recognise unusual travellers and dimensional threats. The Starglass Company is my extrapolation from that idea. [The Mabinogion](https://www.gutenberg.org/files/19976/19976-h/19976-h.htm)

The *Kalevala*, Runos 42–43, describes the removal of the Sampo by sea and the ensuing pursuit. It provides inspiration for enchanted maritime expeditions and the protection of valuable cargo. [Runo 42](https://en.wikisource.org/wiki/Kalevala_%28Kirby_1907%29/Runo_42)

### Orcs

The existing orc societies include gardeners, legal authorities, scholars, smiths and religious orders. Their military traditions should reflect this breadth.

| Formation | Replaces | Distinctive rule |
|---|---|---|
| Oathband | Warrior | Better defence alongside another friendly infantry formation |
| Hornbow Riders | Horse Archer | Improved attack on open ground |
| Breaker Company | Battering Ram | Can also fight effectively in ordinary assaults |
| Scrapplate Column | Tank | Lower arms cost when refitting |

**Foundations.** Herodotus, IV.46, describes the Scythians' combination of mounted archery, mobility and portable possessions. This directly supports the Hornbow Riders and the Emberhoof civilisation's established traditions. [Herodotus IV.46](https://lexundria.com/hdt/4.46/mcly)

In *Beowulf*, Wiglaf stands beside his lord when other retainers withdraw from the dragon. The useful idea is the obligation between companions, represented through the Oathband's formation bonus. This is a literary model for loyalty rather than a claim about historical orc culture. [Beowulf, section XXXVI](https://www.humanities.mcmaster.ca/~beowulf/modern/mod_36.html)

Caesar's account of Gallic improvisation at Avaricum also supports the Breakers and Scrapsmiths. Orcs could be particularly inventive when adapting machinery to practical circumstances.

### Dwarves

Dwarven warfare should reward engineering, preparation, protected positions and the preservation of expensive equipment.

| Formation | Replaces | Distinctive rule |
|---|---|---|
| Vault Shield | Shield Infantry | Improved defence in fortified towns |
| Deep Sappers | Battering Ram | Reduces the defensive benefit of walls |
| Gearbow Company | Crossbowman | Reduced equipment wear |
| Walking Foundry | Drone Legion | Cheaper replacement of losses at industrial towns |

The *Prose Edda*, in *Skáldskaparmál*, recounts the manufacture of extraordinary objects through competitive craftsmanship. The interruption of the smith's bellows affects the resulting hammer. The useful idea is that the circumstances and quality of production matter. [Overview of the smithing episode](https://www.loredex.io/sources/prose-edda-brok)

George MacDonald's *The Princess and the Goblin* (1872) gives mining, underground routes, overheard plans and knowledge of subterranean spaces a central role. It offers more interesting engineering inspiration than simply giving every dwarf an axe. [Original novel](https://www.gutenberg.org/files/34339/34339-h/34339-h.htm)

Deep Sappers also have the direct historical precedent of the miners at Avaricum.

### Individual peoples within those species

I checked the species definitions and would preserve their existing unique formations.

| Civilisation | Existing or proposed development | Inspiration |
|---|---|---|
| Argent Lake League | Keep Swanprow Marine. Add Nine Harbours Boarding Fleet | Polybius's boarding warfare and the *Kalevala* sea pursuit |
| Glowgrove Lyceum | Add Surveyor Archers with additional sight | Xenophon's identification and organisation of specialists |
| Emberhoof Riders | Keep Ember Lancer. Add Nine Banner Horse Archers | Herodotus's Scythian account |
| Slag Field Scrapsmiths | Add Reclaimed Iron Battery with inexpensive refits | Caesar's descriptions of technical adaptation |
| Deepvein Compact | Keep Shaft Guard. Add Lowest Lamp Counterminers | Caesar and MacDonald's mining narratives |
| Cogwrights of Tannik | Add Clockwork Artillery with reduced equipment wear | The Edda's emphasis on skilled manufacture |

These examples build on existing local lore. A civilisation-specific replacement should take precedence over a species replacement occupying the same role. Their bonuses should never accumulate automatically.

### Later species

When their worlds become playable, I would explore the following.

- **Demons — Covenant Guard and Threshold Host.** The otherworldly agreements and exchanged responsibilities of Pwyll and Arawn suggest forces sustained through binding agreements and gateway control.
- **Tree people — Rootwardens and Walking Groves.** In *Macbeth*, Act V, advancing soldiers carry branches to disguise their numbers. Turn that image into living woodland formations with strong forest defence and siege concealment. [Macbeth](https://www.gutenberg.org/cache/epub/1533/pg1533-images.html)
- **Minotaurs — Labyrinth Guard and Gatebreakers.** Ovid's *Metamorphoses*, Book VIII, describes the labyrinth, its confusing construction and the thread used to navigate it. This suggests defenders specialising in complex fortifications. [Ovid, Book VIII](https://classics.mit.edu/Ovid/metam.8.eighth.html)
- **Insects — Burden Columns and Soldier Broods.** Pliny's *Natural History*, XI.36, discusses ants carrying remarkable burdens relative to their size. Cooperative transport and organised labour offer a basis for distinctive military logistics. [Pliny on ants](https://plinys.org/book-11/chapter-36/)

These are original adaptations. The sources provide motifs and observations, rather than ready-made fantasy armies.

---

## 5. How military formations should connect to research

There are several viable approaches.

| Research model | Example | Rules and interface cost |
|---|---|---|
| Ordinary technology | Rifling unlocks Rifleman | Very low |
| Combined discoveries | Horseback and Archery unlock Horse Archer | Low |
| Military traditions | Choose Shield Discipline or Mobile Warfare | Moderate |
| Equipment discoveries | Metallurgy improves existing armour | Low to moderate |
| Religious institutions | A martial doctrine permits Temple Guards | Moderate |
| Foreign knowledge | Encounter enemy machinery to study its design | High |
| Species research | Dwarven engineering develops specialist artillery | Moderate to high |
| Gateway discoveries | Study another world's materials to unlock exotic formations | High |

### My recommendation

Use ordinary and combined technology requirements for approximately eighty per cent of the roster.

Add a small **Military Traditions** section within Statecraft for the remainder. Each tradition should provide a durable strategic preference.

- **Professional Drill** improves disciplined infantry.
- **Mounted Warfare** reduces the arms requirement of cavalry.
- **Siegecraft** improves investment in siege formations.
- **Maritime Warfare** improves naval recruitment.
- **Combined Arms** improves cooperation between specialised modern formations.
- **Dimensional Warfare** unlocks advanced gateway applications.

Traditions could be researched through Statecraft expenditure or military institutions. Changes should represent substantial national commitments, consistent with the game's long turns.

I particularly like a third layer of **equipment discoveries**. Steel, improved ammunition, precision instruments and protective materials could improve existing formations when they next receive equipment or complete a refit.

This gives research continuing value even when players retain their existing armies.

Foreign learning is attractive for a later expansion. Polybius's account of Roman shipbuilding provides an excellent historical foundation. Encountering foreign equipment could unlock a research opportunity or reduce its cost. Players should remain capable of independent discovery.

Species-only technologies should initially appear as alternative applications of ordinary discoveries. This avoids maintaining several independent research trees.

---

## 6. What should be required to raise formations?

The existing Forces and Muster arrangements are sufficiently sophisticated to support considerable expansion.

I would preserve four principal requirements.

1. **Knowledge** determines whether the design is available.
2. **A qualifying town** determines where it can be raised.
3. **Service and specialist support** determine whether the empire can sustain it.
4. **Arms and materials** determine the investment required.

### Suggested construction requirements

These are illustrative balancing proposals. Service values for existing formations should initially remain unchanged.

| Formation | Local requirement | Resources or materials | Service |
|---|---|---|---:|
| Slinger | Any town | Ordinary arms | 1 |
| Shield Infantry | Barracks | Copper | 1 |
| Swordsman | Barracks | Iron | 1 |
| Horse Archer | Barracks | Horse support | 2 |
| Battering Ram | Workshop | 10 timber | 2 |
| Crossbowman | Workshop | Iron | 1 |
| Trebuchet | Workshop | 20 timber | 2 |
| Man-at-Arms | Barracks | Iron | 2 |
| Field Cannon | Workshop | Iron | 2 |
| Ironclad | Harbour and Factory | Iron and 12 timber | 3 |
| Tank | Factory | Iron | 3 |
| Fighter Wing | Factory and airfield | Industrial arms | 3 |
| Drone Legion | Factory and University | Advanced materials | 1 |
| Matterguard | Advanced workshop | Dimensional material | 2 |
| Phase Lancer | Controlled gateway | Dimensional material | 3 |

Airfields and advanced workshops would be new infrastructure. The specific dimensional resources need selecting from the registry after checking their distribution.

### Alternative construction models

**Multiple strategic resources.** Historically convincing and useful for trade, but the current `UnitResource[]` supports one resource per formation. Begin with one strategic resource plus existing material expenditure. Reserve multiple-resource requirements for a handful of advanced formations.

**Elite manpower.** A Barracks or military academy could provide a limited number of elite recruitment places. This would make particular towns strategically valuable. Avoid introducing a second population accounting system. Extend existing local service capacity instead.

**Beasts and breeding grounds.** The horse-pasture system is an excellent precedent for camels, giant birds, unusual mounts and dimensional creatures. A connected breeding site could support a fixed number of formations. Such troops should offer unusual capabilities while ordinary alternatives remain available.

**Terrain and sites.** Coastal towns should raise ships. Mining settlements could train specialist engineers. Gateway settlements could raise dimensional guards. These requirements create meaningful military geography at relatively little interface cost.

**Faith.** Certain patron gods or doctrines could permit sworn guards, temple companies or sacred beast riders. Changing religion should prevent further recruitment while allowing existing veterans to remain.

**Masters and guilds.** A master armourer or military guild could improve initial equipment quality or reduce refit costs. This fits the existing equipment system particularly well. I would introduce it as a town improvement before creating named craftsmen requiring individual management.

**Resource upkeep.** Continuous consumption of every resource by every formation would produce considerable bookkeeping. Prefer permanent capacity requirements for mounts and exotic materials. If supply disappears, suspend recruitment and specialist replacements while leaving existing armies intact.

`MaterialEconomy.cs`, line 31, also confirms that timber expenditure depends on the building-materials setting. New physical material costs must respect that option.

---

## 7. Relationship to the November proposal

I read `Unity/Design/Unique-Units-2026-11-29/UNIQUE-UNITS-2026-11-29.md`.

Its central decisions remain sensible. Preserve existing uniques, use replacements, give each a memorable ability and distribute them through history.

Two circumstances have changed substantially.

First, elves, orcs and dwarves are now playable. The proposal's treatment of these peoples as future AI-only work has been overtaken by development.

Second, the common roster needs extending beyond the Industrial Age. I would reconsider assigning all four civilisation uniques to the first four ages. Some peoples, especially scholarly, industrial or gateway-focused societies, deserve their defining formation considerably later.

I would retain the November research and artwork archive and review its individual proposals against the expanded common roster. There is no reason to discard that work.

---

## 8. Risks and recommended implementation order

### Principal risks

**Artwork.** Thirty additional common formations across four playable species could require 120 new painted sprites before civilisation variants. Three animated actions would expand that to 360 animation sequences. Introduce shared equipment silhouettes, species-specific crews and reusable animation families wherever feasible.

**Balance.** Existing unique-unit bonuses can be powerful under deterministic damage. A special ability should sometimes replace a statistical advantage. Test equal-cost armies and mixed stacks, alongside individual duels.

**Artificial intelligence.** The AI needs to understand roles, availability and enemy composition. A simple initial target would favour infantry, some ranged support, siege equipment when attacking towns, and appropriate counters against observed opponents.

**Save compatibility.** Preserve existing numeric unit identifiers. Append new types, update all parallel arrays and validate saved orders, upgrades, equipment and species replacements. Centralise military role information to avoid multiplying hard-coded type checks.

**Interface.** Show currently useful formations by default. Group by role, provide an obsolete-unit toggle, display replacement lineage and explain blocked recruitment requirements directly on the card.

### Staged delivery

| Stage | Work | Benefit |
|---|---|---|
| 1 | Add Swordsman, Shield Infantry, Horse Archer, Ram, Pikeman, Crossbowman, Field Cannon and Ironclad | Immediate variety throughout existing warfare |
| 2 | Add Musketeer, Tank, Mechanised Infantry, Rocket Artillery, Destroyer and Drone Legion | Restore military progression beyond Rifling |
| 3 | Add two distinctive formations each for elves, orcs and dwarves | Make species selection militarily meaningful |
| 4 | Complete essential rosters, advanced siege warfare and dimensional formations | Support the full technology tree |
| 5 | Introduce aviation, military traditions and optional specialist formations | Greater strategic depth |
| 6 | Expand individual civilisation suites and exotic creatures | Long-term replayability |

Each stage should receive deterministic combat tests, AI recruitment tests, old-save migration checks and actual Unity playtesting before expanding further.

---

## 9. Final recommendation to Matt

The most promising direction is to let each civilisation develop a **military history of its own**.

An elven lake civilisation could begin with archers and marines, develop protected boarding fleets, become a maritime industrial power and eventually specialise in detecting threats across dimensional boundaries.

An orc horse civilisation could develop mounted archery, disciplined cavalry, mobile artillery and finally armoured formations bearing the traditions of its original riding clans.

A dwarven mining civilisation could begin with shaft guards, develop exceptional siege engineering, establish industrial armouries and eventually field autonomous mechanical armies.

Those developments give significance to research, geography, resources, institutions and cultural identity throughout the campaign.

My strongest recommendation is to begin with **eight additional common formations, a handful of understandable combat counters and six species-specific formations**. That would produce a meaningful improvement at manageable development cost and establish the foundation for the larger roster.

### Project references and limits

The principal local references were `World.cs:142–162`, `Forces.cs:16–33,107–123,157–158`, `Muster.cs:32,68–77`, `MaterialEconomy.cs:31–33`, `TechnologyCatalog.cs:5–49`, `SpeciesPeoples.cs:17`, `SpeciesPeoplesElves.cs:9–22`, `SpeciesPeoplesOrcs.cs:9–22`, `SpeciesPeoplesDwarves.cs:9–33`, and the November proposal's opening decisions and suite structure.

I did not independently validate all resource distributions, individual siege calculations, artwork, AI behaviour or save compatibility. The proposed statistics and construction requirements have not been playtested. Historical passages provide inspiration, while the advanced and dimensional formations are original speculative designs.

**Advisory only. No files were changed, built, committed or pushed.**