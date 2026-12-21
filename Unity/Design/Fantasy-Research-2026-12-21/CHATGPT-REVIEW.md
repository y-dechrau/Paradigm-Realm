# Fantasy research tree — second assistant’s review

## 1. Recommendation

**Keep the existing 101 technologies, prerequisites, costs and effects for the first implementation. Give the fantasy world an entirely original intellectual and magical history.**

I think this is a reasonable interpretation of Matt’s request, particularly given the precedent established by the fantasy terrain. However, I would take the creative transformation further than the current draft does.

A player should feel that the elves, dwarves and orcs discovered their own ways of understanding the universe. There should be occasions when the player recognises the equivalent Earth technology only by reading its benefits.

The first three ages largely achieve this. The last three occasionally read like a history of Earth written by someone unfamiliar with modern terminology.

### What I would change mechanically

Nothing initially. Subsequently, I would consider three additions for Matt’s approval.

| Possible addition | Benefit | Implementation cost |
|---|---|---|
| Alternative fantasy prerequisites | Gives magic its own historical development | Moderate. Check research queues, rival choices, prerequisites, era progression and existing saves. |
| Fantasy resource bonuses to selected discoveries | Connects research to exploration and settlement | Moderate. Requires resource availability checks, AI valuation and balance testing. |
| Distinct research specialities for each people | Makes playing each civilisation more distinctive | Higher. Requires civilisation balance, rival behaviour, diplomacy and potentially save changes. |

I would keep every discovery available to everybody. **Credit should record who pioneered a discovery.** It should carry no ownership restriction.

The first implementation can therefore deliver the entire requested tree without introducing three separate research systems.

## 2. Code review and integration risks

All file references below are relative to `Unity/Assets/Scripts/`.

### The catalogue approach is sound, with qualifications

`TechnologyCatalog.cs:10,67–81` establishes the numerical catalogue and the lookup of current and folded technology IDs. `World.cs:168` contains:

```csharp
public static readonly string[] TechNames=TechnologyCatalog.Names;
```

This is important. `World.TechNames` holds a reference to the original array. Updating its individual entries will propagate correctly. Replacing the array would leave existing references pointing at the original.

I found no gameplay lookup that requires a displayed technology name to identify a discovery. The ID mapping should remain untouched.

I recommend:

- Preserve independent copies of the original Earth names, descriptions and era names after catalogue initialisation has finished.
- Define fantasy entries by stable technology ID.
- Restore the original arrays before applying either presentation.
- Validate that all 101 active entries have complete fantasy content.
- Preserve the remaining 79 catalogue positions, including retired technologies.
- Keep the people credits in a separate indexed array.

`FantasyLand.cs:16,70–74` and `RealmGame.cs:45` provide a sensible switching point. Beware the early return in `SyncLandSkin()`. Research presentation must be initialised correctly even when the terrain skin already has the desired value.

A global mutable catalogue also assumes one world is being presented at a time. This is consistent with the present land approach, although a future comparison screen or simultaneous simulation of multiple worlds could expose the wrong names.

### One important correction to the supplied tree

**Sailing has already moved into the first age.**

`TechnologyCatalog.cs:73–79` overrides its original definition. It requires Stone Tools and costs 40. `ContentChecks.cs:100` explicitly verifies this.

Consequently, The Swan Prow belongs in the Waking Age. It requires Flint and Bone. Ram and Oar-Bank remains in the Rune Age.

The declared age sizes in `MinorTechnologies.cs:33` predate that adjustment. Generate the artwork manifests and credit totals using the active technologies’ actual `Eras` values.

### Player-facing text requiring attention

I found the following definite examples.

| File and line | Problem |
|---|---|
| `Tutorial.cs:73` | Faith lesson explicitly mentions Mysticism. |
| `FaithUI.cs:26` | Instructions for founding a faith mention Mysticism. |
| `FaithWorld.cs:334` | Same problem in faith guidance. |
| `ReligionUI.cs:31` | Founding explanation contains Mysticism. |
| `Religion.cs:80` | Hard-coded “Requires Mysticism.” |
| `Priests.cs:14` | Priest purchase requirements. |
| `Realms.cs:87` | Gateway ritual requirements. |
| `World.cs:764` | Worker instructions explicitly name The Wheel, Stone Tools, Agriculture, Mining and Engineering. |
| `SiteCompetition.cs:45,95` | Resource camp requirements mention Mining and Stone Tools. |
| `Civilisations.cs:32` | Explicit reference to Transcendence stages. |
| `DiplomacyMemory.cs:18` | Explicit Transcendence victory terminology. |

