# Paradigm Realm UI redesign — implementation map

Read-only review of the current checkout against `Unity/Design/UI-Redesign-2026-12-12/BRIEF.md`. All source paths below are relative to `Unity/Assets/Scripts/`.

**Three important findings before implementation**

- The old technology information page **is inside `TechTreeScreen.cs`** in this checkout. It is a separate subview within the modern research screen.
- The Cities ledger currently gives potentially optimistic production forecasts because it uses `LineOutput()` instead of accounting for the modern production split.
- Civics currently retrieves exact rival statistics after contact. The proposed intelligence restrictions require changing that behaviour explicitly.

## 1. Cities — Imperial City Ledger

### Entry and drawing

| File and lines | Responsibility |
|---|---|
| `HudTheme.cs:37–39,193–206` | Cities rail entry |
| `UiArt.cs:35–38` | `OpenRailScreen("Cities")` |
| `InterfaceV4.cs:51–62,84–89` | `OpenDetails("Cities")`, `DrawDetailsScreen()`, Back and shared scrolling |
| `CivicsUI.cs:69–89` | `CityLineText()`, `DrawCitiesTable()` |
| `EmpireUI.cs:57–65` | `DrawEmpireAdvisors()` and wonders |
| `FoundationUI.cs:20` | `OpenCity(c)` |
| `InterfaceV4.cs:106 onward` | Individual `DrawCityScreen()` |

State is `detailsScreen=="Cities"`, `detailsScroll`, `citiesPick` (city ID, −1 closed) and `citiesPickBuilding`.

The current ledger and adviser section are consecutive calls inside the same scrolling area. Separate them visually without losing the second call.

### Authoritative city data

| Display | Source |
|---|---|
| Settlements | `world.cities.Where(c=>c.owner==0)` |
| Name, size, stored food | `c.name`, `c.pop`, `c.food` |
| Capital | `world.CapitalCity(0)` in `MiniMapLayers.cs:116`, backed by `CapitalOf()` in `CivLore.cs:303`. `Capital(0)` in `Victory.cs:18` instead follows the recorded capital ID, including a captured original capital. |
| Urban inhabitants | `CityPeople(c)`, `Demography.cs:20–24`. Modern calculation uses era-dependent people per size × population squared. Sum this for the ledger. |
| Food, shields, science, gold | `Yield(c)[0..3]`, `World.cs:445–449`. Food already subtracts citizen consumption. |
| Yield explanation | `YieldBreakdown(c,stat)`, `CityScreenRules.cs:10–24` |
| Growth | `GrowthTurns(c)`, `CityScreenRules.cs:28`. Accounts for rations, disorder and growth limit. −1 means no current growth forecast. `GrowthLimit(c)` is in `EmpireSystems.cs:22`. |
| Happiness | `ContentCitizens`, `UnhappyCitizens`, `Happiness`, `Disorder`, `World.cs:439–444`. Causes and advice in `CityCare.cs:10–49`. |
| Resources | `CityResources(c)`, `ResourceDeveloped`, `ResourceLines`, `CityResources.cs:27–76`. Includes worked and idle known resources. Modern rules only. |
| Connectivity | `Connected(c)`, `World.cs:411`, `CutOff(c)`, `EmpireBalance.cs:100`, and `LinkTrade(c)`, `EmpireBalance.cs:260–268`. These measure different things. |
| Production | Unit `build`, `production`, `queue`. Building `buildingProject`, `buildingProduction`, `buildingQueue`. |
| Project name and cost | `BuildNameFor(c,b)` in `PlayNotes.cs:9`, owner-specific overload in `CivLore.cs:310`, `CostFor(c,b)` in `Civilisations.cs:162`. |
| Obstacles | `BuildReason`, `TechAllows`, `World.cs:482–485`, `PlaceAllows`, `EmpireBalance.cs:108`, `PayReason`, `BuildingMaterials.cs:29–34`, `MaterialPreview/Line/Brief`, `MaterialEconomy.cs:148–168`. |

**Food summary needs a clear definition.** Sum `Yield(c)[0]` for the signed city surplus illustrated by the brief. `FoodBalance(0,out need)` instead sums positive food available for troops, deducts their requirements and excludes negative city contributions from that pool (`EmpireBalance.cs:205–213`). Show both separately when useful.

**Production forecast correction.** `CityLineText()` at `CivicsUI.cs:70` uses `LineOutput`, which gives the full production plus applicable military shields. Actual `Produce()` at `World.cs:792–804` splits production when both lines are eligible, gives the odd shield to units, redirects blocked building output and limits progress by materials. Use `LineShare()` and `LineTurns()` (`EmpireBalance.cs:36–38`, `CityScreenRules.cs:29–35`) as estimates, supplemented by payment/material checks. Do not promise completion when indefinitely blocked.

### Interactions to preserve

- Click city name → `OpenCity(c)`. This clears `detailsScreen`, selects `cityId`, resets city-specific scrolls and leaves research.
- Click unit/building → expand that city's corresponding picker. Click again to collapse. Switching lines or cities changes the current picker.
- Preserve the existing eligible options calculation at `CivicsUI.cs:82`. Buildings exclude current and already queued projects.
- **Click an option** → `world.ChooseProject(c,p,Event.current.control)`, update status, close picker, `GUIUtility.ExitGUI()`.
- `World.cs:489–495` defines the actual contract. Normal selection clears that line's queue and resets progress if changing project. Ctrl appends, starts an empty line immediately, rejects duplicate buildings and limits the waiting queue to eight. Units can repeat. Never change the other line.
- Preserve empty-picker messages and civilisation-specific names.
- Keep sorting and selection keyed by city ID. Sorting must not reorder `world.cities`.

