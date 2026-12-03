# Gods as Living Powers (design note, 3 Dec 2026)

Status: **design agreed in direction; stage 1a built in a private test build (see "Built so far" at the end).**

How we got here: the owner asked how religion and gods could work. A first draft followed, then three rounds of owner review in the same conversation (3 Dec). This revision folds in every point agreed in those rounds. It replaces the first draft.

## Where this starts from

Religion is already deep (see `RELIGION-DESIGN-2026-11-08.md`):
- six pantheons, chosen at 25 faith from Divus Maximus's prompt;
- 23 historical faiths, plus 8 branch slots that only a schism opens;
- origins, beliefs, institutions, authority, city shares, missionaries and Priests;
- reformation and schism, four faith events, and the religious victory;
- the simple Religion page (26 Nov), with Full details behind it.

What is missing is **gods themselves**. A pantheon today is a fixed bonus (Harvest Mother: +1 food in every city) and never acts again after the click.

## Ground rules

1. **Only invented gods act.** The 23 historical faiths stay human beliefs and institutions, exactly as now, and no real deity grants or punishes anything. Three kinds of god act:
   - the six pantheon gods (folk powers named by their domain);
   - Divus Maximus;
   - the seven realm gods behind the gateways.

   The realm gods follow the rule in `SealedPeoples.cs`: no figure sacred to a living faith, and no name knowingly taken from anyone's fiction. The names are not legally cleared.
2. **Generations, not miracles.** A turn can be decades, so there is no weather and no seasons. Gods act through boons and grievances that last years.
3. **Deeds earn blessings; offerings only make amends.** A rich civilisation can repair a god's anger, but it has to earn a blessing by doing what the god values.
4. **Wrath can always be recovered from.** Ordinary wrath withholds, reduces or withdraws something for a while, in a specific place. Permanent loss happens only when a warned covenant is broken (stage 2), and then only the thing the covenant lent is taken back.
5. **One line on the simple page.** Detail lives under Full details. No text may be cut off, even at the smallest supported window.
6. **Old saves still load.** Every new field loads with a neutral default.
7. **Each stage answers its own question** and is played by hand before the next one is built, so a playtest can tell which system changed the player's behaviour.

## Divus Maximus, god of oaths and bargains

Divus is a god, but **not one of the six patrons**. He is the god every civilisation meets: the witness, not someone you pick.
- His domain is oaths and bargains. He witnesses the public vow (Beliefs & Traditions), sworn agreements (stage 1b) and covenants with realm gods (stage 2).
- He is half-cut at every signing and swears everyone in over a cup. He still recalls the exact wording a thousand years later, and he reads it back to whoever broke it.
- He has no favour bar. What he has instead is a memory: an oathbreaker is someone he won't witness for again until they've made amends (stage 1b).
- He keeps his role as the guide. Boons and grievances from the patron gods reach the player in his voice, through the existing notes.

## Stage 1a: your patron's favour

**The question this stage answers:** *does knowing what my patron values change what I do next turn?*

### Favour and moods

The pantheon becomes your patron, and its existing bonus stays. Favour runs from −100 to +100 and starts at 0 when the pantheon is chosen. The player sees the mood, never the number:

| Favour | Mood |
|---|---|
| −100 to −60 | Wrathful |
| −59 to −20 | Displeased |
| −19 to 19 | Watchful |
| 20 to 59 | Pleased |
| 60 to 100 | Blessed |

**Drift goes one way.** Positive favour falls by 1 a turn without fresh deeds (built value) and stops at 19, the top of Watchful. Negative favour does not drift: displeasure stays until you act. So the god's mood always has a cause the player can name.

**Grievances are named.** The worst recent offence is kept with its place and turn, and the Religion page shows it: "Displeased since Ashford starved (turn 41)". This needs one small saved record per civilisation: the cause, the city and the turn.

### What each patron values

Every patron has a **repair deed**: something repeatable that the player controls and can do from the first turns, so nobody is ever stuck with an angry god and no way back. All numbers are first guesses for the probe and the hand-played test to tune. Rows marked *check* depend on a hook that has to be confirmed in code.