Introduce a small shared display-name helper that accepts an ID and resolves folded technologies too. For example, `mining` should display Hearth-Bronze.

Most existing requirements already follow the correct approach. See `Forces.cs:89,111`, `Adaptation.cs:78`, `GateExpedition.cs:79` and `TechTreeScreen.cs:105`.

There are three further details worth checking:

- `TechTreeScreen.cs:197` uses the first sentence of keystone descriptions. Put the most informative sentence first.
- `TechInfoUI.cs:55` removes text following `" Includes "`. Avoid accidentally using that exact separator in fantasy prose.
- `TechTreeScreen.cs:127` removes `" Age"` from most era tabs. Your proposed age names work with this.

### Pictures, saves and automated checks

`ContentUI.cs:34–40` loads the painted picture and supplies the existing procedural fallback. `UiArt.cs:17` caches textures by string path, including failed lookups.

Use distinct `TechFantasy/tech-<id>` paths. Ensure the loose-file fallback runs before a missing texture becomes permanently cached. A missing fantasy picture should be reported during validation.

`FoundationUI.cs:84` serialises the world through `JsonUtility`. Keeping numerical research state unchanged gives no apparent reason for a new save format. Previously recorded announcements containing Earth names may remain in historical text. `Ages.cs:23,30` and `EmpireSystems.cs:44` illustrate where such strings are constructed.

`ContentChecks.cs:101,142,145` contains exact Earth-name expectations. Run these with Earth presentation explicitly selected, then add equivalent fantasy assertions and an Earth → Fantasy → Earth restoration test.

I would also test switching between old saves, starting a second campaign, researching a folded technology, opening the faith screen, and viewing rival technology purchases.

## 3. Review of the 101 names and descriptions

The following are the names I would change after reviewing the complete list. Unlisted names can reasonably stand.

| Current name | Suggested replacement | Reason |
|---|---|---|
| The Bent Bough | **Greenwood Archery** | Could otherwise mean an ordinary branch. |
| Feather and Thorn | **Thorn Fletching** | Distinguishes arrow-making from archery. |
| Red Ore Smelting | **Copperfire** | Shorter and more distinctive. |
| The Long Thought | **The Wisdom Circles** | Gives philosophy an identifiable institution. |
| Ram and Oar-Bank | **Ironbeak Galleys** | Stronger naval silhouette and identity. |
| The Great Works | **Vault Engineering** | Less generic and distinct from the foundries. |
| Hold-Keeps | **Mountain Citadels** | Avoids two near-synonyms. |
| Thunder Powder | **Thunder Legions** | Better represents the melee military benefit. |
| The Great Foundries | **Everfire Foundries** | Establishes a fantasy industrial tradition. |
| True-Bore | **Spiral Gunnery** | Clearer connection to firearms. |
| Quick-Locks | **Breechfire Arms** | Quick-Locks could mean locksmithing. |
| The Healing Lore | **Root and Marrow** | More memorable and visually distinctive. |
| Alchemic Dyes | **Prismatic Dyes** | Gives the discovery a recognisable picture. |
| Reckoning Engines | **Thinking Runes** | Opens a genuinely magical computing tradition. |
| The High Watch | **Skybound Beacons** | Makes the communications function clearer. |
| The Speaking Web | **Crystal Communion** | Establishes magical communication. |
| Grafted Grains | **Bloodline Grains** | The description concerns breeding and selection. |
| Ember Thrusters | **Dragonfire Propulsion** | Replaces a modern engineering label. |
| Sweetwater Stills | **Saltbinding** | The current description describes filtration rather than distillation. |
| Many-Paths Reckoning | **The Branching Oracle** | Stronger fantasy interpretation of computation. |
| Void-Sight | **Arrow-Wards** | Connects directly to ranged defence. |
| Wild-Shaping | **Shardfield Husbandry** | More specific to the terrain benefit. |
| Transcendence | **The Last Crossing** | Gives the final discovery a fantasy identity. |

For the last entry, keep **Transcendence** as the formal victory category unless every relevant victory reference is also given fantasy wording.

### Descriptions needing revision

The descriptions should distinguish historical invention from an actual rule benefit.