### Shortcuts

| Button | Destination |
|---|---|
| World Atlas | `OpenDetails("Atlas")` → `EmpireUI.cs:163 DrawAtlas()` |
| Gates and colonies | Only when `world.HasRealms`, `OpenDetails("Dimensions")` → `DimensionUI.cs:16 DrawDimensions()` |
| Military adviser | `OpenDetails("Military")` → `InterfaceV4.cs:59,83`. National Forces can open `MilitaryScreenUI.cs:35 DrawForcesScreen()` according to `militaryTab`. Otherwise preserve `EmpireUI.cs:66–79 DrawMilitaryAdviser/UnitRow`, including selecting and centring a unit. |

### Wonders

Current enumeration is `World.BuildingIds.Where(World.IsWonder)`. `EmpireSystems.cs:11–13` defines wonders as IDs 60–64. `World.cs:161–165` supplies names and technology mappings.

| ID | Wonder | Technology key | Verified effect |
|---|---|---|---|
| 60 | Grand Archive | `writing` | +3 science per city |
| 61 | Sun Gardens | `calendar` | +2 content capacity per city |
| 62 | Merchant Exchange | `economics` | +3 gold per city |
| 63 | War Academy | `military_science` | Newly trained units receive promotion/victories, also used by national forces |
| 64 | Gatekeeper's Key | `mysticism` | Opens the nearest eligible sealed gateway within ten tiles on completion |

Effects are in `EmpireSystems.cs:17,26`, `World.cs:790–791`, `Forces.cs:165`, `Realms.cs:60–63` and `EmpireBalance.cs:108`. Resolve technology keys through `TechnologyCatalog.Index()` because several are folded into other technologies.

Use `HasBuilding(c,id)` for completed ownership, own `buildingProject/buildingQueue` for progress, and per-city eligibility for availability. Current disclosure at `EmpireUI.cs:62–63` shows the city and nation only for owned or visible cities. Otherwise it says completed in a distant city. `WorldNews.cs:54–64` also supplies legitimate reports of beginnings and completions.

**Missing or deferred:** persistent completion dates and original builders, exact rival progress, a city strategic-importance rating, a city-specific threat rating, and historical ledger trends. Visible hostile units can support a factual nearby-threat indicator. Do not expose hidden AI plans. Sorting, filtering and urgency are new UI logic.

## 2. Technology information

### Exact location

The literal `ORIGINAL DESIGN UNLOCKS` heading is at **`TechTreeScreen.cs:230–231`**. I found no separate old technology information renderer in these scripts.

| File and lines | Responsibility |
|---|---|
| `ContentUI.cs:10,24–33` | `inspectedTech`, tree layout, `EraViewable`, `FocusTechnology`, glyphs |
| `InterfaceV4.cs:336` | `DrawResearchScreen()` clears stale tooltips and calls `DrawExpandedResearch()` |
| `TechTreeScreen.cs:14,94–105` | `techUnlocksView`, `techUnlockScroll`, progress, turns, prerequisites |
| `TechTreeScreen.cs:107–157` | Research shell, era tabs, tree, zoom, pan |
| `TechTreeScreen.cs:161–187` | `DrawChronicleCard()` |
| `TechTreeScreen.cs:188–215` | `DrawChronicleDetail()` overview |
| `TechTreeScreen.cs:217–232` | **`DrawChronicleUnlocks()` — the requested information page** |
| `TechTreeScreen.cs:233–256` | `DrawChronicleQueue()` |

### Navigation and controls

`researchScreen=true` opens research from `UiArt.cs:37`, the HUD research card (`HudTheme.cs:210–223`), end-turn list (`EndTurnList.cs:52`) or research prompt (`GuidePromptsUI.cs:84`).

- Card body selects `inspectedTech`, closes unlocks and resets detail scroll.
- Research button calls `SelectResearch(i)`.
- **View unlocks** sets `techUnlocksView=true` and resets `techUnlockScroll`.
- Pending-edict strip at line 136 opens the same subview.
- Back to overview at line 192 clears `techUnlocksView`.
- Prerequisite and successor buttons call `FocusTechnology(id)`. Preserve its era visibility guard and scrolling.
- Preserve pending permanent edict selection, all three options, previously adopted edicts and `ChooseEdict()`.
- Preserve research queue add/remove, queued prerequisite insertion, click-to-focus, current research focus, disabled reasons, era tabs, Ctrl-wheel zoom, middle-button dragging, zoom buttons and X close.

`ResearchQueue.cs:12–24` contains `QueueReason`, `QueueTechnology`, `Unqueue` and automatic selection of the next eligible item. Do not replace queue insertion with a simple list append.

### Data

| Item | Source |
|---|---|
| Name, era, description | `World.TechNames`, `TechnologyCatalog.Eras/EraNames/Descriptions`, `TechnologyCatalog.cs:9–21,63–76` |
| Graph | `World.Requirements[i]`. Successors are active technologies whose requirements contain `i`. |
| Availability | `world.tech[i]`, `world.research`, `world.AvailableTech()`, `World.cs:502` |
| Progress | `TechProgress(i)` at `TechTreeScreen.cs:94`. Current research uses `world.science`, others use `nations[0].progress[i]`. |
| Cost | `ResearchCost(i)`, `World.cs:511–512`. Includes pace, speed, rules, widely-known discount, Statecraft and difficulty. |
| Forecast | `ResearchTurns(i,0)`, `EmpireBalance.cs:229–236`. Capped science rate, −1 for no output. Existing `TurnsLeft()` caches it. |
| Implemented benefits | `World.ActiveTechBenefits(i)`, `WorldContent.cs:108–137`. Uses keystone effects, minor effects, unit/building technology arrays, governments and explicit folded-key effects. |
| Design-only text | `TechnologyCatalog.Unlocks[i]`, assembled from `LegacyTechnologyCatalog.Unlocks` at `TechnologyCatalog.cs:65–70`. Remove this section from normal presentation. |

