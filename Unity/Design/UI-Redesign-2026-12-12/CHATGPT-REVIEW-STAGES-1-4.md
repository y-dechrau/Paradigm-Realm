## Read-only review

**One definite compile blocker, one missing history integration, and several rule and fog-of-war issues.** I reviewed all seven staged files against the existing scripts and brief. No files changed, compiled or executed.

### 1. Compile blockers

| Severity | File and line | Finding |
|---|---|---|
| **Blocker** | `RealmStateUI.cs:32` | `static string Ordinal(int n)` duplicates the existing `RealmGame.Ordinal(int n)` in `StatecraftUI.cs:45`. This will produce CS0111. The existing method also returns words such as “fourth”, whereas the staged method produces “4th”. |

I found no other definite signature, accessibility, missing-using, partial-class or C# language-version problems. The local functions, LINQ calls, nested `World.BudgetLines` type and static `World.HasTrait(Character,int)` overload appear valid.

### 2. Incorrect or misleading figures and rules

| Severity | File and line | Finding |
|---|---|---|
| **High** | `RealmHistory.cs:29–32` | `RecordHistory()` is never called by existing `World.TurnSteps()` (`World.cs:815–821`). Copying these files alone records nothing. `RealmHistoryChecks.cs:12` will fail. |
| **High** | `RealmStateUI.cs:85–90,117,126,230` | War status excludes native nations and opponents without cities because it uses `realmMet` from line 41. The screen can say **“at peace”** while the ruler receives wartime stress. `World.cs:371` and `LivingWorld.cs:66–68` count actual wars. |
| **High** | `RealmStateUI.cs:213–215` | Food calculations disagree when cities have deficits. `FoodOutlook` sums positive surpluses only, whereas `realmNow.food` includes negative yields. It also reports unit consumption when `foodRations` is disabled. See `EmpireBalance.cs:206–220`. |
| **High** | `RealmStateUI.cs:296–297` | The displayed diplomatic penalty omits graveyard leverage. Actual `GrudgePenalty` is capped grievance points **plus up to another 20** for graves held. See `LivingWorld.cs:86,120` and `Diplomacy.cs:201`. |
| **Medium** | `RealmStateUI.cs:72,198` | Treasury exhaustion uses integer division rounded down. With 10 gold and −3 per turn, it reports three turns instead of four. |
| **Medium** | `RealmStateUI.cs:252–256,278` | Directives promise buildings unconditionally. `ApplyPriority` requires empty queues, eligibility and technology. Existing work is preserved correctly. See `LivingWorld.cs:124–132`. |
| **Medium** | `RealmStateUI.cs:245,272` | Stress causes and trait arithmetic match, but the forecast ignores the 100 cap and breakdown reset to 45. See `LivingWorld.cs:68–80`. |
| **Medium** | `CityLedgerUI.cs:148` | Wonders 60–63 benefit their **current owner**, not necessarily their builder following conquest. `EmpireSystems.cs:13,17,26`, `World.cs:790`, `Forces.cs:165`. |
| **Medium** | `CityLedgerUI.cs:155` | Wonder progress checks `PayReason` but omits the material shortage checked by the ordinary building line. A stalled wonder can display a completion forecast. `MaterialEconomy.cs:168–173`. |
| **Medium** | `CityLedgerUI.cs:43,130` | Splitting `ResourceLines` at the colon mixes worked resources, idle resources and advisory sentences into one apparent resource list. `CityResources.cs:60–73`. |
| **Medium** | `TechInfoUI.cs:29–31` | `PlaceAllows` alone does not establish that a city could build something. For example, Temple is purchased with faith under modern rules. Worker availability also does not establish that an improvement can be used immediately. `World.cs:482–485`, `FaithBuildings.cs:13–21`. |
| **Low** | `CityLedgerUI.cs:60–63,80` | Picker estimates ignore accumulated production when reselecting the current unit. `ChooseProject` retains that progress (`World.cs:489–495`). |
| **Low** | `RealmStateUI.cs:294` | Every turn-one grievance is labelled “Before living memory”, including any genuine incident during turn one. Ancient grievances have their own reason value in `LivingWorld.cs:90–93`. |