- **Sky-Ships:** “No wall or mountain is a border any longer” implies unrestricted movement. Describe aerial warfare and reconnaissance.
- **Quick-Locks:** Remove the precise threefold firing advantage. The effect does not grant three attacks.
- **The Wide Moot:** Free passage between all peoples suggests automatic diplomatic access.
- **The Speaking Web:** Avoid implying that every civilisation shares its discoveries.
- **Twin-Stone Speech:** Remove the guarantee against interception unless espionage rules support it.
- **Void-Sight:** “Nothing approaches unseen” implies universal detection. Its effect is ranged defence.
- **The Star-Hearth:** Replace unlimited power with power sufficient for extraordinary works.
- **The Last Crossing:** Describe how the final undertaking becomes possible. Research alone should not imply the victory project has already succeeded.
- **Rift-Lore:** Emphasise knowledge gained from studying existing passages. Gateway opening already has separate rules.

Herd-Bonding’s resource revelation is justified by `ResourceRegistry.cs:48–50,72–80`.

Check terrain wording against `FantasyLand.cs:17`. The Ember Plough affects Glimmer Meadow and Mirror Mire, so replace the reference to cultivating cinder fields with reclaiming heavy meadow and mire soils.

No entry seriously violates Matt’s ban on short-lived weather mechanics. I would nevertheless make Harvest-Sight concern enduring soil surveys, growing regions and cultivation records. Remove incidental promises such as settling every dispute “that day”. A civilisation’s centuries of practice are the appropriate scale.

I recognise no obvious proprietary character or uniquely identifiable fictional artefact in the draft. Golems, runes, oracles and enchanted stones are broad traditions. This is a creative screening assessment only. I have not undertaken trademark clearance.

## 4. Sources and fantasy traditions

These are suggested creative foundations. I am identifying parallels and usable ideas, without claiming that the draft historically derives from each source.