There are **180 catalogue slots and 101 active technologies**. Preserve `TechnologyCatalog.Active`, `ChooseActive()` and minor prerequisites (`MinorTechnologies.cs:31–62`). The overview currently truncates benefits to four, tree cards to two. The expanded detail should show the complete verified set.

### Agriculture verification

| Brief example | Actual rule |
|---|---|
| Farm | Yes. Worker job 2 requires Agriculture. `World.cs:746,749–750`. |
| Pasture | Yes, as the farm improvement on applicable resources. There is no independent Pasture worker job. `CityResources.cs:27–35`, `ResourceRegistry.cs:36`. |
| Settler | **No.** Its unit technology is Stone Tools, `World.cs:148`. Training also requires size 2 and other applicable limits, `World.cs:482`. |
| Horses revealed | **No.** Horses use `horseback`, folded into The Wheel. `ResourceRegistry.cs:36`, `TechnologyCatalog.cs:18`, `World.cs:123–129`. |
| Stone Tools prerequisite | Yes, `TechnologyCatalog.cs:14–15`. |
| Wheel, Writing, Basketry, Animal Husbandry successors | Supported by `TechnologyCatalog.cs:18–19` and `MinorTechnologies.cs:17,34–62`. The active Animal Husbandry minor is `m_herding`, distinct from the legacy folded `husbandry` key. |

Agriculture also enables Gardens and, through folded Pottery, Granary. Generate these through actual technology mappings.

**Missing or deferred:** structured benefit categories, authored contextual research recommendations and a complete resource-reveal breakdown. These can be derived from existing rules and `ResourceRegistry` without simulation changes. There is no justification for hard-coding 90 science or treating legacy descriptions as proof of implemented effects.

## 3. Civics — State of the Realm

### Entry and draw chain

`detailsScreen=="Civics"` via the rail and `OpenDetails()`.

- `InterfaceV4.cs:74` calls `DrawCivics()`.
- `CivicsUI.cs:10–17` defines rows, cached `RefreshCivics()`, `CivicValue()` and `CivicText()`.
- `CivicsUI.cs:18–54` draws demographics, society, finances, economy and military.
- `CivicsUI.cs:56–67` draws `DrawCourt()`.
- `CivicsUI.cs:110` draws nonzero finance rows through `CivicsMoney()`.

There are currently no Civics tabs or clickable statistic drill-downs. The imperial priority grid is the principal interactive control beyond scrolling and Back.

### Demographics and ranking

`EmpireBalance.cs:316–327 World.StatsFor(owner)` is the authoritative existing source.

| Row | Existing calculation |
|---|---|
| Population | Sum `CityPeople(c)` plus `RuralPeople()` under modern rules |
| Cities | Owned city count |
| Land | Owned tile count |
| Literacy | Population in cities with Library 8 or University 38 divided by total city sizes |
| Approval | `50 + (content − unhappy) × 50 / citizens`, clamped 0–100 |
| Life expectancy | `LifeExpectancy(owner)` under modern rules, otherwise `28 + Era×8`, adjusted for granaries and hungry cities |
| Trade / GNP | Sum `Trade(c)` |
| Goods | Sum `Yield(c)[1]` |
| Crop yield | Sum `Yield(c)[0] + 2*c.pop` |
| Science | Sum `Yield(c)[2]` |
| Soldiers | Owned units with `Power[type]>0` |
| Army strength | Sum `MilitaryValue(type) + 2*promotion` for those units. `MilitaryValue` is attack plus defence for attacking types, `World.cs:135`. |
| Living in cities | `urban*100/population` under modern rules |
| Roads | Owned road tiles counted during the land scan |

**Caveat:** `StatsFor` reconstructs crops by adding two food per citizen even when Uploading removes citizen consumption. `Yield()` at `World.cs:449` and `YieldBreakdown()` at `CityScreenRules.cs:16` contain the actual consumption condition. Reconcile this before labelling the value as gross production.

`RefreshCivics()` caches once per turn or approximately one second. It includes every met, non-native rival with at least one city and retrieves their complete `StatsFor`. The current rank is `1 + count(values greater than mine)`. Best and integer average include the player. With no rivals it still prints `1 of 1` (`CivicsUI.cs:12–28`).

Replace that empty comparison with the brief's insufficient-knowledge state. Apply eligibility independently per statistic. See §7.

### Remaining data that must survive

