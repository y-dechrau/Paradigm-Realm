## 1. Code changes and hard-coded assumptions

All paths below are relative to `Unity/Assets/Scripts`. I read sections 3, 6 and 7 of the design document.

### Required changes

| File:line | Change |
|---|---|
| `World.cs:142` | Append the eight `UnitNames`, IDs 16–23, in the requested order. |
| `World.cs:145–146` | Extend `Attack` and `Defence`. `Power` already aliases `Attack`. |
| `World.cs:148–149` | Extend `IsRanged` to 18, 19, 21 and `Mounted` to 22. Add shared `IsSiege` and `AgainstMounted` predicates. |
| `World.cs:154,158,160,162,164` | Extend `Moves`, `UnitCosts`, `UnitTech`, `UnitResource`, `Upkeep`. Add an aligned secondary resource array. |
| `World.cs:727` | Spearman's +2 defence against mounted is hard-coded to type 7. Include Pikeman. |
| `World.cs:739` | Prevent new ranged units capturing cities, using `IsRanged`. |
| `World.cs:749` | Both firing eligibility and Catapult wall destruction are hard-coded. Generalise both. |
| `World.cs:758–762` | Replace `UpgradeOf` mapping. Review obsolescence and legacy gold upgrades. |
| `World.cs:855` | Rival ranged attack explicitly checks 4 and 9. |
| `Forces.cs:22,32–33` | Extend `Service` to 24 entries. Crossbowman = 1. Consolidate duplicate mounted predicate. |
| `Forces.cs:87–101` | Stable eligibility, secondary resource surcharge and actual raise price. |
| `Forces.cs:107–122` | Apply consistent resource and price handling to refits. |
| `ForcesAI.cs:11,24–27` | Extend or derive `LandFormations` and replace strongest-first selection with role-aware scoring. |
| `ForcesUI.cs:18` | `FormationRole` identifies siege solely through type 9. Implement shared card tags here. |
| `MilitaryScreenUI.cs:89,95–97,115–126` | Display tags, actual arms cost, surcharge, turns and requirements. |
| `FoundationUI.cs:115,117` | Upgrade price display and hard-coded Archer/Catapult firing button. |
| `Naval.cs:19–20` | Add `FrigateUnit=23`. Use `(type>=12 && type<=14) \|\| type==23`. **Do not extend the contiguous range to 23.** |
| `NavalAI.cs:57–58,66` | Count both warship types, choose appropriate available ship and recognise Frigate as a fighting ship. |
| `MinorTechnologies.cs:104` | Siege classification currently recognises only type 9. |
| `EmpireBalance.cs:205` | Extend the heavier unit ration classification to appropriate new riders, engines and ships. |
| `MaterialEconomy.cs:31` | Extend `UnitTimber` for the new engines and ship where applicable. |

Technology keys in requested order should be `maths`, `feudalism`, `engineering`, `engineering`, `military_science`, `military_science`, `rifling`, `printing`.

The upgrade mapping should be:

```text
2 → 16
7 → 17 → 20 → 6
4 → 18 → 20 → 6
8 → 5 → 22
9 → 19 → 21
14 → 23
```

### Art and animation

| File:line | Finding |
|---|---|
| `RealmGame.cs:406` | `people` already uses `UnitNames.Length`. |
| `VisualOverhaul.cs:53–60` | Supply `Resources/Visuals/unit-16.png` through `unit-23.png`. Ship fallback currently covers 12–14 only. |
| `VisualOverhaul.cs:189,203,235` | Species overrides, guard sprite generation and Archer-only arrow animation. |
| `SpeciesPeoples.cs:45` | Map Crossbowman to archer, Cavalry to cavalry, both engines to siege, or deliberately use their common art. Otherwise new land units default to warrior art. |
| `SpeciesMotion.cs:27` | Uses the same species mapping. |
| `PixelArt.cs:2069,2092,2099–2107` | Generated poses and guard equipment contain old mounted, siege, archer and armour IDs. |
| `MotionUI.cs:18–32` | Dynamic `Movement/unit-NN-move-00..05` lookup. Missing clips already fall back. |
| `CombatMotion.cs:15–21` | Dynamic `Combat/unit-NN-attack-*` and guard lookup. The `16` here is a **frame limit**, not a unit limit. |

### Already generic — no roster expansion needed

- `World.cs:491–492,499–503` — unit project encoding and choices support the appended IDs.
- `World.cs:938–939`, `ValidWhy.cs:21,27–28`, `Forces.cs:183` — validation uses dynamic bounds or building membership.
- `UnitLimits.cs:16–24` — unlisted types default to unlimited.
- `Siege.cs:23–25` — stack combat uses `Power`.
- `CityCare.cs:56–59,89–93` — affordability and guards use generic tables.
- `CityNotices.cs:38`, `RivalWar.cs:14,18–30` — guard and soldier counting already use power and naval classification.
- `MilitaryScreenUI.cs:79,111–113` — formation enumeration and scrolling already scale.
- `WorldContent.cs:115–116` — technology benefits derive from the tables.

