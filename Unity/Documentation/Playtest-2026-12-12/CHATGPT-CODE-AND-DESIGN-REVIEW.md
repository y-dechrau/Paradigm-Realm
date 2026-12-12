# Paradigm Realm — early-game design and QA review

**My recommendation is to make the next release a stability and early-game balance release.** There is already enough mechanical depth here to support an interesting strategy game. The biggest risk is that several individually reasonable systems combine to produce outcomes a new player cannot reasonably anticipate.

I found one particularly serious save-loading defect, several exploitable rules, and some economic incentives that could make the opening considerably less enjoyable than intended.

This is a **read-only source review** of version 0.28. I reviewed the supplied design documents, the requested scripts and supporting code. I did not edit files, run builds, launch Unity or play the game.

All source references below are relative to `Unity/Assets/Scripts/`.

---

# Part A — Defects

Ranked by severity and likely impact. Confidence describes how certain I am from tracing the source.

## 1. Saving while a Worker builds a material camp can make the save unloadable

**Critical · Very high confidence**

`SiteCompetition.cs:25,42,127–133`  
`World.cs:731,744–752,882`  
`RealmGame.cs:30`

Material camps use Worker job number **6**. The save validator rejects any unit whose job is greater than **5**.

A player can legitimately start a timber or stone camp, save during its three-turn construction, and subsequently have that save rejected as invalid.

An AI Worker performing the same job could also invalidate the player's save.

**Fix:** Validate against `CampJob` or a shared maximum job constant. Add save/load regression checks for every Worker activity, including grouped Workers and camps.

**I would treat this as a release blocker.**

## 2. A stack can exceed a transport's cargo capacity

**High · Very high confidence**

`World.cs:524,685–691`  
`Naval.cs:22,26–39,113`  
`EmpireBalance.cs:73–77,163–166`

A Boat holds one land unit. A Galley holds three.

When a stack moves onto a ship, `Passable()` checks whether the leading unit can board. The remaining stack members are checked against ordinary land stacking limits instead of the ship's remaining capacity.

For example, a Warrior leading a Worker and Settler can potentially board a one-passenger Boat. All three are subsequently carried together.

Workers are particularly exploitable because the stack-fitting code exempts them from normal capacity limits.

**Fix:** Calculate remaining transport capacity for the entire moving group before committing any movement.

## 3. Ships sharing a tile share and can steal each other's passengers

**High · Very high confidence**

`Naval.cs:22,26–27,38–42,113`  
`World.cs:524,685,691`

Cargo is identified by matching coordinates and ownership. There is no persistent association between a passenger and its transport.

Two friendly ships can occupy the same water tile. Moving either ship causes it to take every friendly land unit on that tile, even if those passengers originally boarded the other ship.

A one-capacity Boat can therefore sail away with the passengers of a three-capacity Galley. A War Galley with zero cargo capacity can also collect passengers through the movement path.

**Fix:** Give embarked units a transport ID, or enforce a combined tile-capacity model with explicit passenger allocation whenever ships separate.

## 4. Ranged attacks can leave passengers stranded at sea

**High · Very high confidence**

`World.cs:688,697–698`  
`Naval.cs:41–42`

Ordinary combat removes dead units and calls `DrownStranded()`. Ranged combat removes dead units without performing that cleanup.

If an Archer or Catapult destroys the last transport supporting land units on a water tile, those passengers can survive without a ship.

They may remain there until an unrelated later action invokes the cleanup.

**Fix:** Centralise destruction and transport cleanup so every method that kills a unit observes the same rules.

## 5. Capturing a city can transfer its former owner's construction payments to the conqueror

**High · Very high confidence**

`World.cs:689`  
`LivingWorld.cs:87`  
`BuildingMaterials.cs:36–48`  
`MaterialEconomy.cs:77,99`

Capture clears building projects, unit projects, queues and production. It leaves behind the city's payment and installed-material fields.

Two consequences follow.

- Starting the same building can inherit the previous owner's paid status and installed materials.
- Starting a different building can refund the previous owner's gold, timber and stone to the new owner.

Unit materials can similarly be refunded to the conqueror.

This is an accidental transfer of construction assets, with the outcome depending on which project the conqueror selects.

**Fix:** Explicitly settle or discard all construction payments before changing ownership. If captured materials are intended as loot, give them a defined and visible rule.

## 6. Refitting units can march and fight before the refit finishes