| Section | Existing sources |
|---|---|
| Society | `CivicsUI.cs:29–34`. `Governments[n.government]`, `Era(0)`, optional `AgeOf(0)`, founded faith or most common city religion, largest city by `pop` then ID, disorder count, known tech count, owned wonders, roads. `Edicts.cs:29`, `Ages.cs:19`. |
| Finances | `CivicsUI.cs:37–42`. `gold`, `DebtState(0)`, `BudgetDetail(0)` and `Net`. Preserve foraging, commerce, bonuses, ports, routes, treaties, tribute, city/building upkeep, army, civilians, roads, expansion, disconnected cities, luxuries and treaty payments. `EmpireBalance.cs:244–259` also calculates `forceShortfall`, worth exposing separately. |
| Economy | `CivicsUI.cs:43–47`. `scienceRate`, `militaryRate`, `FinanceRate`, `LinkTrade`, GNP per city-size citizen, current research and forecast, `FoodStateName`, `FoodBalance`, `UnfedUnits`. |
| Military | `CivicsUI.cs:48–51`. Group combat units by type, order by `MilitaryValue`, display counts, `BudgetDetail.army`, wars filtered by `met` and `AtWar`. |
| Government alternatives | `EmpireUI.cs:7–23 DrawEmpireEconomy()` already handles adoption requirements, revolution, support effects, luxury spending and trade routes. Link there. |
| Existing advice | `DebtAdviser.cs:13–27 DebtAdvice/NeedsTreasurer`, `CityCare.cs:10–49 MoodReasons` and mood advice. Reuse their evidence and action eligibility. |

`RoadTiles(0)` is the upkeep-oriented count (`EmpireBalance.cs:180`). Avoid assuming it always equals demographic roads. `CutOff()` and `LinkTrade()` provide existing connection information, including non-road connections.

### Court, ruler and stress

`DrawCourt()` returns immediately when `!world.livingWorld`.

The ruler is `world.Ruler(0)` from `LivingWorld.cs:45–51`, a `Character` with `name`, `traitA/B`, `stress`, `breakKind` and `breakTurns` (`LivingWorld.cs:17–20`). `TraitLine()` formats the character traits.

**This is separate from the civilisation's `Nation.leader` and civilisation traits displayed on Identity.** Do not silently assign the historical leader's portrait or title to a generated ruler.

`LivingWorld.cs:64–81,134` implements the actual stress rules.

| Condition | Stress effect |
|---|---:|
| Arrears | +6 |
| At least one war | +3 |
| Each city in disorder | +2 |
| Ration shortage | +4 |
| Brave during war | −3 |
| Paranoid | +2 |
| Stoic, positive load | Halved, rounded up |
| Neurotic, positive load | ×1.5 using integer arithmetic |
| Baseline recovery | −2 per processed turn |

Stress is clamped 0–100. At 85 or more, without an active break, the ruler receives a six-turn break and stress resets to 45. Melancholy removes one content place per city. Folly immediately spends one-fifth of treasury gold.

`LivingCatalog.TraitTexts` includes legacy governor-oriented descriptions. Governors have been retired (`LivingWorld.cs:52–55`). Do not infer ruler effects from those descriptions. In particular, I found no Drunkard modifier in the current stress calculation.

### Imperial priorities

`CivicsUI.cs:60–61` directly assigns `nations[0].priority` through a six-choice grid and updates `status`. Names and explanatory text are in `LivingWorld.cs:32–33`.

`World.cs:811` calls `LivingTurn(owner)`, which calls `ApplyPriority(owner)` at `LivingWorld.cs:124–132`.

| Index | Proposed label | Actual effect |
|---|---|---|
| 0 | Local Autonomy | Returns without changing focus or projects. Does not restore previous focus. |
| 1 | Fortify the Realm | Production focus 2, Walls 9, strongest eligible non-naval defensive unit from `CityDefender()` |
| 2 | Feed the People | Food focus 1, Granary 7 |
| 3 | Expand the Borders | Food focus 1, Settler if size ≥3 and the nation has no existing Settler |
| 4 | Pursue Knowledge | Science focus 3, Library 8 |
| 5 | Encourage Commerce | Commerce focus 4, Market 31 |

All owned cities have their **focus overwritten** by a nonzero priority on processing, including manually managed cities. Existing projects and queues are preserved. Projects are added only to empty corresponding lines, subject to the existing eligibility checks.

There is no separate activation cost or cooldown. Normal project costs and restrictions remain. Do not promise Fortify will raise a formation that national-force rules prohibit in a city. Auto-management also sets focus earlier in processing (`World.cs:808`, `CityCare.cs:65`).

### What is remembered

`CivicsUI.cs:62–66` currently displays city scars and the eight newest grudges with the player as holder or target.

| Source | Information available |
|---|---|
| `LivingWorld.cs:20,40,83–87` | `Grudge.holder`, `against`, `reason`, `turn`, `text`, plus city scars |
| `LivingWorld.cs:88–94` | Seeded ancient wrongs. Years ago is embedded in prose. Their recorded turn is the creation turn. |
| `LivingWorld.cs:86,119–120` | `GrudgePenalty(observer,other)` is ten per directional grudge, capped at 40, plus graveyard leverage |
| `Diplomacy.cs:201,210–212` | Opinion calculation and relationship breakdown |
| `LivingWorld.cs:108–120,134` | Battle-site stories, graves, sickness and scar-related content penalties |
| `DiplomacyAgreements.cs:54–62` | `diplomaticHistory`, filtered `HistoryFor(partner)` |
| `Lifeways.cs:16,38–39,57,197 onward` | Public vows, outcomes, start/due/end turns, `wayChronicle` |
| `WorldNews.cs:10–14,35–65` | Dated news including conquest, wonders, war and peace |
| `RealmsUI.cs:24–47` | Book of Legends, discovered worlds, peoples and places |

Compute the current directional penalty from the rule. Do not attribute graveyard leverage to individual grudges or pretend each additional grudge beyond the cap causes another −10.

