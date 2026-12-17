# Worlds one at a time: demons, elves, insects (design notes, 16 Dec 2026)

Source: a spoken conversation between the owner and Claude on 16 Dec 2026 (the owner was driving). This note records the
ideas, the owner's reactions and the "devil's advocate" criticism the owner asked for, each with a proposed fix.
Nothing here is built yet. These are ideas to work through with the owner, not decisions, except where marked
**Owner liked**.

## The approach

- **Keep everything that exists.** The characters, species, peoples, leaders and art already built for the worlds stay.
- **One world per stage.** Each parallel world is built, played and polished on its own, then joined back to the
  gates, rather than all worlds improving a little at a time.
- **Each world is a full rival, not scenery.**
  - Every civilisation, on every world, is trying to win.
  - Each world's peoples have their own motives and their own route to dominance: conquest, culture, alliances, the
    swarm.
- **Only the home world decides the game** (owner's suggestion). The true victory can only happen in the world the
  player starts on. Other worlds feed into it with resources, units, knowledge and threats.
  - *Devil's advocate:* if every world simply "wants domination", they blur together.
  - *Fix:* each world's way of winning must look and play plainly different on the map and screens.
- **Owner's direction (clarified in the call):** no "they need your help" storyline for any world, such as a declining
  people resenting help. Each world stands on its own strength. (The recognised speech said "the whole health thing";
  read here as rejecting that framing. Confirm with the owner.)

## Opening a gate is a choice with a cost

**Owner liked** the idea that demons (and others) can come through into the player's world, so opening a gate is a risk
as well as a chance.

**Three settings per gate**, chosen by the player:

| Setting | What you get | What it costs | Risk |
|---|---|---|---|
| Sealed | Nothing passes | One-off price to seal (a rare resource or a ritual), so you cannot flip it back and forth for free | None |
| Guarded | Trade and expeditions | Upkeep every turn: gold plus a garrison tied up at the gate | Small, occasional raids |
| Open | The biggest rewards | Little to run | Real raids and, if a gateway city falls, invasion |

- *Devil's advocate:* too many costs turn gates into bookkeeping.
  - *Fix:* keep to one or two clear costs per setting.
- *Devil's advocate:* three settings could become a menu nobody thinks about.
  - *Fix:* show each gate's setting and its effect plainly on the map (the gate's look, the garrison, a raid-risk
    marker).
- *Devil's advocate:* random raids feel unfair, and constant gate-guarding is tedious.
  - *Fix:* raids are rare and always signposted a few turns ahead ("movement beyond the gate").
  - *Fix:* the player chooses the risk through the setting.

## Technology beyond the gates

**Owner's idea, owner liked the development:** some technologies do not work in other worlds. Entering a world means
researching technologies suited to its physics and laws.

- **Attunement technologies.** For example, gunpowder fizzles in the demon world until you research something like
  infernal forging, so modern armies cannot simply march through.
  - *Devil's advocate:* this could double the technology tree.
  - *Fix:* a few key attunement technologies per world, not a second full tree.
