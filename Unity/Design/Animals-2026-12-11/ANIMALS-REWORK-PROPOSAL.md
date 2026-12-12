# Wild animals: research and proposed rework

Written 11 December 2026 for the owner's review. **Only one small rule change is in the game** (hunters now move away from other kinds of hunter; see "What changed"). The new animals below are a proposal: nothing is drawn or added until you choose.

## What the game does today

Six animals are placed (a seventh, the Megatherium, was retired on 26 November):

| Animal | Kind | Attack / defence | Steps |
|---|---|---|---|
| Cave lion | hunter | 1 / 1 | 3 |
| Smilodon | hunter | 2 / 1 | 3 |
| Cave bear | hunter | 1 / 2 | 2 |
| Dire wolf | hunter | 1 / 0 | 3 |
| Woolly mammoth | grazer | 1 / 2 | 2 |
| Woolly rhinoceros | grazer | 2 / 1 | 2 |

The behaviour you described is already the rule (`Wildlife.cs`):

- Hunters go for whichever is nearest within 7 tiles: a civilisation's unit, a barbarian raider, or a grazer.
- A hunter will not step next to a hunter of another kind. If two kinds do end up side by side, they fight.
- Animals never enter a civilisation's borders and never attack inside them. Hunters leave everyone alone for the first 8 turns.
- Grazers keep a tile clear of units and only strike what stands beside them.

## What changed (11 December)

Hunters used to avoid each other only by refusing to step alongside. Now a hunter that finds another kind exactly two tiles away spends its first step moving away from it (`ShunRival`). Side by side they still fight. Checked in `GarrisonChecks`.

## What was built on 11 December (the owner said "I trust your decisions")

The suggested first batch is in the game: **spotted hyena, tiger, crocodile, aurochs, bison, red deer** (catalogue numbers 7 to 12, added after the old seven, so saves still read).

| Animal | Kind | Attack / defence / steps | Where | Behaviour |
|---|---|---|---|---|
| Spotted hyena | hunter | 1 / 0 / 3 | savanna, dry steppe, desert | appears in pairs, like dire wolves |
| Tiger | hunter | 2 / 1 / 3 | jungle, forest, mangrove | strikes as hard as the smilodon |
| Crocodile | hunter | 2 / 2 / 1 | mangrove, bog, rivers, warm shores | never leaves the water's edge; slow, so it is an ambush |
| Aurochs | grazer | 1 / 1 / 2 | grassland, forest, dry steppe | strikes a unit that comes beside it |
| Bison | grazer | 1 / 2 / 2 | grassland, dry steppe, savanna | strikes a unit that comes beside it |
| Red deer | grazer | 0 / 0 / 3 | forest, arctic forest, grassland | timid: never fights, runs from units and hunters within 2 tiles |

- Hunters now come from seven kinds; among grazers the mammoth and the rhinoceros are 1 in 8 each, the rest are aurochs, bison and deer.
- No animal is stronger than the old ones, so the 26 November balance (nothing above a Warrior) holds.
- Art: SpriteCook, same recipe and style references as the 2 December animals (still, 6-frame walk, 8-frame attack). Cost: 24 credits for two candidate stills and 26 for each clip, so **76 credits an animal, 456 for the six** (3,078 left). Candidates, sheets and the installer are in `SpriteCook/` and `install_animals.ps1` here.
- Decisions taken for the owner, all easy to change: the batch of six as suggested; **no hunting reward, no dying-out of the Ice Age animals, no dens** (questions 3 to 5 below stay open, nothing was built for them); wild boar, hippopotamus, polar bear and wild horse are not made.
- Checks: `AnimalRosterChecks.cs`. `-hudShot <folder> -animalOnly` now lays out all thirteen. Not hand-played.

## Owner's answer, 12 December: yes to dying out and dens, no to hunting rewards

- **Dying out is built.** Cave lion, smilodon, mammoth and woolly rhinoceros: placed in full in the Dawn Age, half as often from the Classical Age, never from the Medieval Age, when the survivors die off out of sight over a few turns.
- **Dens are built.** Wolf dens and hyena dens on unclaimed land send out one animal every 8 turns, up to 3 near the den, until a soldier walks onto the den. Clearing pays nothing.
- **Hunting rewards: no.** Nothing is paid for a kill or for clearing a den.

## What other games do

Facts marked (unverified) could not be confirmed from a source during the research; several wikis refused to load.

- **Civilization IV** is the closest model: bears, lions, panthers and wolves are the first hostile units, and they cannot enter cultural borders. They stop appearing as the map fills with cities. Later Civilization games have no roaming animals.
- **Humankind**: early tribes hunt deer (safe) and mammoths (dangerous, a big food reward) to grow.
- **Age of Empires**: three classes a player learns in one meeting. Prey that flees (deer), prey that fights back (boar, elephant), and predators that are only a hazard (wolves).
- **Northgard** and **Farthest Frontier**: wolves and bears come from dens. Clearing a den ends the threat and pays a reward.
- **RimWorld**: predators hunt other animals first and people only when no other food is near, so over-hunting the grazers makes predators more dangerous.
- **Dawn of Man**: Ice Age animals (mammoth, woolly rhino, cave lion, bear, boar) that mostly avoid settlements.
- **Dwarf Fortress**: animals are tied to their biome.