| Source or tradition | Discoveries and inspiration |
|---|---|
| [Beowulf](https://www.gutenberg.org/files/16328/16328-h/16328-h.htm) | **Ring-Money**, the distribution of treasure and arm-rings. **Sworn Banners**, reciprocal obligations between lord and followers. **Hold-Keeps**, the defended hall as the centre of communal life. |
| [Homer’s Odyssey](https://www.gutenberg.org/ebooks/1727) | **The Swan Prow**, seafaring and extraordinary ships. **Star-Reading**, navigation by the heavens. **The Bent Bough**, mastery of the bow. **Withy Weaving**, skilled domestic craft. |
| Norse Eddic tradition | **Rune-Carving**, knowledge embodied in signs. **Hearth-Bronze**, supernatural smithcraft. **The Remembering Stone**, the pursuit and preservation of wisdom. |
| Greek myths of Prometheus and Hephaestus | **Ember Keeping**, fire as the foundation of civilisation. **Golem-Work**, artificial servants. **Everfire Foundries**, the workshop of a divine smith. |
| Greek tradition of Daedalus | **Sky-Ships**, ingenuity overcoming earthly limits. **Vault Engineering**, extraordinary constructed spaces. |
| Medieval European fairy folklore | **Seed-Singing**, uncanny fertility. **The Long Years**, different mortal and fairy lifespans. **Rift-Lore**, boundaries between worlds. |
| Jewish golem folklore | **Golem-Work** and **Rune-Scripts**, shaped matter animated through meaningful inscriptions. Respect the tradition without reproducing sacred formulas. |
| Historical alchemical traditions | **Greater Alchemy**, transformation of substances. **Bloom Tinctures**, medicinal preparations. **Prismatic Dyes**, transformation of colour. |
| Modern fantasy traditions of nature magic | **Herd-Bonding**, rapport with animals. **Life-Shaping**, cultivated living forms. **The Restoring Well**, bodily renewal. |
| Modern fantasy traditions of enchanted craftsmanship | **Gearbows**, ingenious mechanical weapons. **Titanbone Plate**, armour inspired by great creatures. **Biddable Stone**, matter responsive to commands. |
| Modern fantasy traditions of crystal magic | **Etched Quartz**, knowledge inscribed in crystal. **Crystal Communion**, linked minds or devices. **Twin-Stone Speech**, sympathetic communication. |
| Modern fantasy traditions of planar travel | **The Branching Oracle**, alternative possibilities. **The Last Crossing**, transformation beyond mortal existence. **Rift-Lore**, study of other realms. |

The historical traditions provide texture. The distinctive contribution of Paradigm Realm should be how these ideas meet through the three peoples and the world's own materials.

## 5. Credit balance and the late ages

I counted your entries using the corrected Sailing placement.

| Age | Elves | Dwarves | Orcs | All | Total |
|---|---:|---:|---:|---:|---:|
| Waking | 5 | 3 | 3 | 1 | 12 |
| Rune | 4 | 6 | 4 | 0 | 14 |
| Banner | 3 | 9 | 2 | 1 | 15 |
| Forge | 4 | 7 | 4 | 5 | 20 |
| Aether | 10 | 7 | 6 | 2 | 25 |
| Gate | 4 | 5 | 3 | 3 | 15 |
| **Total** | **30** | **37** | **22** | **12** | **101** |

Dwarven dominance in engineering is believable. The larger problem is that the orcs have relatively few discoveries defining the direction of civilisation.

I would transfer the following credits.

- **Thunder Legions** from dwarves to orcs, drawing on organised clan warfare.
- **Craft-Halls** from dwarves to orcs, establishing their scrapsmith apprenticeship tradition.
- **Spiral Gunnery** from dwarves to orcs, continuing their military development.
- **Sky-Ships** from everybody to orcs, giving them a major engineering breakthrough.
- **Aether Sundering** from everybody to orcs, showing their experimental magical tradition.
- **The Branching Oracle** from elves to orcs, growing from generations of communal deliberation.

This gives **29 elven, 34 dwarven, 28 orc and 10 shared discoveries**.

The Moot → Wide Moot → Mind-Moot sequence is particularly good. Preserve it. Create corresponding histories for elven cultivation and dwarven inscription.

### Making the final two ages genuinely fantastical

Give the ten fantasy resources a continuing intellectual history. Their appearance in descriptions should remain lore unless the rules actually require possession.

For example:

**Thinking Runes — Dwarves**

> A rune once held a word. The cogwrights discovered that a pattern cut into Resonance Quartz could also hold a question. Great chambers of answering stone now assist the scholars of every realm.

**Aether Sundering — Orcs**

> The scrapsmiths found that Voidstone could part the light imprisoned within an Aether Crystal. Their first successful furnace burned without timber, coal or oil.

**The Branching Oracle — Orcs**

> Within Chronite lie the echoes of choices never made. The speakers of the moot learned to question those echoes and bring their answers before the living.

**The Last Crossing — All**

> The elves learned to preserve life, the dwarves to bind thought into matter, and the orcs to hear the paths beyond the world. Together they have discovered how a people might pass through the final gate.

That final discovery should feel like the culmination of the entire tree.

## 6. Painted icon art direction

Retain the existing gold frame, dimensions and painted finish. Make the object itself communicate the discovery.

| People | Palette | Visual language |
|---|---|---|
| Elves | Jade, turquoise, pearl, moonlit silver | Curving branches, leaves, crescents and flowing lines |
| Dwarves | Amber, bronze, deep blue, furnace orange | Faceted stone, squared metalwork, rivets and angular inscriptions |
| Orcs | Vermilion, ochre, charcoal, bone white | Strong diagonals, bindings, hammered metal and circular clan marks |
| All | Violet, ivory and gold | Interlocking motifs representing the three peoples |

Use the ages to determine material sophistication.

- **Waking:** Raw wood, flint, bone and unworked metal.
- **Rune:** Carved stone, bronze, parchment and restrained magical light.
- **Banner:** Heraldry, fortified structures, steel and coloured cloth.
- **Forge:** Iron, copper, glass, smoke and contained fire.
- **Aether:** Floating crystals, luminous inscriptions and enchanted machinery.
- **Gate:** Impossible geometry, suspended matter, broken circles and starlight.

At 66×66, each picture needs one dominant silhouette occupying approximately three quarters of the available interior. Avoid lettering, miniature scenes, multiple figures and intricate background scenery.

Distinguish related discoveries through composition. Aether Sight could be an open eye surrounding a crystal. Aether Sundering could be a crystal breaking into two brilliant halves. Aether Furnaces could be a sealed iron vessel containing a violet core.

For sheet production, I recommend 4×4 or 5×5 grids with identical square cells, generous gutters, consistent lighting and a reference sheet establishing the painting style. Apply the common gold frame separately after cutting where possible. Maintain an explicit cell-to-ID manifest and inspect every result at both 128×128 and 66×66.

**My overall verdict:** proceed with the shared research rules, correct Sailing’s placement, address the hard-coded text, strengthen orc intellectual contributions and rewrite the late discoveries around the world's magical materials. That would give Matt a complete fantasy research experience with the same depth as Earth.

I inspected the source code read-only. I made no changes, ran no builds or automated checks, and did not perform Unity playtesting, save/load validation or visual inspection of the finished fantasy artwork.