**High · Very high confidence**

`Forces.cs:117–127,152–156`  
`World.cs:685–690,698,777`  
`Siege.cs:22–26`  
`MilitaryScreenUI.cs:101–102`

The military screen explicitly promises that a refitting unit cannot move or fight until completion.

A direct move checks `u.refitting`. However, the end-of-turn movement reset restores the unit's movement points, and stack movement does not exclude refitting companions.

A player can start a lengthy refit, join the unit to another stack and march it out of the city. It can also contribute to a stack attack.

The refit completion code does not require the unit still to be in its original city.

**Fix:** Exclude refitting units from movement, attack groups and ranged actions. Keep their movement at zero until the order finishes or is cancelled.

## 7. Military spending can produce additional shields twice, or without paying for them

**High · Very high confidence**

`World.cs:449,762–769`  
`Forces.cs:22,54–68`  
`EmpireBalance.cs:29–34`

Scouts have positive attack, so they qualify as combat builds. They have zero national service cost, so they remain city-produced units.

`ArmyShields()` awards the city's military budget to a Scout under construction. `ArmsLines()` also awards that budget to national military production.

When national orders are active, one military allocation can therefore benefit both lines. When there are no national orders, `MilitaryShareOn()` can leave the gold in the treasury while the Scout still receives bonus shields.

**Fix:** Give military allocations one destination. With national forces enabled, remove the city-production military bonus unless its gold is separately deducted.

## 8. Catapults and War Galleys bypass their material requirements

**High · Very high confidence**

`MaterialEconomy.cs:31,41–49,105`  
`Forces.cs:22,85–99,139–166`  
`World.cs:482`

The material rules assign:

| Unit | Timber requirement |
|---|---:|
| Boat | 6 |
| Galley | 16 |
| Catapult | 12 |
| War Galley | 20 |

Catapults and War Galleys are national formations. They cannot be trained through normal city production.

The material allocation system examines city production and Worker jobs. National force orders consume arms and reserve service, but do not install or deduct timber.

Consequently, the two military units can avoid their listed timber costs entirely.

**Fix:** Include national formation orders in the material allocation system and its forecast.

## 9. Two Workers can create incompatible improvements on the same tile

**High · High confidence**

`World.cs:524,713,725–731,739–752`

Workers can share a tile without belonging to the same Worker team.

Two independent Workers can start different legal jobs on the same currently unimproved tile. For example, a farm and a mine where the terrain and resource permit both.

When the jobs complete, `ProcessJobs()` checks territory and passability but does not repeat the improvement compatibility checks. Both flags can be set.

`TileYield()` then awards both the farm's +2 food and the mine's +2 production.

**Fix:** Reserve incompatible jobs by tile, and revalidate improvement legality immediately before completion.

## 10. The Treasurer can calculate the wrong benefit from reducing science

**Medium-high · Very high confidence**

`DebtAdviser.cs:19–21`  
`World.cs:425–427,438–449`

The Treasurer simulates a spending change by altering science and military rates, but leaves the nation's tax category unchanged.

The actual science-setting method recalculates tax. Tax affects contentment, which can cause disorder, which in turn eliminates production and gold.

A reduction from 50% science to 30%, for example, changes the normal tax category from 1 to 2. The advice calculation omits the resulting loss of one content slot.

A player following emergency financial advice could receive less gold than promised or even provoke disorder.

**Fix:** Use the same rate-setting and happiness logic for previews and actual changes, restoring the original state afterwards.

## 11. Settlement recommendations count resources the player cannot yet exploit

**Medium · Very high confidence**

`SettlementStrategy.cs:49–65,119–122`  
`World.cs:124–129,422`  
`CityStrategy.cs:7–14`

The settlement adviser uses raw `TileYield()` to evaluate potential worked tiles.

Actual city production uses `EffectiveTileYield()`, which removes resource bonuses until the relevant technology is known.

This means a site can receive a higher score and display stronger early yields because of resources whose economic benefits are still unavailable.

The adviser can even favour a site partly because of an undiscovered resource.

**Fix:** Calculate projected yields using current knowledge and technology. Display future resource potential separately.

## 12. Unfed Workers can contribute to grouped construction

**Medium · Very high confidence**

`EmpireBalance.cs:214–223`  
`World.cs:725,734,739–748`  
`MaterialEconomy.cs:52–54`

Food shortages mark units as unfed, remove their movement and describe them as unable to act.