**Missing or deferred:** dedicated ruler portrait/title, stress history, manual ruler recovery actions, comprehensive positive-memory records, exact historical dates for ancient prose, timestamps for individual city scars, universal event IDs and historical comparison statistics. Existing `log` is capped at 150 entries (`World.cs:265`), news at 60, diplomacy history at 300. Those cannot reconstruct a full campaign.

## 4. Flag and identity designer

### Entry and current behaviour

- Empire rail → `detailsScreen=="Economy"`, `empireTab=1`.
- `InterfaceV4.cs:63–66` also redirects legacy `"Identity"` to that tab. Clicking Flag and identity clears `flagUndo`.
- `StatecraftUI.cs:17–19` provides another entry.
- `FlagUI.cs:46–53 DrawIdentityPage()`.
- `FlagUI.cs:54–87 DrawFlagDesigner()`.
- `FlagUI.cs:39–44 Swatches()`.

Currently the flag editor **writes directly to `world.nations[0]`**. Only the civilisation name has an Apply button. Undo is a single snapshot taken when the designer first draws after `flagUndo` is cleared.

Preserve the following.

- Named `rename` text control, 32-character limit and `World.CleanName` (`World.cs:264`) stripping control characters and angle brackets, trimming and defaulting empty input to Verdant Union.
- `world.civilisationName`, used by `NationName(0)` at `World.cs:234`.
- Large 288×192, banner 72×48 and plate 36×24 previews.
- Random flag, Undo changes, layout thumbnails, all three field colours and independent emblem ink.
- Simple shapes and Heraldic charges tabs. Selecting a simple shape clears the charge. Selecting a positive charge clears the simple emblem.
- Three sizes, four positions, outline toggle, including no emblem.
- `Nation.leader`, `CivilisationCatalog.TraitLine(me.traits)`, difficulty name and description, civilisation lore. `CivLoreUI.cs:40–44` includes epithet, background, history, rules, strengths and weaknesses.

### Data and renderer

`World.cs:82–86` stores ten integers on each `Nation`.

| Fields | Meaning |
|---|---|
| `flagPattern` | Layout. −1 means uninitialised. |
| `flagA`, `flagB`, `flagC` | Three field palette indices |
| `flagEmblem`, `flagInk` | Simple shape and emblem colour |
| `flagSize`, `flagPos` | Size and position indices |
| `flagCharge`, `flagOutline` | Painted charge 0–32 and outline 0/1 |

`Flags.cs` contains `FlagArt`.

| Lines | Function |
|---|---|
| 8–24 | 96×64 canvas, 25 layouts, 16 simple choices including None, 32 painted charges plus None, 32 named colours, owner-colour mapping |
| 25–54 | `Field(pattern,u,v)` assigns the field colour |
| 56–58 | `EmblemBox()` calculates centre and scale |
| 59–105 | `Draw()` rasterises fields, shape/charge, shading, outline and rim |
| 106–110 | `Generated()` deterministic flag generator |
| 115–121 | `World.EnsureFlags()` and `FlagsValid()` |

Three-colour layouts are IDs **3, 4, 16, 17, 23, 24** (`FlagUI.cs:44`). Plain only consumes A. Preserve numeric IDs when reorganising categories.

`FlagUI.cs:11–37` is the Unity texture bridge.

- `FlagTexture(owner)` resolves the saved nation.
- `FlagPicture(...)` keys `flagTextures` by all ten values, uses `PixelTexture`, sets `FilterMode.Point`, destroys and clears cached textures once the cache exceeds 400.
- `ChargeMask(charge,size,pos)` reads `SpriteSlot("charge-NN")`, caches masks and luminance shading, and scales into the `EmblemBox`.
- The painted assets are `Resources/Sprites/charge-01` through `charge-32`.
- `PaletteColour()` converts the existing packed palette.

### Every direct `FlagTexture` consumer found

| File | Function / use |
|---|---|
| `FlagUI.cs:59,62,70` | Designer previews and `FlagPicture` layout thumbnails |
| `VisualOverhaul.cs:218–231` | `DrawUnitArt()` army banner, with owner-colour fallback |
| `HudTheme.cs:455–469` | `DrawCityPlate()`, actual miniature 15×10 flag |
| `DiplomacyScreen.cs:237–243` | `DrawCouncilBanner()` |
| `DiplomacyScreen.cs:269–275` | `DrawCouncilPortraitCard()` |
| `DiplomacyScreen.cs:282–284` | `DrawCouncilSide()` |
| `DiplomacyScreen.cs:306–315` | `DrawCourtScene()`, including painted flag placement |
| `DiplomacyScreen.cs:336–368` | `DrawDiplomacyScreen()` audience header |
| `DiplomacyDealUI.cs:115–119` | `DrawContactList()` |
| `CourtPaintings.cs:36–42` | Supplies actual live flag rectangles over painted scenes |

Map ownership colours remain separate. For example, `SiteUI.cs:45–50` draws a coloured site pennant using `nations[p.owner]`. Do not replace gameplay ownership colours globally with user-selected field colours.

### Generation and persistence