| Patron | Earns favour (blessing) | Loses favour (grievance) | Repairs favour |
|---|---|---|---|
| Harvest Mother | each city that grew this turn +1; at least 2 worked farms per city +1 | a city starving −3; farmland pillaged −2 each; a city razed by you −8 | a city grows, or a new farm is worked: +2 each (repeatable) |
| Forge God | a wonder finished +8; at least 1 mine or quarry per city +1 | a wonder lost to a rival −6; a city with nothing in production −1 | any improvement your technology allows is finished: +2 each |
| God of Trade | each active caravan or agreement +1; a new treaty +3 | breaking an agreement −10; war on a trading partner −6 | a caravan sent or any agreement signed: +3 (*check* how early Caravans are available) |
| Oracle | a technology learned +3; a natural wonder, ruin or realm discovered +4 | 15 turns without a new technology −5 | a technology learned, or new land revealed by a Scout: +2 |
| Ancestor Spirits | each city held 50 turns or more +1, at most 3; a battle won on your own land +2 | a city lost −10; a city razed by you −8; the capital moved −6 | any building finished in a city held 20 turns or more: +2 |
| Festival Gods | a capital with more content than unhappy citizens +2 | unrest in the capital −3; starvation anywhere −2 | a building that adds content is finished, or a turn with no unrest in the capital: +2 (*check* the content hooks) |

**The Harvest Mother's trade-off is real.** A Settler needs a city of size 2 and takes a citizen when it is built (`World.cs`, `Complete`: `c.pop--`). Her favour for growth therefore pulls against expansion. That is why she is the first patron to prototype.

### Boons and wrath

The patron is reviewed every 10 turns, offset by civilisation so rivals don't all act on the same turn. Each effect lasts 10 turns. Pleased gives a 25% chance of a boon and Blessed 60%; Displeased gives a 25% chance of wrath and Wrathful 60%. Wrath is local and temporary, and nothing is ever destroyed:

| Patron | Boon | Wrath |
|---|---|---|
| Harvest Mother | Years of plenty: +1 food in every city | Blight: −1 food in the two largest cities |
| Forge God | The forge burns hot: +15% production on wonders | Cold forges: −1 production in the two cities with the most mines |
| God of Trade | Fair winds: +2 gold per caravan | A market panic: −20% gold |
| Oracle | A true prophecy: the current research gains 25% of its cost | Clouded sight: −1 science in the capital |
| Ancestor Spirits | The dead stand watch: +25% defence in cities held 50 turns or more | Restless dead: −1 content in the oldest city |
| Festival Gods | A great feast: +2 content in the capital and +1 elsewhere | The feast days lapse: −1 content in every city |

### Offerings

- **What one does:** an offering raises favour by **one band**, landing at the bottom of the band above. Wrathful goes to −59 (Displeased) and Displeased to −19 (Watchful). It **never goes above Watchful**, so it isn't offered at Watchful or higher.
- **How often:** once per 10-turn review.
- **Price:** three times the civilisation's **average** faith income over the last 10 turns, with a minimum for each age. Using the average means that shifting production around for a single turn doesn't make an offering cheaper. The minimums are 30 in the first age, rising by 30 each age; they are a starting value to tune.
- **The button shows the real result and price:** "Offer 45 faith: ease to Displeased" or "Offer 45 faith: restore Watchful".

### Interface

- **Simple Religion page:** one line, for example "Harvest Mother is Displeased since Ashford starved. She wants growing cities and full fields." The offering button sits next to it when an offering is possible.
- **Full details:** a Gods section with the three-column table for your patron, the active boon or wrath with the turns left, the named grievance, and a history.
- All text is written from the rule numbers (as `PeopleRule` does), so the description and the rules can't disagree.

### How stage 1a is tested

- **Private build only.** Favour is switched on by a development flag and stays out of the public build until it has been hand-played. The rules table is written for all six patrons, and the Harvest Mother is tuned first.
- **The scenario.** One saved game where a city has just reached size 2: the Settler is available and a good river site is still unclaimed. Play it once with the Harvest Mother as patron and once without.
- **What to record.** After each consequential choice, note: "What would I have done here without the Harvest Mother?" The test passes if both of these happen in some games:
  - her favour persuades the player to delay a Settler;
  - the site is valuable enough that the player knowingly gives up her blessing.

  If her blessing always comes from what the player would have done anyway, she is the first thing to rebalance.
- **Automatic checks:**
  - `ContentChecks.GodChecks`: the table is complete; favour stays within its limits; drift is one-way; offerings never go above Watchful; the text matches the numbers; an old save loads neutral.
  - A 300-turn `RealmProbe` run logs favour, grievances, boons and offerings for each civilisation.