`ProcessJobs()` excludes unfed Workers when selecting the Worker who starts processing a job. However, it then retrieves the entire Worker team without excluding unfed members.

If one member is fed, hungry teammates still contribute construction progress. Material allocation also counts them.

**Fix:** Filter unfed members consistently from team work rates and remaining-turn calculations.

---

### What I did not establish

I did not find a sufficiently convincing ordinary-play collection-modification crash in the requested turn loop. Several important loops correctly use snapshots through `ToList()` or similar mechanisms.

There are fragile null assumptions in save validation, particularly `World.cs:879–883` and `BuildingMaterials.cs:69`, but I could not establish an ordinary supported old-save path that reliably reaches them. I would not count those as confirmed defects without historical save fixtures.

---

# Part B — Game design and balance

Ranked by how much I expect each change to improve the first two hours for a new player.

The numerical examples assume Standard speed, Steward difficulty, modern rules, and no special civilisation bonuses unless specified. The normal game setup enables national forces, materials, garrisons, statecraft and food rations in `RealmGame.cs:103`.

## 1. The first expansion risks feeling like an economic punishment

**Priority: Very high**

`World.cs:146,482,757`  
`EmpireBalance.cs:98–100,173–181,245–257,265–284`  
`SettlementStrategy.cs:16,30,65–72`

A Settler costs **90 production**, consumes one population and empties the producing city's food store.

The new city then introduces a combination of costs and penalties.

| Consequence | Current rule |
|---|---:|
| Basic city upkeep | 1 gold |
| Cut-off city | 2 gold |
| Cut-off happiness | −1 content |
| Ordinary road | 1 gold per owned tile per turn |
| Bridge | 2 gold per owned tile per turn |
| Connected non-capital city | +3 gold |
| Minimum settlement spacing | 4 tiles |

There is an especially important interaction here. Once there are two disconnected cities, **both can count as cut off**, including the original capital.

That can introduce four gold of isolation penalties across the empire before counting the new city's upkeep.

An experienced player can plan road construction and expansion around this. A beginner who successfully saves up for a Settler may conclude they have made a terrible mistake by founding their second city.

**Change:** Give newly founded cities a 15-turn connection grace period and exempt the capital from cut-off penalties. Show the remaining grace on the city screen.

The player would still need to build an economic network, with time to understand why.

## 2. The opening has too many simultaneous failure conditions

**Priority: Very high**

`World.cs:438–449,775–778`  
`EmpireBalance.cs:65–71,203–223`  
`Forces.cs:22–29,42–47`  
`Garrison.cs:9–14`

An early empire is managing food, gold, production, timber, stone, science, military arms, service capacity, citizen happiness, connectivity and military protection.

Several failures reinforce each other.

- Food shortages immobilise units and reduce contentment.
- Negative treasury balances reduce combat strength and contentment.
- Disorder removes gold and production.
- Service shortfalls cost another two gold per missing service.
- Cut-off cities reduce happiness and increase spending.

That creates a credible downward spiral. The player who is struggling has fewer working systems available to recover.

**Change:** Introduce a staged opening on the learning difficulties. For the first 30 turns, make food shortfalls and service shortfalls warnings with reduced penalties. Introduce their full effects through explicit adviser objectives.

The strategic relationships can remain intact on Steward and above.

## 3. Basic buildings take too long during the Dawn Age

**Priority: Very high**

`World.cs:161–165,479–481,761–771`  
`Civilisations.cs:162`  
`BuildingMaterials.cs:15–26`  
`CityCare.cs:90`

The ordinary building tiers are 40, 60 and 80 shields. During the Dawn Age, normal building production costs are doubled.

At five production per turn, the opening looks approximately like this.

| Building | Dawn production | Gold | Materials | Turns alone | Turns with another line* |
|---|---:|---:|---:|---:|---:|
| Granary | 80 | 10 | 13 | 16 | 40 |
| Library | 80 | 10 | 13 | 16 | 40 |
| Walls | 80 | 10 | 13 | 16 | 40 |
| Workshop | 120 | 15 | 20 | 24 | 60 |

\*At five output, the building receives two shields and the unit receives three. Estimates assume no changing yields, era transition or supply shortage.

A first-time player building a Worker and Granary together could spend a substantial fraction of the opening waiting for a visible improvement.

The other problem is that finishing the Dawn Age can suddenly halve an unfinished project's required production. Experienced players have an incentive to delay construction.