- `World.cs:315` calls `EnsureFlags()` on creation, `Realms.cs:159` after native nations are added.
- Player defaults are derived from legacy `World.flag`, with Leaf, Star or Sun, owner colour, white secondary and gold ink.
- Rival flags use `new Random(seed*31 + owner*977 + 7)` with the nearest owner palette colour. `Flags.cs:106–119` derives the remaining colours and simple emblem. Existing initialised flags are skipped.
- `RaiderShot.cs:59–60` also generates rival flags for its screenshot scenarios.
- `FoundationUI.cs:83,92` saves through `JsonUtility.ToJson(world,false)` and loads via `SaveCompaction.FromSave`, `UpgradeSave`, `Valid`. `RealmGame.cs:30` has the direct load path.
- `SaveCompaction.cs:30–34` handles old knowledge arrays. Flag data is ordinary Nation serialization.
- `World.cs:873–874` migrates v19 to v20 flags. Lines 885–886 migrate v38 to v39, copying A into C and zeroing size, position, charge and outline.
- `Flags.cs:121`, `World.cs:912` and `ValidWhy.cs:10` validate flag ranges.

### New data required

There is no layer collection, continuous transform, secondary charge ink, selectable outline colour/thickness, visibility/order, preset store, lock state, redo stack, draft transaction or historical flag collection.

Recommended compatibility boundary:

1. Keep `FlagTexture(owner)` as the common consumer API.
2. Retain the ten legacy fields and their exact renderer for unedited designs.
3. Add a per-design schema version and serializable layer records. Derive legacy layer placement from `EmblemBox`, including charge precedence.
4. Edit a deep-copy draft. Cache the draft independently from committed flags. Apply commits, Cancel discards, and closing or loading cannot leak the draft.
5. Invalidate textures by committed design revision or complete design content, including layer ordering. Continuous dragging must not create an unlimited mask cache.
6. Preserve existing generation and legacy validation, adding validation for new layer records.

Optional demonym, adjective, royal house, motto, user-editable historical identity and flag evolution need new persistence. Existing nation leader and civilisation lore do not supply these fields. New illustrated charges and high-resolution masks require artwork and asset work.

## 5. Shared component foundations and HUD rules

### Reusable drawing code

| File and lines | Existing foundation |
|---|---|
| `HudTheme.cs:14–48` | Canvas dimensions, shifts, rail layout, `FitsOneLine`, `FitLabel` |
| `HudTheme.cs:65–69,97–125` | Cached HUD data, `HudStyles`, Cinzel headings, `Icon`, `DrawIcon`, `Bar`, active teal `HudButton` |
| `RealmFrame.cs:13–28 onward` | `RealmFrameStyle`, `RealmFrame(Rect,float,bool,bool,bool)`. Shared 13-pixel nine-slice, edge-only mode, lit state and optional leaves |
| `UiArt.cs:13–34` | `UiTex`, `UiIcon`, cached Resources art and `DrawButtonFace` including whole-menu and three-piece fallback |
| `CityNoticesUI.cs:63 onward` | `FitButton`, cached fitted button style, shrink then wrap |
| `DiplomacyScreen.cs:247–253` | `FitName`, one-line then two-line fitting with returned height |
| `TechTreeScreen.cs:25–40,79–87` | Discovery typography, `ShadowLabel`, `GoldFrame`, `GoldButton`, `NavyButton`, `GoldRule`, `ProgressBar` |
| `RealmGame.cs:39–54,68–82` | `Wide()`, `Centred()`, `DrawInterface()`, full-screen routing and drawing order |
| `UiScale.cs:7–34` | `UiScale`, `EffectiveUiScale`, `PlayViewNow`, settings and development override |

Use `RealmFrame` for the common border. `Resources/UI/frame-panel`, `frame-edge` and `frame-leaf` are already the project's designated border assets.

The new component library still needs explicit semantic variants, disabled/focused/pressed/selected behaviour and shared palette definitions from the brief. Existing `FitLabel` and `FitButton` can overflow at their minimum sizes. Allocate the height returned by `FitName` and check long generated names.

### Mandatory panel integration rules

1. **Choose the correct coordinate frame.** `Wide()` uses `MapW × MapH`. `Centred()` translates by `MidShift,VShift`. `RightShift=MapW-1280`, `BottomShift=MapH-800`, midpoint shifts are half those differences.
2. **Respect existing scaling.** `UiScale` is 75–100% in 5% increments, stored in `RealmUiScale` PlayerPrefs, with a small-display floor. `PlayViewNow()` limits it to play. Research, city, details and other full pages retain the 800-unit height. Research already uses `Wide()`, details enter `Centred()`.
3. **Keep fixed controls outside the scrolling body.** The existing details shell is `InterfaceV4.cs:60–62` with a 1232×630 box and 1160×520 scroll area. Dedicated full-screen branches should return before that shared area begins, following the existing Statecraft/Forces branches.
4. **Register every visible HUD rectangle** in `BuildHudRects()` (`HudTheme.cs:79–93`). `OverHud()` and `InMap()` at lines 50–59 prevent map input. Translate centred rectangles into wide coordinates exactly as the tutorial panel does at line 89.
5. **Register overlapping foreground panels in `UnderFrontPanel()`** at `HudTheme.cs:52–58`. IMGUI controls drawn first can consume a press intended for something drawn later. `DrawHud()` lines 129–138 suppress underlying hover and MouseDown before drawing foreground controls.
6. **Preserve input gates.** `DrawHud()` respects guide, confirmation, pending war, prompts, turn processing and result. Preserve `GUI.enabled` and colour/matrix state. Follow `OpenDetails` and `OpenCity` for gesture reset, focus clearing and `ExitGUI` on structural changes.
7. **Avoid repeat work across IMGUI passes.** Existing models are `RefreshHudNumbers()` at `HudTheme.cs:65–69`, `RefreshCivics()` and `TurnsLeft()`. Include world identity when caching, so loading another game on the same turn cannot reuse stale statistics.