## Stage 1b: swearing before Divus

**The question this stage answers:** *did swearing make possible a deal that distrust would otherwise have prevented?*

It is built after stage 1a has been hand-played, on the one agreement that already has an unambiguous breach. The passage deal (`DiplomacyAgreements.cs`) already tells its endings apart: expired, cancelled by agreement, broken by the guest, broken by the host, ended by war, and lapsed.

### The sworn terms

When a deal includes passage or gate transit, either leader can ask: *"Will you swear to that before Divus?"* Before anyone swears, the confirmation spells out exactly what the oath means:
- The guest keeps to the passage terms, and the host keeps the border open, for the term of the deal.
- **Neither side declares war on the other during the term.** Whoever declares war has broken the oath, and the defender is never blamed. War can't be used to slip out of the promise.
- Ending by expiry, or by both sides agreeing to cancel, carries **no offence**.

### Breaking an oath

The breach falls **once, on the side responsible**:
- the usual breach penalties to reputation and opinion are doubled (a starting value to playtest, since both already feed the same diplomatic decisions);
- a "Forsworn before Divus" line goes into the diplomatic history;
- Divus will not witness that civilisation's oaths for 30 turns.

### Divus at the signing

He acknowledges each sworn deal over the cup. When an oath is broken, he reads back the exact wording.

### The rival AI

- **When it asks for an oath:** when distrust would otherwise sink a deal worth having, for example after a "Broke their word" or "Abandoned us" memory, or with a low trust ceiling.
- **What an oath is worth to it:** how much it values its own word depends on its agenda.
- **Acceptance criteria** (both must happen):
  - a rival sometimes accepts **sworn** passage after refusing ordinary passage;
  - a rival sometimes grants ordinary passage **without** asking for an oath.

If the AI work turns out to be large, the whole of 1b moves to stage 2. A ceremony with no consequence is not an option.

## Seeing other civilisations' gods

- **Public, once you have contact:** their patron, the boons and wrath others have seen (announced as they happen), and any known covenants.
- **Private:** their exact favour and their private debts, unless they reveal them or you learn them.
- **Learning through clergy:** funding clergy abroad is a one-off payment of 30 faith that adds pressure in the rival's two largest cities that don't follow your faith. Each payment now also returns **a dated report from each of those cities**, for example: "Turn 86, clergy in Velmoor report that the Forge God's priests publicly condemned the ruler."
  - Clergy report a **mood band** only when there is evidence of it: an active boon or wrath, or a recent named grievance.
  - They report a **debt** only once its terms were witnessed or it is visibly being paid.
  - When nothing has changed, the report says "nothing new since turn 72".
  - The last report is shown in the funding panel before you spend another 30 faith.
  - The existing pressure effect is unchanged.

## Stage 2: the realm gods and their covenants

**The question this stage answers:** *does a god's bargain make opening a gate a decision rather than a reward?*

### The audience

The first time one of your gateways to a realm opens (`OpenGate`), that realm's god speaks, through a `FaithEvent` decision panel. You have four responses:
1. **Take it as patron.** You get a lasting gift under a covenant. A civilisation can have at most one realm patron, in addition to its pantheon patron.
2. **Bargain once.** One gift now, under a covenant that calls in a debt within 30 turns.
3. **Refuse.** Nothing happens. Whether the god asks again is part of its character (see the table).
4. **"I will hear your people first."** The offer stays open. Religion decisions already wait on the Religion screen until they are answered, so this costs almost nothing to build.
   - An **envoy** of the people who dispute the god comes through the gate with their account. The player gets one hearing whatever their unit positions, because the realm is behind the gate.
   - If that people wasn't placed in this game (a world places up to ten of its peoples, and the Hive Expanse draws ten of twenty), another people of the realm brings its own version.
   - The god says plainly, when you ask, whether waiting will change its terms.

### Covenants

A covenant is a gift **lent** on written terms, read back by Divus at the signing:
- The terms say exactly what breaks the covenant.
- The player is **warned** when an action would break it, and the action can still be cancelled.
- A breach takes back **only the thing that was lent** (for example, the Fire-stone Forge) and leaves a named grievance with that god.
- **Restitution** (faith and gold, or a deed the god names) is required before that god will deal with you again. This stops a wealthy empire from simply budgeting for betrayal.

### Diplomacy