**Change:** Remove the Dawn multiplier from Granaries, Libraries and Walls. Reduce it to 150% for other ordinary buildings.

A foundational building should arrive early enough for its benefit to teach the player something.

## 4. The research cap makes science investment a potential trap

**Priority: Very high**

`World.cs:39,425–427,449,509–512,775–776`  
`EmpireBalance.cs:227–237`  
`Difficulty.cs:21–26,47`

Science begins at 50%. The regular maximum is 60%.

Research receives a per-turn cap derived from technology cost and game speed.

| Speed | Intended minimum research duration |
|---|---:|
| Quick | 4 turns |
| Standard | 7 turns |
| Long | 10 turns |

For a hypothetical 70-science technology on Standard, the cap is 10 science per turn.

An empire producing 16 science contributes 10. The other six are discarded by the per-turn calculation. Ordinary completion overflow is handled separately.

Libraries, science-focused cities and higher science spending can therefore have no immediate effect on discovery speed, while still costing the player gold or alternative production.

The cap is also approximate because of integer rounding.

**Change:** Automatically return unused capped science from trade to the treasury, and clearly display a breakdown such as **“16 science produced, 10 applied, 6 returned as gold.”**

This preserves pacing while making research investment understandable.

## 5. Debt escalates too quickly for a turn-based learning game

**Priority: High**

`World.cs:438–449,677,775`  
`EmpireBalance.cs:65–71`  
`DebtAdviser.cs:15–36,44–60`

The consequences of consecutive unpaid turns are severe.

| Unpaid turn | Consequence |
|---|---|
| First | −1 content in every city and −1 combat strength |
| Second | A soldier deserts |
| Third and subsequent | Continued desertion and eligible building sales |

A Warrior has base attack and defence of one. A one-point penalty is consequently enormous in the opening.

The Treasurer is a good feature, but a player who needs a Worker to finish a road or a city to grow may have insufficient time to recover before losing assets.

**Change:** Introduce a three-turn debt recovery window. Apply warnings immediately, combat penalties on the third unpaid turn, desertion on the fifth and asset liquidation on the seventh.

This gives the player an opportunity to solve the problem they have just learned about.

## 6. National military production is disproportionately generous beside civilian production

**Priority: High**

`Forces.cs:22–30,42–47,54–68,139–166`  
`World.cs:146,449`  
`Civilisations.cs:162`

National arms production starts with three free arms plus one per orderly city.

With one city, no military spending and no special buildings, that produces four arms per turn.

| Project | Base cost | Approximate turns |
|---|---:|---:|
| Warrior | 30 arms | 8 |
| Archer | 50 arms | 13 |
| Spearman | 50 arms | 13 |
| Worker at 5 city production | 20 shields | 4 |
| Settler at 5 city production | 90 shields | 18 |
| Dawn Granary at 5 city production | 80 shields | 16 |

The military programme runs independently of city production. Training a Warrior does not normally delay building that Granary.

Service capacity provides an important constraint, but until the constraint is reached, raising free military production is extremely attractive.

**Change:** Reduce base arms from three to one, and grant a temporary two-arm capital levy until the player fields their first two formations.

This preserves early safety and makes later military investment meaningful.

## 7. Archers look like the safest and most efficient general-purpose military investment

**Priority: High**

`World.cs:130–146,677–698`  
`Siege.cs:14–29`  
`Barbarians.cs:124–138`  
`Wildlife.cs:161–167`  
`Forces.cs:22`

The basic comparisons are revealing.

| Unit | Attack | Defence | Cost | Service |
|---|---:|---:|---:|---:|
| Warrior | 1 | 1 | 30 | 1 |
| Archer | 2 | 1 | 50 | 1 |
| Spearman | 1 | 2 | 50 | 1 |
| Horseman | 3 | 1 | 65 | 2 |

The Archer has twice a Warrior's basic attack, the same service requirement, ranged attacks at up to two tiles and zero retaliation when attacking through the ranged damage rules.

The no-retaliation rule also applies to offensive attacks against animals, raiders and barbarian camps.

Melee units still have a role in capturing cities and holding ground. Nevertheless, the obvious efficient composition is likely to become a minimal melee screen with as many Archers as possible.

**Change:** Give Archers a one-turn setup requirement for attacks at distance two, while retaining immediate attacks at distance one.