## 6. Historical series and save compatibility

### Recording point

`World.cs:814–821` contains both `EndTurn()` and the incremental `TurnSteps()` coroutine.

`EndTurn()` drains `TurnSteps()`. Live play also enumerates it in `GuidePromptsUI.cs:33`. **Record exactly once inside `TurnSteps()`**, after the standing orders, `NewsTurn(newsBefore)` and `CheckVictory()`, immediately before leaving the `try` block at line 821.

Suggested insertion:

```csharp
P("end: world news",()=>NewsTurn(newsBefore));
P("end: victory check",()=>CheckVictory());
P("end: history",()=>RecordHistory());
}finally{processing=false;}
```

`turn++` occurs earlier on line 821. Label the snapshot consistently as the state entering the new numbered turn. Do not sample at each `yield`, in `DrawCivics()` or in both `EndTurn()` and `TurnSteps()`.

### Affordable snapshot values

| Values | Existing source |
|---|---|
| Turn, era, current age | `turn`, `Era(0)`, `AgeOf(0)` |
| Population, urban population, city count | `StatsFor(0)` or one pass through owned cities with `CityPeople()` |
| Food production, citizen consumption, signed surplus | `Yield(c)[0]` plus the actual citizen consumption condition |
| Unit requirement and available growth food | `FoodOutlook(0,own,yields,out surplus,out need)` |
| Production, science, trade | One owned-city yield pass, `Trade(c)` |
| Treasury, net, army upkeep | `gold`, `BudgetDetail(0).Net`, `.army` |
| Soldiers and strength | Combat unit pass matching `StatsFor()` |
| Known technologies and current research | `tech.Count(...)`, `research`, `science` |
| Disorder, approval, largest city, wonders | Owned-city pass |
| Ruler stress, priority, government | `Ruler(0)`, `nations[0]` when supported |
| Treasury arrears, food shortages, materials | Existing Nation fields and enabled rules |
| Land and roads | `StatsFor` tile pass or existing territory/road caches, subject to profiling |

`StatsFor()` scans **all tiles** for each owner. One player snapshot per turn is straightforward. Avoid calling it for every civilisation, particularly parallel-world nations. Reuse city yields within the snapshot if profiling shows duplication.

### Save approach without a version bump

Current save version is **48**, `Dimensions.cs:81`.

Follow `WorldNews.cs:10–14` and existing optional-list conventions.

```csharp
[Serializable]
public class RealmHistoryPoint {
    public int turn, era, age, cities, food, consumption, surplus;
    public int production, science, gold, net, soldiers, strength;
    public long population, urban;
}

public List<RealmHistoryPoint> realmHistory =
    new List<RealmHistoryPoint>();
```

Add a null-to-empty guard in the unconditional portion of `UpgradeSave()` before `World.cs:910` and in the recorder. Keep the existing save version. Guard against recording a duplicate turn. Reuse normal JSON serialization and validate present records without rejecting missing historical data.

- Last 10/50 turns filter by recorded turn number.
- Current age uses the contiguous current era or age period, depending on the label chosen.
- Entire history begins at the first actual sample.
- Older saves show “Tracking began on turn X.”
- Store integer underlying values, including `long` population. Derive chart percentages at display time.
- If actual production delivered rather than current output is required, record the processed values in `ProcessNationSteps()` at `World.cs:808–809`. End-boundary `Yield()` is the current outlook and can differ from the completed turn.

Reuse `HistoryFor`, `news`, vows, grudges and known logs for annotations. Extend event recording at the original event handlers only for facts those sources do not retain. `WorldNews.TakeNewsSnapshot()` is a transient comparison object, not a historical series.

## 7. International standings and fog of war

| Knowledge question | Existing implementation |
|---|---|
| Has direct contact occurred? | `world.met[o]`, `HasContact(0,o)` at `Diplomacy.cs:119` |
| Is this a known party for historical disclosure? | `Known(o)` at `DiplomacyAgreements.cs:62`, `HistoryFor()` at 60–61 |
| Is this a parallel-world nation? | `IsNativeNation(o)`, `Realms.cs:163` |
| Is its world known? | `WorldKnownAtHome(r)`, `EmpireBalance.cs:297–301` |
| How much is known about its people? | `PeopleDetail(o)`, `EmpireBalance.cs:304–310` |
| Can agents obtain more knowledge? | `SpyPrice`, `SpyReason`, `SendAgents`, `EmpireBalance.cs:312–314` |
| Is the tile currently visible? | `Visible(x,y)`, `VisibleTo(owner,x,y)`, `World.cs:334–340` |
| Was the tile explored? | `Tile.seen`, `Nation.known`, `LearnTile`, `World.cs:342` |
| What was last remembered? | `KnownTile`, `CopyKnown`, `KnownTerrain`, `KnownOwner`, `World.cs:412–417`. Check `seen` first. |
| Is a resource recognisable? | `ResourceKnown`, `SeenFromStart`, `ResourceSeen`, `World.cs:123–129` |
| Is a gate understood? | `GateExplained`, `GateLandmarks.cs:36`, `KnownGatesOf`, `DiplomacyAgreements.cs:92` |
| Which military units can be counted? | Private `KnownMilitary(observer,other)`, `Diplomacy.cs:215` |
| How to conceal unknown names? | `NamesUnmet`, `ConcealUnmet`, `ChronicleRules.cs:13–23` |
| Existing knowledge-limited UI example | `RealmsUI.cs:24–43 DrawLegends()` |

