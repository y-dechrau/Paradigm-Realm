# Soldiers, stage three: ties that need no pictures

Owner order, 21 December 2026: "Build stage three". This is stage 3 of `../README.md` section 7: equipment research (B), home-town words (4), upkeep in kind (8). Rules only; no new picture, no SpriteCook credits, no save version change (five new fields on a unit load as 0 or false).

All three apply only with national forces (every game begun from the menu) and to every people, rivals included.

## What is built

### B. Arms from research (`SoldierTies.cs`: `CarriesArms`, `IssueArms`, `ArmsStrength`, `ArmsDue`, `RefitGoal`)

The game already had technologies that give a class of soldier +1 attack or +1 defence (the "A:" and "D:" effects in `MinorTechnologies.cs`: Archery, Feudalism, Military Science, Rifling, Flight and the smaller ones). Until now every soldier had the benefit the turn it was learned.

- A land formation now carries what it was issued (`Unit.kitA`, `kitD`; `kit` 0 means never set).
- A **new** formation is issued everything its people know.
- A formation **in the field** gets later arms by the Refit order in one of its towns. When no later soldier can be had, the same order re-equips the same soldier ("Re-equip", a quarter of its price in arms, at least 1). A refit to a later soldier issues everything too.
- Units that are not formations (Scouts, Workers, healers, ships) have the benefit at once, as before.
- A formation from an older save is issued in full once, on loading.
- No strength number is new: this changes how the existing bonuses arrive, not how large they are.
- Research cards say "(those in the field: by refit)".

### 4. A word from the home town (`TownWord`, `GiveHomeWord`, `HomeStrength`)

A land soldier that is not an engine or a healer takes one word, once, from the town that raised it (`Unit.homeWord`):

| Town | Word | Rule |
|---|---|---|
| Stands on a hill, or has 4 hills or mountains in its land | Highlanders | +1 attack and defence while standing on hills or mountains |
| Otherwise, 6 woodland tiles in its land | Rangers | +1 attack and defence while standing in woodland |
| Otherwise, beside the sea | Marines | +1 attack against an enemy standing beside the sea |
| Otherwise | none | |

The word is kept through refits and whatever becomes of the town. The town picker on Military > Forces says what a town raises; the formation's line, the panel under the list and the unit card on the map show the word.

### 8. Upkeep in kind (`SoldierTiesTurn`, `Unit.shortSupply`)

Once a turn for each people: a formation whose resource no longer reaches the capital, or a rider beyond what the horse pastures, Deer pastures or Kennels keep (the oldest formations keep their mounts), is **under-supplied**: 1 attack less until the supply is restored. Nobody is disbanded. The player gets one note when formations go short and one when they are supplied again. Only the first resource counts; the second (soft) resource of stage one still only makes raising dearer.

## Decisions taken for the owner

- **Equipment research uses the bonuses the tree already had**, not new ones. The proposal's examples (stirrups, drill) would have added new numbers on top of a scale where every point matters; this way the stage adds a choice (bring soldiers home to re-equip) and no new strength.
- **Thresholds for the words** (4 high tiles, 6 woodland tiles) are first guesses, set so that not every town gives one.
- **Marines have no defence bonus.** Coastal towns are common; +1 defence in every one of them would be large.
- **Soldiers already in a saved game take the word of their present home town** at the next load or turn.
- **A refit that asks no more service is no longer refused** when the realm is over its service limit (found while testing; it blocked re-equipping).

## ChatGPT's part (`CHATGPT-ADVICE.txt`)

Read-only review of the plan before the code was written.

**Taken**
- Old saves must be given their arms on loading, not at their first fight, or they would get later research free.
- An existing Wild Hunt must be able to re-equip at its limit, and a re-equip order must not count as a second Wild Hunt (`EliteReason`).
- The re-equip price is a quarter of the soldier's own price, not `RefitCost`'s usual sum, which a missing second resource would inflate.
- The unit card's Refit button and the Forces page had to learn the new target (`FoundationUI.cs`, `MilitaryScreenUI.cs`), and rivals refit on `RefitGoal`.
- Marines only against a real enemy; beasts counted in three separate pools; orders in the programme not counted as shortage.

**Not taken**
- Capping the stack of bonuses (a Greenwood Bow raised in a woodland town has +2 in woodland; under-supply and unpaid arrears together are 2 attack less). Left as it is and listed here for the owner.
- Its note that rivals only refit when their programme is empty: true before this stage and unchanged.

## Checks

- `SoldierTieChecks` (run with `-ruleChecks`): 35 rule checks over the three ties. All 12 rule-check sets pass.
- `-hudShot <folder> -forcesOnly`: 33 probes pass, no exceptions; saves `ties-picked.bmp`, `ties-ordered.bmp`, `ties-town-picker.bmp` (copies in `screens/`).
- These are rule checks and screenshots in the built game, not Unity playtesting. Not hand-played.

## Not built, not measured

- Rivals do not choose a town for the word it gives, and do not march soldiers home to re-equip: they re-equip only those already standing in a town.
- Whole games have not been run: the effect on rivals' strength of arms arriving later is unmeasured.
- Warships still get research at once.
- Unity is signed out: installed as a csc-built `Assembly-CSharp.dll` in both `BUILDS\0.29`.