Real ecology supports your rule. A 1999 survey (Palomares and Caro) recorded 97 pairs of carnivore species where one kills the other, and the weaker ones respond by keeping away. Lions and hyenas kill wild dogs and cheetahs; leopards keep clear of tigers; cougars keep clear of wolves. In short: avoid at a distance, fight on contact, and the bigger animal or the pack usually wins.

The herbivores most dangerous to people are hippo, elephant, Cape buffalo, aurochs, boar and rhino.

## Proposed roster

All six current animals stay. Strength is relative to a Warrior: weak is clearly below, medium about equal, strong slightly above. Nothing is much stronger than a Warrior, as now.

| Animal | Land | Class | Lives | Strength | What makes it different |
|---|---|---|---|---|---|
| Dire wolf (have) | forest, tundra, taiga | hunter | pack | weak | Stronger beside another wolf |
| Cave bear (have) | forest, hills | hunter | alone | strong | Slow; holds its ground |
| Cave lion (have) | grassland, steppe, savanna | hunter | alone | medium | Hunts grazers first |
| Smilodon (have) | grassland, woodland | hunter | alone | strong | Hits hardest |
| **Hyena** | savanna, dry steppe | hunter | pack | weak | Goes for wounded units and animals |
| **Tiger** | jungle | hunter | alone | strong | Not seen in jungle until beside you |
| **Crocodile** | rivers, bog, mangrove | hunter | alone | medium | Never leaves the water's edge; strikes what crosses |
| **Polar bear** | ice, tundra coast | hunter | alone | strong | The only hunter on the ice |
| Woolly mammoth (have) | tundra, cold steppe | dangerous grazer | herd | strong | Slow; hits back hard |
| Woolly rhinoceros (have) | tundra, cold steppe | dangerous grazer | alone | strong | Charges whatever is beside it |
| **Aurochs** | grassland, forest edge | dangerous grazer | small herd | medium | Never flees |
| **Wild boar** | forest | dangerous grazer | small group | weak | Hits back when hunted |
| **Hippopotamus** | rivers, lakes | dangerous grazer | alone | strong | Attacks anything entering its tile; never chases |
| **Bison** | steppe, grassland | grazer | herd | medium | Harmless unless attacked |
| **Red deer** | forest | grazer | small herd | weak | Runs two tiles when approached |
| **Wild horse** | steppe | grazer | herd | weak | Fastest; runs |

That is ten new animals. Elephant (savanna and jungle), gazelle (desert) and seal (coast) are possible later additions.

One licence: the smilodon lived in the Americas, so it never met the Old World animals here. It is already in the game and reads well, so I would keep it.

## Decisions for you

1. **Which animals.** All ten, or a first batch. My suggestion for a first batch of six: hyena, tiger, crocodile, aurochs, bison, red deer. They fill the lands that have nothing today (savanna, jungle, rivers) and add the first animals that run away.
2. **Art.** Each needs a standing picture, a walking clip and an attack clip from SpriteCook in the style of the current animals. The account has 3,534 credits. I have not priced a batch; I would do one animal first and report the cost before the rest.
3. **A reward for hunting.** Today a kill gives nothing. Most games pay food (and sometimes hides) scaled to the risk. A small one-off food gift to the nearest city would fit; say yes or no.
4. **Dying out.** A turn can be decades, so mammoth, woolly rhino, smilodon and cave lion could become rarer with each age and gone by the Medieval Age, while wolves, bears, boar and deer stay. Yes or no.
5. **Dens.** A visible den that sends out wolves or hyenas until a soldier clears it, as in Northgard. This is new work on the scale of barbarian camps, so I would leave it unless you want it.

Each new animal is added with a new number at the end of the list, so saves are unaffected.

## Pitfalls the research warned about

- Scouts or settlers dying to a hunter they could not see coming. (The game already keeps Scouts two tiles from animals.)
- Animals stronger than a starting unit near a capital.
- Herds blocking the way.
- Hunters killing each other off too quickly: avoiding must come before fighting, which is why the change above was made.
- Slow turns from many animals. The present limit of one animal per 40 land tiles should stay.

## Sources

- Civilization IV animals: https://civilization.fandom.com/wiki/Animal_(Civ4) ; https://forums.civfanatics.com/threads/animal-spawn-rate-and-turn-cutoff.639056
- Humankind: https://www.gamepressure.com/humankind/beginners-guide/zdec32
- Age of Empires hunting: https://ageofempires.fandom.com/wiki/Hunt
- Northgard: https://northgard.fandom.com/wiki/Enemy_Units
- Farthest Frontier: https://exputer.com/guides/farthest-frontier-wolf-den/
- RimWorld: https://rimworldwiki.com/wiki/Predator
- Dawn of Man: https://www.pcgamer.com/dawn-of-man-city-builder
- Dwarf Fortress: https://dwarffortresswiki.org/Giant_animal
- Palomares and Caro 1999: https://www.journals.uchicago.edu/doi/10.1086/303189
- Carnivore guild in Liuwa, Zambia: https://pmc.ncbi.nlm.nih.gov/articles/PMC5215178
- Mammoth steppe: https://en.wikipedia.org/wiki/Mammoth_steppe
- Not checked at all: Ancient Cities, Rise of Nations, Empire Earth, Old World.