### Important limitations

**Embassies were removed.** `Diplomacy.cs:92` retains legacy `embassyA/B` fields. `DiplomacyDeals.cs:200–218` migrates and clears those obsolete arrangements. Do not create an embassy-based ranking entitlement from them.

`PeopleDetail()` describes parallel-world people knowledge.

- 0 unknown.
- 1 identity and face.
- 2 customs and history.
- 3 fullest available lore.

It rises through knowledge of the people, contact, opinion ≥25, `Friends()` and agents. `SpyReason()` permits agents only for native peoples of known worlds. `Friends()` means applicable pacts at `Diplomacy.cs:132`. There is no general home-rival economic intelligence service supplying dated census figures.

`KnownMilitary()` counts visible military values but floors the answer at one and excludes the promotions used by Civics strength. Its adjacent `Strength()` at `Diplomacy.cs:217` adds **all** rival cities, including unseen ones. Neither should be displayed as an exact observed army-strength total.

### Safe initial standings

- No contact → unknown-world message.
- Contact alone → known identity, diplomatic relationship and legitimately reported events.
- Visible troops → observed formations and visible strength, explicitly a lower bound.
- Visible settlements → observed settlements only.
- Public wonder announcements → reported starts/completions, without exact production.
- Known research discount → existing aggregate discount, without exposing individual technology inventories.
- Exact population, wealth, GNP, total production and military rankings → defer until a suitable knowledge source exists.

For historical standings, add separate **dated observations** containing owner, metric, observed value and source/confidence. An unrestricted rival snapshot followed by a UI filter would risk revealing information retrospectively. Existing `StatsFor(o)` alone cannot implement the brief's confidence or last-observed requirements.

## 8. Five highest regression risks and probes

`AutoShot.cs:20,37` registers `-hudShot <folder>`. `HudShot.cs:10–30` selects specialised variants. The following are proposed tests for Claude to run.

| Risk | Existing probe and acceptance check |
|---|---|
| **1. Clipping, scale and click-through** | Run `-hudShot <folder> -uiScaleOnly` (`UiScale.cs:35–51`) and ordinary HUD shots at narrow and wide resolutions. Check 100%, 85%, 75%, `hud-settler-more.bmp`, `hud-minimap-list.bmp`, prompts and full pages. Verify fixed headers, accessible bottom controls and that foreground clicks/wheel never reach map or rail. |
| **2. Production queue corruption or false forecasts** | Ordinary `hud-city-screen.bmp`, `hud-city-hover.bmp`, `hud-forces.bmp` (`HudShot.cs:53–64`), plus `-cityLandOnly` and `-forcesOnly`. Existing ledger capture is `AutoShot.cs:485`, `10m-cities.bmp`. Extend the HUD scenario to both pickers, simultaneous lines, Ctrl-append, duplicate building, eight-item limit, unpaid building, insufficient materials and reordered ledger. Assert both queues and progress before/after. |
| **3. Broken technology graph, edicts or research queue** | `hud-research.bmp` and `hud-bridge-tech.bmp`, `HudShot.cs:39,90`. Extend with `inspectedTech=TechnologyCatalog.Index("agriculture")` and `techUnlocksView=true`, then locked, researched, queued and pending-edict states. Verify four Agriculture successors, no false Settler/Horses benefit, prerequisite navigation, queue dependency insertion and Back. |
| **4. Incorrect Civics values, priorities or intelligence leaks** | `-treasuryOnly`, `-newsOnly`, ordinary `hud-council.bmp`, `hud-council-16.bmp`, `hud-council-history.bmp`, `hud-military-units.bmp`. Existing direct Civics and ruler shots are `AutoShot.cs:484`, `10i-civics.bmp` and `10r-court.bmp`. Add no-contact, met-but-unseen, visible troops, inactive living world, six priorities and history-start cases. Compare displayed values with World methods and verify priority processing preserves manual projects. |
| **5. Flag migration, inconsistent rendering and cache growth** | `-courtOnly` (`RaiderShot.cs:54–60`), `hud-map-city.bmp`, `hud-unit-outline.bmp`, `hud-empire-tabs.bmp`, `hud-court-long.bmp`, council and diplomacy shots. Add `detailsScreen="Economy"; empireTab=1` designer captures. Compare legacy flags before/after load at all actual sizes, edit/cancel, apply/reload, randomise/undo/redo and preset round-trip. Profile texture count during repeated dragging. |

**Probe coverage gap:** `-courtOnly` photographs foreign diplomatic courts. It does not exercise the player's Civics ruler panel. The ordinary `-hudShot` suite also lacks direct Cities ledger, flag designer and unlock-subview coverage. Reuse the scenario setup in `AutoShot.cs:484–485` rather than assuming the existing HUD photographs cover those pages.

For behavioural and persistence checks, the existing `ContentChecks.cs:804,910`, `CityScreenChecks.cs`, `SaveCompaction.cs:46–51`, `ForcesChecks.cs`, `BuildingMaterialsChecks.cs` and `MaterialEconomyChecks.cs` are relevant starting points. Screenshots alone cannot establish queue or save correctness.

---

**Recommended first implementation boundary:** shared components, then player-only Civics using `StatsFor(0)`, existing budget and Court rules, with unknown international comparisons suppressed. Next address the Cities production forecast and technology unlock subview. Introduce historical persistence and layered flags as separately verifiable changes.

**Review status:** No files changed, no builds, Unity sessions, screenshot probes or save round-trips run. No commit or push. This is a source-level implementation map only.