Also review `ResourceBalance.cs:108`, `DiplomacyDepth.cs:57`, `DiplomacyRequests.cs:98` if secondary resources should influence rival trade priorities.

## 2. Saltpetre

**Yes. Use resource 98.** `ResourceRegistry.cs:130` defines Saltpetre as a strategic, land-placed, mined resource revealed by `military_science`.

Timber also exists as resource **53**, `ResourceRegistry.cs:85`. Iron is 2 and Horses 4.

One important distinction: connected Timber resource 53 and the national timber stockpile are separate systems. `MaterialEconomy.cs:31,48–49` handles city production materials. National raises in `Forces.cs:99–102` currently charge arms only. Avoid accidentally requiring both forms of timber without an explicit design decision.

For the soft resource, use a shared price function returning `(baseCost*3+1)/2` when missing. Store that price when ordered and use the same calculation in the preview.

## 3. Stable

I recommend **building ID 48**, appended at the end of the arrays. Faith buildings occupy 45–47 (`FaithBuildings.cs:10`), wonders 60–64 and projects 70–72 (`EmpireSystems.cs:11–12`).

- `World.cs:173–177` — append `48`, `"Stable"`, cost `40`, technology `TechnologyCatalog.Index("horseback")`. Cost and technology are my recommendations.
- `World.cs:450` — existing building list storage supports it automatically.
- `EmpireSystems.cs:31` — add the building effect description.
- `UiArt.cs:19–20` — supply `Resources/CityIcons/icon-48.png`.
- `CityScreenV5.cs:120–124,145–152` — existing building enumeration should display it automatically.
- `CityStrategy.cs:127–139` — prioritise a Stable when the rival has horses.
- `CityZoomShot.cs:13` — checks that every building has painted art.

**Check the Stable in `Forces.cs:95`, after resolving the home town and before `MusterReason`.** Share that eligibility check with `DeployCity` at 80–84, rival town selection at `ForcesAI.cs:34–37`, `Muster.cs:70` and uncompleted order reassignment at `Forces.cs:135`.

Keep completed deployment at `Forces.cs:165–171` independent of the new building requirement so existing saved orders can finish.

## 4. Rival recruitment

`ForcesAI.cs:24–27` currently scores eligible land formations as:

```text
10 × (Attack + Defence) − 3 × Service
+ 40 if ranged troops are underrepresented
```

It does **not** consider arms cost here. `CityCare.cs:93` separately favours defence, then cost.

My one change would be **choose the most underrepresented eligible role first, then the strongest affordable unit within that role**. Count existing troops and pending raises. Start with 40% line infantry, 20% anti-mounted, 20% ranged, 10% mounted and 10% siege, redistributing unavailable roles.

Warships need separate attention. `ForcesAI.cs:11` excludes them, while `World.cs:846` suppresses city-trained formations under national forces. Simply adding Frigate to `NavalAI` may leave rivals unable to raise either warship.

## 5. Risks and balance

**Keep out of stage one:**

- New persistent per-unit tag fields. Derive tags from type.
- Retroactive Stable requirements, resource-loss penalties or repricing saved orders.
- Skirmish and Guard combat changes until their eligible units and exact bonuses are specified.
- Race-specific troops and new animation requirements.

**Existing checks that will need attention:**

| File:line | Reason |
|---|---|
| `EmpireChecks.cs:11–12,34` | Extend alignment checks to Defence, Service and secondary resources. Preserve building tiers. |
| `EmpireChecks.cs:159–160` | Expects Warrior → Spearman and a particular gold price. |
| `FoundationChecks.cs:68` | Expects upgrade to type 7. |
| `ContentChecks.cs:865` | Expects copper to obsolete Warriors. |
| `ForcesChecks.cs:32–34,53–57` | Warrior refit fixtures need Mathematics and Iron. |
| `ForcesChecks.cs:19–30` | Preserve existing mounted refit and horse reservation behaviour. |
| `ContentChecks.cs:290,458–459` | Extend guard sprite and species art coverage. |

**Balance:** the proposed numbers broadly fit `World.cs:145–153`. My greatest concern is Bombard at 6/1 with risk-free ranged damage and automatic wall destruction. Cavalry at 6/3 is reasonable if Pikeman receives the existing +2 mounted defence, giving it effective defence 6. Crossbowman at 3/2 and one service point is attractive enough to warrant a meaningful arms premium over Swordsman.

One further trap is `World.cs:761`: obsolescence walks the entire upgrade chain. A later available successor can hide an earlier unit even when the intermediate refit is unavailable. Test that explicitly, particularly Archer → Crossbowman → Musketeer.

**Verification:** read-only source review. I made no edits, builds, commits or pushes. I could not verify generated-map Saltpetre frequency, actual sprite availability, Unity UI layout, save round-trips or combat balance through playtesting.