That creates a tactical cost without making ranged units unappealing.

## 8. A Scout is surprisingly close to a superior opening Warrior

**Priority: High**

`World.cs:130–152`  
`Forces.cs:22,32`  
`UnitLimits.cs:16–25`  
`Garrison.cs:24–38`

| Attribute | Scout | Warrior |
|---|---:|---:|
| Attack | 1 | 1 |
| Defence | 1 | 1 |
| Movement | 6 | 4 |
| Base cost | 20 | 30 |
| Upkeep value | 1 | 2 |
| National service | 0 | 1 |
| Counts as garrison | Yes | Yes |

Scouts also move freely through terrain that slows other units.

Their unit limit is the main protection against abuse. With one to three cities, the empire can normally have one Scout.

Even so, the first Scout is an exceptionally attractive fighter, explorer and cheap garrison. Its zero service cost also undermines the distinction between civilian production and military formations.

**Change:** Keep the Scout's movement and price, but give it a specific reconnaissance role. Remove martial-law benefits and impose a one-point offensive penalty against organised military formations.

The Scout should remain excellent at finding the world.

## 9. Centralised government appears too rewarding for the size of ordinary early empires

**Priority: High**

`Statecraft.cs:19–30,39–49,53–71`  
`World.cs:449`  
`Forces.cs:165`  
`Difficulty.cs:22`

After Laws, Centralised statecraft awards simultaneous science, production and gold bonuses.

| Cities | Centralised bonus |
|---:|---:|
| 1–3 | +40% |
| 4 | +32% |
| 5 | +24% |
| 6 | +16% |
| 7 | +8% |
| 8+ | 0% |

It also supplies veteran formations and can grant diplomatic influence.

Its principal expansion penalty is a 50% increase in Settler cost. Expansive offers 25% cheaper Settlers, increased service capacity and 33% cheaper expansion costs.

However, the Steward AI's ordinary target is four cities. The economic bonus is therefore extremely effective at a normal early empire size.

The minimum commitment is 15 turns, with five turns of transition. An experienced player can expand first and then enjoy substantial permanent bonuses.

**Change:** Cap Centralised at 25%, declining by five percentage points per city after the third, and remove the automatic veteran benefit until the military balance is better established.

Balanced should remain a credible choice after Laws.

## 10. Garrison and disorder rules are likely to feel unpredictable

**Priority: Medium-high**

`Garrison.cs:9–14,24–39`  
`World.cs:437–449`  
`Barbarians.cs:68–70,99–104`

The base content allowance is four. An unguarded city loses one content slot at population six and two at population thirteen.

A soldier within two tiles prevents fear. A soldier inside the city can also supply martial content. Occupied cities have further rules about how those soldiers are counted.

The distinction matters because disorder occurs when unhappy Workers outnumber content Workers.

At population six, with no other modifiers:

- Four content slots produce four content and two unhappy Workers.
- Three content slots produce an even split, so the city remains orderly.
- Two content slots produce disorder, eliminating gold and production.

A single additional penalty from tax, hunger, isolation or arrears can cross that boundary.

There is another complication. A soldier two tiles away reassures citizens, but does not protect the city from barbarian plunder. That requires a soldier inside the city.

**Change:** Add a permanent city status line showing the exact margin and separate protection states.

> **Order 3–3 · One more unhappy citizen causes disorder**  
> Guard nearby ✓ · Protected from plunder ✗

Give the player the information needed to anticipate the problem before moving a unit.

## 11. Wildlife and barbarians create overlapping early pressure with inconsistent difficulty scaling

**Priority: Medium-high**

`Wildlife.cs:16–26,58–80,87–95,107–127`  
`Barbarians.cs:14,27–53,61–75,99–104`  
`Difficulty.cs:21–30`

Early wildlife density is multiplied by three. Hunters start targeting units on turn eight and can sense prey at seven tiles. Several species move three steps per turn.

Barbarian camps begin appearing from turn twelve, can produce their first raider two turns later, and normally produce another every seven to ten turns.

A Dawn-era barbarian raid can take 15 gold. The starting treasury is 20 gold, so a single raid can remove an amount equivalent to 75% of initial cash.

Difficulty changes the population targets, but minimum populations remain, and the earliest activation turns do not change.

Pilgrim has a 140-turn rival war grace period, yet a beginner can face wildlife and barbarian pressure before turn 15.

