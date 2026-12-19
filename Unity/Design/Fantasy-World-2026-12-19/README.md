# The fantasy world: the elves', orcs' and dwarves' own land (19 December 2026)

Owner: "the world that the elves, dwarves and orcs live in need to have completely fantastically different biomes from
the earthworld. I think these have already been designed. If not please design them and input the resources that have
already been designed. Just like earth the biomes need to feel alive, subtle movements etc."

## What had already been designed

- **Pictures, not rules.** The owner's tile pack of 27 Nov (`Unity/Design/Tile-Art-2026-11-27`): the Fantasy and Dwarven
  sets (25 flat tiles each: Violet Bellcaps, Silver Parasol Grove, Glasscap Hollow, Lavender Lacewood, Bronze Bracketwood,
  Turquoise Riftcaps, Violet Gill Towers, Copper Fan Grove ...) and the Woodlands sheet of 24 fungal woods. They were stored
  and unused. They are flat hexagon tiles, so they cannot be laid on the painted map as they are; they were used as the
  design for new scenery painted in the map's own style.
- **Resources.** Eighteen "dimensional" resources in the catalogue (`ResourceRegistry`, numbers 110-127), made for the
  lands beyond the gateways and placed nowhere while those worlds are locked out.
- **No written list of biomes.** That is new here.

## When a game is played on the fantasy world

`World.FantasyLand`: the rivals are elves, orcs and dwarves (New Game > world page > Rivals), or the player leads one of
them. Nothing is saved for it; it follows from what the save already holds. A game of the kingdoms is Earth as before.

## The biomes

The land is the same twenty-one kinds **in every rule** (yields, movement, defence, how the map is made). Each kind is
another biome on the fantasy world: its own name, ground colours, scenery pictures and movement.

| Earth | Fantasy world | Look | What moves |
|---|---|---|---|
| Grassland | Glimmer meadow | teal grass, violet flower drifts, lone fantasy trees | grass in the gust, golden motes, butterflies |
| Forest | Bellcap wood / Silver parasol grove / Lavender lacewood (by region) | giant violet mushrooms; silver umbrella trees; coral-branched lilac trees | spores rising, a slow glow under the bellcaps |
| Jungle | Glasscap hollow | towering turquoise glass-capped fungi, spiral ferns | a breathing teal glow, lantern motes, teal mist |
| Arctic forest | Frostlace wood | frost-rimed lace trees, icicles | glitter falling beside the trees, glints |
| Bog | Mirror mire | dark teal water, crimson trumpet fungi | bubbles, a wandering marsh light, mist |
| Mangrove | Stiltroot shallows | trees on golden stilt roots | ripples, golden marsh lights and motes |
| Savanna | Amber fanveld | amber ground, copper fan trees | grass in the gust, golden motes |
| Dry steppe | Lavender heath | lilac ground, heather, feather grass | heather bending, lilac motes |
| Desert | Opal sands | pale rose sand, opal dunes, quartz buttes | glints on the crests, a whirl of rose dust |
| Desolate wasteland | Shardfields | grey-violet ground, crystal clusters, black glass | star glints, a slow blue glow |
| Hills | Heather downs | violet-grey relief | lilac motes |
| Mountains | Crystal peaks | grey-violet rock, blue and violet crystal faces | glints on the crystal, a faint glow, a hawk |
| Arctic tundra | Frost heath | pale blue-white ground | pale grass, glints |
| Ice sheet / Glacier | Mirror ice / Skyglass glacier | as Earth's, with their own light | glints, a teal glow under the ice |
| Volcanic | Ember vent | as Earth's volcano | as Earth's |
| Rocky coastline | Shard coast | violet rock | spray, blue glints |
| River | Silverrun vale | meadow with a silver river | light running down the stream |
| Ocean / Lake / Coral reef | Starlit deep / Moon lake / Glow reef | deep indigo, violet-blue, bright teal | star glints, ripples, a teal glow, fish |

No weather, seasons or short-lived effects (owner's rule on turn length): everything that moves belongs to the plants, the
water or the stone.

## The resources

Ten of the designed resources are now found on the home map of a **new** fantasy game, each on the land it suits
(`World.FantasyResources`): Aether Crystals, Voidstone, Resonance Quartz, Chronite, Stariron, Etherbloom, Celestial Salt,
Luminous Fungi, Titanbone Fossils, Gravity Shards. They are added to the ordinary resources and never replace one. As
written in the catalogue, they show and give their yield once a people knows **Mysticism**. Left out: Gateheart Crystals
(they belong to the gateways); Phase Ore, Rift Amber, Nullstone, Abyssal Obsidian and Psionic Crystals (designed for the
demons', tree people's and insects' worlds); Living Timber and Worldroot Resin (their pictures still need redrawing).

## Art

Fifteen SpriteCook sheets (`sheets/`, 1024 px, halved and cut by `cut.ps1` into `pieces-as-cut/`, copied to
`Assets/Resources/Look/f*`): 92 pictures. 192 credits with the trial; 814 left. Style references: the game's own wood,
dune, marsh and peak pictures; design references: the owner's tiles.

## Code

- `FantasyLand.cs`: `World.FantasyLand`, names (`LandName`, `FantasyWoodAt`), ground colours (`PixelArt.Skin`,
  `SkinTones`, `Skinned`), `RealmGame.SyncLandSkin` (clears the picture caches when the world on screen changes kind).
- `LookSample.cs`: `LookArt` asks `FantasyLook` first (every Earth scenery name has its fantasy name; an unpainted one
  falls back to Earth's; towns are never changed); `LookWoodSet` gives the three woods.
- `AmbientFantasy.cs`: `FantasyGroundLife`, `FantasyAirLife`, `Motes`, `Pulse`, `MarshLight`; mark `glow`.
- `FantasyWorldLife.cs`: `PlaceFantasyResources`, and `FantasyShots` (part of `-hudShot <folder> -setupOnly`).
- **A new scenery picture for Earth needs its fantasy name in `FantasyLook`** or the fantasy world will show Earth's.

## Checked and not checked

`-hudShot -setupOnly` on a copy of the build: 71 probes pass (fantasy names, every scenery picture has its fantasy
picture, resources each on their own land, a kingdoms game unchanged, every fantasy land kind moves). Pictures in
`pictures/`. Unity was signed out: compiled with Unity's csc, pictures loaded as loose files from
`ParadigmRealm_Data\Look`. **Not hand-played.** Unity's own checks and an editor build have not been run.

## Not built

The fantasy biomes have Earth's rules: no yields, movement or map mix of their own. Hills keep Earth's rock pictures
recoloured. Animals are Earth's. The old square-map sprites are unchanged. Resource balance against the ordinary ones is
unmeasured.