**Checked and matched:** wonder amounts 60–62, War Academy promotion, Gatekeeper’s Key range and nearest-gate effect, `LineTurns`, `GrowthTurns`, ordinary `PayReason` and `MaterialBrief` handling, `FearContent`, `CutOff`, army strength, scar penalties, stress inputs, directive focus mappings and research-turn calculations. Agriculture correctly lists farms/pastures without claiming Settlers or Horses (`WorldContent.cs:108–123`, `ResourceRegistry.cs:36`).

### 3. Fog of war and undiscovered information

| Severity | File and line | Finding |
|---|---|---|
| **High** | `RealmStateUI.cs:290–295` | Grievances directly name unmet civilisations. Ancient history creates grievances independently of contact (`LivingWorld.cs:90–93`). There is no `met` check before `NationName(other)`. |
| **High** | `RealmStateUI.cs:35,140–158` | Standings use live, complete rival `StatsFor` data from `CivicsUI.cs:12–16`. Calling it an estimate does not conceal values below 100. With one rival, the best and average can disclose exact hidden city counts, science, production and other figures. No intelligence threshold is applied. |
| **Medium** | `TechInfoUI.cs:21,72–74` | `ActiveTechBenefits` includes gateway projects through the building table. Toolmaking can therefore reveal “Repair Gateway” before discovery. See `World.cs:161–165` and `WorldContent.cs:113–114`. |
| **Medium** | `CityLedgerUI.cs:153` | A visible completed wonder names its owner without checking contact. Hidden completions are anonymised correctly, although completion itself is still disclosed. |
| **Low** | `RealmHistory.cs:26` | `openedGates.Count` records global gateway information. It is not currently displayed, so this is a stored-information concern rather than an existing visible leak. |

**Checked and matched:** military counts require visibility and contact, foreign army strength is withheld, nearby ledger threats require visibility, `HistoryFor()` filters third-party diplomatic records, and the Key’s detailed description requires an explained, seen gate.

### 4. IMGUI and clipping

- **Unbalanced exit paths:** `CityLedgerUI.cs:89,97–99,110,115,125,140,145` opens groups and scroll views that navigation can exit before closing. Picker selection at line 80 also exits both. `OpenDetails` and `OpenCity` themselves call `ExitGUI` (`InterfaceV4.cs:51`, `FoundationUI.cs:20`).
- **Same issue:** `RealmStateUI.cs:112–114` surrounds navigation actions that call `ExitGUI`, including research through `UiArt.cs:35–38`. `TechInfoUI.cs:41,45,77` exits its scroll view on edict selection. Normal completion paths balance. I could not establish whether these exceptional exits produce Unity runtime warnings.
- **Definite overflow risk:** `UiKit.cs:26,34–38` uses `TextClipping.Overflow` and stops shrinking at a minimum size regardless of fit. `CityLedgerUI.cs:133` gives long growth-limit explanations only 240 pixels on one line. `CityStrategy.cs:89–93` supplies sentences far longer than that.
- **Large empires:** `RealmStateUI.cs:235–236` reduces foreign row height as rival count increases, but `UiKit.cs:87` reserves 32 pixels before the detail text. At 14 rivals, the detail rectangle already has negative height.
- **Screenshot clicks:** `RealmStateShot.cs:33,65–68` correctly applies group and scroll offsets on the first attempt. Its fallback clicks incorrectly use local coordinates as screen coordinates.

Ordinary interactive `GUI.Button` coordinates appear correct within groups and scroll views. `FocusTechnology` does not call `ExitGUI`, so its links do not introduce another imbalance.

### 5. Save compatibility

`RealmHistory.cs:12–18` uses a serializable class and public list of serializable primitive fields. I found no obvious incompatibility with the existing `JsonUtility` save format or `SaveCompaction.FromSave` (`SaveCompaction.cs:30–35`).

Two outstanding issues:

- `World.UpgradeSave()` (`World.cs:849` onward) contains no explicit initialisation for a missing `realmHistory`. `RecordHistory` handles null, but `RealmHistoryChecks.cs:24` expects a non-null empty list immediately after upgrade. That assumption needs actual Unity verification.
- Recording remains disconnected from the turn loop, so the six-turn and subsequent round-trip checks cannot currently establish persistence.

**Verdict:** Do not copy these files in unchanged. The duplicate `Ordinal`, missing recording hook and two major information leaks are the first issues to resolve. This was static source review only. Unity compilation, rendering, click behaviour and old-save round trips remain unverified.