**Change:** Give Pilgrim and Novice a unified wilderness grace period. Hunters begin targeting civilian units on turns 25 and 18 respectively, and barbarian camps begin on turns 35 and 25.

Experienced players can retain the existing opening pressure.

## 12. The material system creates considerable management for resources every city produces automatically

**Priority: Medium**

`BuildingMaterials.cs:15–26,51–67`  
`MaterialEconomy.cs:30–34,41–71,128–157,175–184`  
`SiteCompetition.cs:25,32`

Every city produces one timber and one stone per turn automatically.

Starting stocks are ten of each, plus five per existing city when the system is enabled. Worked forests and hills add more. Dedicated camps generally produce two to four per turn.

Normal building material costs are approximately one-third of their base production cost.

Consider a Dawn Granary at five production per turn.

- Construction time is approximately 16 turns.
- Material requirement is 13 total.
- Passive city generation during construction is 16 timber and 16 stone.

In many ordinary opening circumstances, the city produces considerably more material than the building consumes, even without deliberate resource development.

Then a bridge arrives costing 20 timber or a Fort requires 12 stone and four timber. The material economy can suddenly become important after teaching the player that it rarely matters.

The forecasting, urgency controls, installed amounts and supply ordering are impressive pieces of engineering. Their player-facing value depends on the frequency of genuine competing demands.

**Change:** Remove routine material requirements from basic buildings such as Granaries and Libraries. Concentrate the system on Walls, Workshops, bridges, ships, siege equipment and Wonders, where material decisions have a clear strategic identity.

---

# What I would put in the next release

Given the owner's priorities in `Unity/Design/OWNER-PRIORITIES-2026-11-29.md:7–14`, I would use the following order.

| Priority | Work | Reason |
|---|---|---|
| **P0** | Camp construction save validation | Prevent loss of playable campaigns |
| **P0** | Transport capacity, passenger ownership and sinking | Prevent illegal game states |
| **P1** | Capture payments, refits and military production | Restore economic consistency |
| **P1** | Settlement estimates and Treasurer calculations | Make advice trustworthy |
| **P1** | Second-city grace period and debt recovery | Prevent early economic collapse |
| **P2** | Dawn construction speed and research waste | Improve opening pace |
| **P2** | Scout, Archer and Centralised balance | Preserve meaningful choices |
| **P2** | Wilderness difficulty and clearer city warnings | Improve the learning experience |

## Five regression scenarios I would insist on before public release

1. **Save during every Worker action.** Include camps, combined teams, automated Workers, interrupted construction and AI Workers. Reload and advance five turns.
2. **Transport and combat.** Attempt to embark oversized stacks, merge ships, separate ships, sink transports by ranged attack and save with passengers aboard.
3. **Capture an economically active city.** Include partially paid buildings, installed materials, queued projects, national refits and an unfinished Wonder. Reconcile every stockpile afterwards.
4. **Play the first 50 turns on Pilgrim and Steward.** Found a second city, connect it, deliberately enter debt, recover and compare every adviser prediction with the actual following turn.
5. **Run representative campaigns to turn 150.** Record living civilisations, city counts, technology progress, treasury, arrears, idle production, unit losses, material shortages and turn-processing times across multiple seeds.

---

# What I could not judge without playing

There are important limits to this review.

- I could not establish how enjoyable movement, exploration or combat actually feels.
- I could not measure real research dates, expansion dates or economic collapse rates across generated maps.
- I could not determine whether the current UI already compensates effectively for some of the underlying complexity.
- I could not measure Unity frame times, end-turn delays, memory consumption or save/load performance.
- I could not verify historical save migration against genuine saves from older releases.
- I could not establish how frequently the identified exploits occur in ordinary play.

The defects are source-level findings. The balance recommendations are hypotheses supported by the implemented numbers and need controlled playtesting before wholesale adoption.

## Overall judgement

Paradigm Realm's strongest feature is the relationship between its systems. Roads influence economics, military organisation depends on population, terrain shapes settlement, and political choices change the character of an empire. Those are good foundations for a distinctive 4X game.

Its greatest weakness is that **the player can suffer the consequences of several systems before understanding any one of them**.

For a public release, I would measure the next version against one simple question:

**Can a completely new player reach turn 50, understand why their empire is succeeding or struggling, and already have a plan they are excited to carry out over the next 20 turns?**

That is where I would concentrate development effort now.

No files were changed, and no build, Unity session, commit or push was performed.