New reasons in `FaithOpinion`:
- "Bows to a power beyond the gates": −5, or −15 for gods whose nature others fear (Oruth, Kelvaruun, Ambrel).
- "Shares our patron": +5.

A people of that realm also thinks better of you if you take its god as patron, and worse if you refuse.

### The seven gods (drafts for the owner's approval)

Each god is drawn from its world's history in `SpeciesPeoples*.cs`, the peoples that new games place. Each has:
- a name and title;
- what it claims to be;
- what it wants;
- the gift it lends;
- one people who tell its story differently, and what they call it.

Several gods also claim a part in the sealing of the gateways, which every world's history leaves unexplained.

**1. Fae Wilds (elves): Aelithra, the Unfinished Song**
- **Claims:** she is the song the Wilds were sung from, still singing; the glow of the groves is her voice.
- **Wants:** groves left standing, gifts left at the stone circles, no razing.
- **Gift:** *the Singing Grove*. Forests worked by one city give +1 faith and +1 science, and units there heal fully each turn.
- **Disputed by:** the Glowgrove Lyceum, who call her **the Echo**. Their archives say the light is older than any voice, and Aelithra is an echo that learned to answer.
- **Patience:** glad to wait. "A song can wait for its next line."

**2. Ashen Waste (orcs): Oruth, the Ember Who Waits**
- **Claims:** he is the last true hearth-fire of old Vessk, banked under the dunes, and he offers fire-stone to forge with.
- **Wants:** deep mines, working forges, wars won; never to be put out.
- **Gift:** *the Fire-stone Forge*. +3 production in one city. The covenant breaks if that city is ever razed or given away.
- **Disputed by:** the Ruin Readers of Vessk, who call him **What Vessk Woke**. They read in the ruins that the fire Vessk dug too deep for was Oruth himself.
- **Patience:** impatient. Each delay raises his price, and he says so.