- **Old units become useful again (owner's idea).**
  - Knights, archers and warriors that were superseded at home are the units that still work beyond the gate.
  - Older technology becomes a resource rather than dead weight.
  - Later, they are upgraded with world-specific gear (for example enchanted knights) rather than just rebuilt.
- **The first visit is a disadvantage (owner liked).**
  - You know nothing about enchanting on arrival, so you scout and survive with plain knights.
  - Enchanting is learned from the locals, ruins or captured artefacts.
  - *Devil's advocate:* if the first visit is too harsh, players will never go.
  - *Fix:* the first visit offers a quick, tempting reward to draw the player through.

**Already in the game that this can build on:**
- `Adaptation.cs`: nine local discoveries per world family and two "synthesis" discoveries.
- `DimensionFamily` "failing capability" tags: capabilities that already fail in certain worlds.
- Gate conditions in `Dimensions.cs` (sealed, cycling, dormant, damaged, constructed).
- Read `Design/DIMENSIONS-PLAN-2026-11-11.md` and the 1 Dec gateway work (`Design/Gateways-2026-12-01/HANDOVER.md`)
  before building.

## The demon world: Infernal Depths (world 3)

**A scorched, volcanic land** where food barely grows.
- Demon cities live on souls, sacrifices or captured prisoners rather than farms.

**Gates are unstable** and open and close on their own, so holding a stable one is a strategic prize.
- Cycling gates already exist and can carry this.

**Diplomacy runs on fear, not friendship.**
- Demons do not trade as others do; they respect strength.

**Special resources:** brimstone and obsidian.
- They make powerful units but corrupt the cities that use them.

**They can raid into the player's world** through open gates (see the gate settings above).

*Devil's advocate:* the risk is a demon world that is just the normal map painted red.
- *Fix:* its own rules for food, diplomacy and resources, as above.

**Build it first as a self-contained scenario, playable without the main map. Connect it to the gates once it plays
well.**

## The elf world: Fae Wilds (world 1)

**Ancient, rich forest.** The elves dislike land being cleared, so growth there means growing without stripping the
woods.

**Slow to trust.** They value culture and keeping your word more than gold.
- The memory marks from the 13 Nov diplomacy ("Kept their word", "Broke an agreement") fit this directly.

**Their route to dominance is culture and alliances**, not conquest.

*Devil's advocate:* "nature good, axes bad" is very familiar.
- *Fix:* make their pressure active. Elf culture and alliances pull your border cities and neighbours towards them, so
  they are a rival to beat, not a people to protect.
- This follows the owner's direction against a "they need your help" story.

## The insect world: Hive Expanse (world 6)

**A hive mind.** There are no individual leaders to flatter or bribe; you negotiate with the whole swarm.

**Fast, cheap growth.**
- Units are weak alone and overwhelming in numbers.
- Cities spread underground.

**Two layers (owner liked):**
- The harsh, open surface.
- The tunnels below, where the hive lives and moves its armies unseen.
- A button switches the view.
- Only certain units can dig down or enter through hive mouths.

*Devil's advocate:* a second layer roughly doubles the map work and the computer's thinking.
- *Fix:* keep the underground small, a network of tunnels rather than a full second map.

*Devil's advocate:* fighting swarms turn after turn is exhausting.
- *Fix:* striking the queen or the hive core breaks them, instead of grinding through endless insects.

**Insect raids into the player's world** emerge from tunnels where least expected, which suits them.

## Keeping turns fast however many worlds are open

The owner asked: with the demon, elf and insect worlds all open, how much will it slow the player's computer, and how can
turns stay fast at every stage of a game?

- **Extra load.**
  - Memory for the extra maps.
  - Longer waits between turns while every world's rivals think.
  - *Devil's advocate:* four full worlds could make late-game turns sluggish on an ordinary PC.
  - *Fix:* test early with every gate open, not at the end.
- **Proven measures.**
  - Worlds the player is not looking at run in a simpler, summarised way; full detail loads when the player goes
    there.
  - Distant worlds can update every few turns instead of every turn.
  - Each world's rivals get a fixed time budget, so no world can hold the turn up.
  - The rivals think in the background while the player takes their own turn.
  - Worlds can run on separate processor cores at the same time, so four worlds need not take four times as long.
- **Two-layer rival AI.**
  - A slow **strategist** decides the big plans (where to expand, whom to attack) and rethinks only every few turns or
    when something big happens.
  - A fast **commander** carries out those plans each turn, which is cheap.
- *Devil's advocate:* a strategist that rethinks only now and then is slow to react to a surprise attack, and a
  time-limited AI plays a little less cleverly.
- *Fix: alarms.*
  - A cheap threat map is updated every turn.
  - An alarm (enemy troops near a city, a war declared, a gate opening) makes the strategist rethink at once, but only
    for that region, not the whole empire.
  - The time budget is tuned until turns feel quick and the rivals still play well.
- **Already in the game:** turns already run in slices (`TurnSteps`), and sealed peoples already plan only one turn in
  three. The two-layer AI and per-world budgets would extend that work.

## Suggested order of work

1. **Measure first.** Time a late-game turn with every gate open on a large map, so speed is a known number before any
   new world is added.
2. **Gate settings** (sealed / guarded / open with their costs) and signposted raids. They apply to every world, so they
   come before any one world.
3. **Attunement technologies and the "old units work beyond the gate" rule**, on top of `Adaptation.cs`.
4. **The demon world as a self-contained scenario**: its food, fear diplomacy, brimstone and obsidian, unstable gates.
   Play it, polish it, then connect it to the gates.
5. **The elf world**, the same way.
6. **The insect world**, with the small tunnel layer, the same way.
7. **The two-layer rival AI with alarms**, worked on alongside steps 4-6 as each world adds load.

## Questions for the owner

- Confirm the reading of "the whole health thing": no "they need your help" stories, each world a rival in its own
  right.
- Should rivals from other worlds be able to win the game themselves, or only stop the player winning (since the true
  victory is in the home world)?
- Demon cities on souls and sacrifices: how dark should this be shown (art, wording)?
- How many attunement technologies per world: two or three?
- Which world to build first? This note assumes the demon world, as discussed.