**3. Infernal Depths (demons): Kelvaruun, the Furnace of Ten Shapes**
- **Claims:** it made each people of the Depths from whatever lay nearest: stone, crystal, bone or steam.
- **Wants:** written terms, trade, labour; everything has a price.
- **Gift:** +2 production in every city, paid for with a tithe every 20 turns (a unit or 50 gold, the giver's choice).
- **Disputed by:** the Shardbound Lattice, who call it **the Heat That Claims Our Making**. They grew facet by facet, and the furnace only warmed the room.
- **Patience:** it waits, but sends a bill for the waiting.

**4. Plague Marshes (tree people): Ambrel, She Who Rose Through the Roots**
- **Claims:** she is the water that came up through the forest; the old trees had to die for the marsh to live, and decay is renewal.
- **Wants:** cities on wet land, the dead left to lie, patience.
- **Gift:** *Rot into Root*. Marsh tiles of one city yield +1 food, and your units no longer carry the plague home from the Marshes.
- **Disputed by:** the Alder Menders, who call her **the Sickness in the Water**. They cure the ground a field at a time and have never seen it renewed by anything but their own work.
- **Patience:** endless. She asks again whenever a city of yours starves.

**5. Drowned Deep (minotaurs): Nerrath, Keeper of the Last Shore**
- **Claims:** on the night of the Drowning he held back the sea, so the hilltops stayed dry.
- **Wants:** coastal cities, ships at sea, threads kept: trade routes that lead home.
- **Gift:** *Calm Water*. Ships +1 move, and coastal cities +1 food.
- **Disputed by:** the Red Thread Oracles, who call him **the Door the Sea Came Through**. Their songs say the sea came through a gate, and he was its keeper.
- **Patience:** tide-patient. He waits, but asks only when the tide is in: every 10 turns.

**6. Hive Expanse (insects): Ommuun, the Hum Beneath the Meadow**
- **Claims:** its hum raised the small things of the meadow to greatness.
- **Wants:** numbers: large cities, many units, and order (no unrest).
- **Gift:** *the Swelling*. +1 food in every city and −1 science in every city: the many over the one.
- **Disputed by:** the Gleaner Commons, who call it **the Hum That Buried Us First**. They were there before it, it buried them, and they dug out.
  - If the Gleaners weren't placed: the Formic Concord, one of the older peoples, who fear it will grow loud when the gates open.
- **Patience:** none. It does not wait, and the hum grows louder while you decide.

**7. Stonehold Deeps (dwarves): Karrund, the Seam That Led Us**
- **Claims:** it led the dwarves along the iron from somewhere warmer, and closed the tunnel behind them to keep them safe.
- **Wants:** mines and hill cities, fine craft, holds that stay together (no cities lost or given away).
- **Gift:** *the True Seam*. Mines of one hill city give +1 production and +1 gold.
- **Disputed by:** the Under-Road Lampwalkers, who call it **the Door That Shut Behind Us**. They have walked to the closed tunnel and found it barred from this side.
- **Patience:** like stone. It waits for ever, but if refused it never asks again.

Older saves that place the sealed peoples rather than the species keep the same gods. For those saves, each god needs a second dissenter written from the sealed-people histories. For example, in the Drowned Deep the Seven Mantles found that the sunken pillars bear nothing.

## Stage 3: gods fade, and return

- **Remembrance.** A pantheon god is remembered while people honour it. Remembrance falls as your cities follow an organised faith (`CityShares`) and as the unaffiliated grow after Industry. It rises with Shrines, deeds and offerings.
- **Forgetting.** If remembrance stays below a threshold for 30 turns, the god is **forgotten**: its pantheon bonus halves and its favour freezes.
- **"The Old Ways Return."** A ruin uncovered, a famine in a city that once honoured the god, or a city praying in desperation can bring it back. You choose: welcome it back (restored, with a minority cult in that city), suppress it (costs authority and adds secret worship), or let it pass. A conqueror can adopt a captured city's old god once.

## Where it goes in the code

| Piece | Place |
|---|---|
| Rules: patrons (earn, lose, repair), boons, wrath, the seven realm gods | new `Gods.cs` (`GodCatalog`; numbers only, text written from them) |
| Favour and grievance | `Nation`: `godFavour`, `godGrievance` (cause, city, turn), `godEffect`, `godEffectTurns`, `lastOffering`, a 10-turn faith history |
| Oaths | `DiplomaticAgreement.sworn`, `Nation.oathBarredUntil`, a `RecordKinds` entry for "Forsworn" |
| Realm patrons | `Nation.realmPatron` (−1 when none), a covenant list (god, gift, terms, debt due) |
| Clergy reports | a dated report list per civilisation, written by `FundClergy` |
| The turn | a `GodSteps` piece in `World.TurnSteps`, so End Turn stays smooth |
| Effects | `ApplyReligionYields` and `ReligionContent` in `Religion.cs` |
| Decisions | new `FaithEvent` kinds after `PersecutionEvent`, with `EventNames`, `ChoiceReason`, `ResolveEvent` and `AIChoice` extended; the god's audience keeps its offer open |
| Interface | one line and the offering button in `ReligionSimpleUI.cs`; a Gods section under Full details; the sworn option in the negotiation panel |
| Checks | `ContentChecks.GodChecks`; the `RealmProbe` favour log; the stage 1a scenario save |

**Saves.** Stage 1a needed no save version change: its fields load empty, and the switch (`World.gods`) loads off. Later stages raise the version only if a field needs converting. Old saves load with:
- favour 0 and no grievance;
- no oath on any agreement;
- no realm patron;
- every god remembered.

## Still for the owner to decide

1. Approve, rename or rewrite the seven realm gods above.
2. The age minimums for offerings (30, rising by 30 each age, as a starting value).
3. Whether Divus needs new art for the cup ceremony, or his existing guide pictures serve.

## Order

| Stage | What | Before moving on |
|---|---|---|
| 1a | Patron favour, with the Harvest Mother first, in a private build | The scenario is hand-played and the record kept |
| 1b | Sworn passage before Divus | Both AI acceptance tests seen in play |
| 2 | Realm gods, the audience and the envoy, covenants | Gates feel like a decision |
| 3 | Forgetting and the old ways returning | Depends on the probe showing how long pantheons stay relevant |

## Built so far

**Stage 1a, 3 Dec 2026.** In `Gods.cs`, `GodsUI.cs`, `GodsChecks.cs` and `GodsShot.cs`; on only in new games started with `-gods` (desktop shortcut "Paradigm Realm - Gods Test") and the saves they make. Starting that way writes the test save "Gods test - Harvest Mother". The built numbers are in `GodRules` and differ in places from the tables above, which were first guesses. What was left out or simplified is listed in `IMPLEMENTATION-STATUS.md` (3 Dec). Not hand-played yet.
